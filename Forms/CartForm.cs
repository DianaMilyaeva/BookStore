using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace BookStore.Forms;
public partial class CartForm : Form
{
    public CartForm()
    {
        // InitializeComponent — создаёт кнопки, поля
        InitializeComponent();

        // Привязываем события к методам.
        Load += CartForm_Load;
        btnRemove.Click += btnRemove_Click;
        btnCheckout.Click += btnCheckout_Click;
        btnCatalog.Click += btnCatalog_Click;
    }

    // При загрузке формы
    private void CartForm_Load(object? sender, EventArgs e)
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

            // SQL: берём все позиции корзины текущего пользователя.
            // JOIN с Books — чтобы получить название и цену книги.
            const string sql = @"
SELECT ci.CartItemID, b.BookID, b.Title, b.Price
FROM CartItems ci
JOIN Carts c ON c.CartID = ci.CartID
JOIN Books b ON b.BookID = ci.BookID
WHERE c.UserID = @uid
ORDER BY ci.AddedAt";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", Program.CurrentUser.UserID);

            // Заполняем DataTable результатом запроса.
            var table = new DataTable();
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(table);
            }

            // Привязываем таблицу к DataGridView.
            gridCart.DataSource = table;

            // Настраиваем колонки.
            if (gridCart.Columns.Count > 0)
            {
                gridCart.Columns["CartItemID"]!.Visible = false;
                gridCart.Columns["BookID"]!.Visible = false;
                gridCart.Columns["Title"]!.HeaderText = "Название";
                gridCart.Columns["Price"]!.HeaderText = "Цена";
            }

            // Считаем итоговую сумму.
            decimal total = 0;
            // DataRow — одна строка таблицы.
            // foreach перебирает все строки.
            foreach (DataRow row in table.Rows)
            {
                // Convert.ToDecimal — превращает значение в decimal.
                total += Convert.ToDecimal(row["Price"]);
            }
            // Показываем сумму в label.
            lblTotal.Text = "Итого: " + total.ToString("0.00") + " ₽";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки корзины: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Удаление выбранной книги из корзины 
    private void btnRemove_Click(object? sender, EventArgs e)
    {
        // Если нет выбранной строки — предупреждаем.
        if (gridCart.CurrentRow == null)
        {
            MessageBox.Show("Выберите книгу", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Берём CartItemID из выделенной строки.
        var val = gridCart.CurrentRow.Cells["CartItemID"].Value;
        if (val == null || val == DBNull.Value) return;
        int cartItemId = Convert.ToInt32(val);

        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "DELETE FROM CartItems WHERE CartItemID = @id", conn);
            cmd.Parameters.AddWithValue("@id", cartItemId);
            cmd.ExecuteNonQuery(); // выполняем DELETE

            LoadCart(); // перезагружаем корзину
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Переход к оплате 
    private void btnCheckout_Click(object? sender, EventArgs e)
    {
        // Если корзина пуста — предупреждаем.
        if (gridCart.Rows.Count == 0)
        {
            MessageBox.Show("Корзина пуста", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Открываем форму оплаты модально.
        var payment = new PaymentForm();

        // ShowDialog возвращает DialogResult — то, что форма установила перед закрытием.
        // Если OK (оплата прошла) — перезагружаем корзину (она должна быть пустой).
        if (payment.ShowDialog() == DialogResult.OK)
        {
            LoadCart();
        }
    }

    // В каталог
    private void btnCatalog_Click(object? sender, EventArgs e)
    {
        Close();
    }
}