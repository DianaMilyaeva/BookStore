using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace BookStore.Forms;
public partial class PaymentForm : Form
{
    public PaymentForm()
    {
        // InitializeComponent — создаёт кнопки, поля
        InitializeComponent();
        // Привязываем события к методам.
        Load += PaymentForm_Load;
        btnPay.Click += btnPay_Click;
        btnCancel.Click += btnCancel_Click;
    }

    // При загрузке формы 
    private void PaymentForm_Load(object? sender, EventArgs e)
    {
        LoadCart();
    }

    // Загрузка корзины
    private void LoadCart()
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // Берём позиции корзины текущего пользователя.
            const string sql = @"
SELECT b.BookID, b.Title, b.Price
FROM CartItems ci
JOIN Carts c ON c.CartID = ci.CartID
JOIN Books b ON b.BookID = ci.BookID
WHERE c.UserID = @uid
ORDER BY ci.AddedAt";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", Program.CurrentUser.UserID);

            var table = new DataTable();
            using (var da = new SqlDataAdapter(cmd)) da.Fill(table);

            // Привязываем таблицу к DataGridView.
            gridItems.DataSource = table;

            // Настраиваем колонки.
            if (gridItems.Columns.Count > 0)
            {
                gridItems.Columns["BookID"]!.Visible = false;
                gridItems.Columns["Title"]!.HeaderText = "Название";
                gridItems.Columns["Price"]!.HeaderText = "Цена";
            }

            // Считаем итоговую сумму.
            decimal total = 0;
            foreach (DataRow row in table.Rows)
            {
                total += Convert.ToDecimal(row["Price"]);
            }
            lblTotal.Text = "Итого: " + total.ToString("0.00") + " ₽";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки корзины: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Кнопка «Оплатить
    private void btnPay_Click(object? sender, EventArgs e)
    {
        // 1. Проверяем, выбран ли способ оплаты.
        // RadioButton.Checked — «эта радиокнопка выбрана?».
        string method;
        if (rbBankCard.Checked) method = Program.PaymentMethods.Card;
        else if (rbSbp.Checked) method = Program.PaymentMethods.Sbp;
        else
        {
            MessageBox.Show("Выберите способ оплаты", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // 2. Проверяем, что корзина не пустая.
        if (gridItems.Rows.Count == 0)
        {
            MessageBox.Show("Корзина пуста", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // 3. Считаем итоговую сумму.
            decimal total = 0;
            // DataSource — это DataTable, приведённая к DataTable.
            // ((DataTable)gridItems.DataSource).Rows — строки таблицы.
            foreach (DataRow row in ((DataTable)gridItems.DataSource).Rows)
            {
                total += Convert.ToDecimal(row["Price"]);
            }

            // 4. Начинаем транзакцию.
            // Транзакция — «группа операций, которая выполняется целиком или не выполняется вовсе».
            // Если что-то упадёт — ничего не изменится (Rollback).
            // Если всё ок — Commit сохраняет всё сразу.
            using var tx = conn.BeginTransaction();

            // 5. Создаём заказ со статусом «Новый».
            // SCOPE_IDENTITY() — ID только что вставленной строки.
            int orderId;
            using (var createOrder = new SqlCommand(@"
INSERT INTO Orders (OrderDate, UserID, TotalAmount, OrderStatus)
VALUES (SYSDATETIME(), @uid, @total, @status);
SELECT SCOPE_IDENTITY();", conn, tx))
            {
                createOrder.Parameters.AddWithValue("@uid", Program.CurrentUser.UserID);
                createOrder.Parameters.AddWithValue("@total", total);
                createOrder.Parameters.AddWithValue("@status", Program.OrderStatuses.New);
                orderId = Convert.ToInt32(createOrder.ExecuteScalar());
            }

            // 6. Копируем книги из корзины в позиции заказа.
            // INSERT INTO ... SELECT — вставляет результаты выборки.
            using (var copyItems = new SqlCommand(@"
INSERT INTO OrderItems (OrderID, BookID, PriceAtPurchase)
SELECT @oid, ci.BookID, b.Price
FROM CartItems ci
JOIN Carts c ON c.CartID = ci.CartID
JOIN Books b ON b.BookID = ci.BookID
WHERE c.UserID = @uid", conn, tx))
            {
                copyItems.Parameters.AddWithValue("@oid", orderId);
                copyItems.Parameters.AddWithValue("@uid", Program.CurrentUser.UserID);
                copyItems.ExecuteNonQuery();
            }

            // 7. Создаём запись платежа со статусом «Оплачен».
            using (var createPayment = new SqlCommand(@"
INSERT INTO Payments (OrderID, PaymentMethod, PaymentDate, Amount, PaymentStatus)
VALUES (@oid, @method, SYSDATETIME(), @amount, @status)", conn, tx))
            {
                createPayment.Parameters.AddWithValue("@oid", orderId);
                createPayment.Parameters.AddWithValue("@method", method);
                createPayment.Parameters.AddWithValue("@amount", total);
                createPayment.Parameters.AddWithValue("@status", Program.PaymentStatuses.Paid);
                createPayment.ExecuteNonQuery();
            }

            // 8. Статус заказа: «Оплачен».
            using (var updateOrder = new SqlCommand(
                "UPDATE Orders SET OrderStatus = @status WHERE OrderID = @oid", conn, tx))
            {
                updateOrder.Parameters.AddWithValue("@status", Program.OrderStatuses.Paid);
                updateOrder.Parameters.AddWithValue("@oid", orderId);
                updateOrder.ExecuteNonQuery();
            }

            // 9. Статус заказа: «Доступ открыт».
            using (var updateOrder2 = new SqlCommand(
                "UPDATE Orders SET OrderStatus = @status WHERE OrderID = @oid", conn, tx))
            {
                updateOrder2.Parameters.AddWithValue("@status", Program.OrderStatuses.AccessOpen);
                updateOrder2.Parameters.AddWithValue("@oid", orderId);
                updateOrder2.ExecuteNonQuery();
            }

            // 10. Очищаем корзину пользователя.
            using (var clearCart = new SqlCommand(@"
DELETE ci
FROM CartItems ci
JOIN Carts c ON c.CartID = ci.CartID
WHERE c.UserID = @uid", conn, tx))
            {
                clearCart.Parameters.AddWithValue("@uid", Program.CurrentUser.UserID);
                clearCart.ExecuteNonQuery();
            }
            // 11. Фиксируем транзакцию (все изменения сохраняются).
            tx.Commit();
            MessageBox.Show("Оплата прошла успешно. Доступ к книгам открыт.", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            // 12. Сообщаем вызывающей форме (CartForm), что всё ок.
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            // При ошибке транзакция автоматически откатывается
            // (при выходе из using tx.Dispose() сделает rollback).
            MessageBox.Show("Ошибка оплаты: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    // Кнопка Отмена
    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}