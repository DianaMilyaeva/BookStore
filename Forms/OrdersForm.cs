using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BookStore.Forms;

public partial class OrdersForm : Form
{
    // _showAll — «показать все заказы?».
    // true — менеджер/админ (все заказы с покупателями).
    // false — покупатель (только свои заказы).
    private readonly bool _showAll;

    // Конструктор без параметров — для дизайнера.
    // : this(false) — по умолчанию показываем только свои заказы.
    public OrdersForm() : this(false) { }

    // Основной конструктор.
    public OrdersForm(bool showAll)
    {
        InitializeComponent();
        _showAll = showAll;

        // Привязываем события к методам.
        Load += OrdersForm_Load;
        btnBack.Click += btnBack_Click;
    }

    // При загрузке формы
    private void OrdersForm_Load(object? sender, EventArgs e)
    {
        LoadOrders();
    }

    // загрузка заказов
    private void LoadOrders()
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // Разные SQL-запросы в зависимости от того,
            // показываем все заказы или только свои.
            string sql;
            if (_showAll)
            {
                // Все заказы + имя покупателя (склеиваем имя и фамилию).
                sql = @"
SELECT o.OrderID, o.OrderDate, u.FirstName + N' ' + u.LastName AS Customer,
       o.TotalAmount, o.OrderStatus
FROM Orders o
JOIN Users u ON u.UserID = o.UserID
ORDER BY o.OrderDate DESC";
            }
            else
            {
                // Только свои заказы (WHERE UserID = @uid).
                sql = @"
SELECT o.OrderID, o.OrderDate, o.TotalAmount, o.OrderStatus
FROM Orders o
WHERE o.UserID = @uid
ORDER BY o.OrderDate DESC";
            }

            using var cmd = new SqlCommand(sql, conn);
            if (!_showAll)
            {
                // Если свои — подставляем ID текущего пользователя.
                cmd.Parameters.AddWithValue("@uid", Program.CurrentUser.UserID);
            }

            // Заполняем DataTable.
            var table = new DataTable();
            using (var da = new SqlDataAdapter(cmd)) da.Fill(table);

            // Привязываем к DataGridView.
            gridOrders.DataSource = table;

            // Настраиваем колонки.
            if (gridOrders.Columns.Count > 0)
            {
                gridOrders.Columns["OrderID"]!.Visible = false;
                gridOrders.Columns["OrderDate"]!.HeaderText = "Дата";
                gridOrders.Columns["TotalAmount"]!.HeaderText = "Сумма";
                gridOrders.Columns["OrderStatus"]!.HeaderText = "Статус";

                // Contains — «есть ли такая колонка?».
                // В режиме «все заказы» есть колонка Customer,
                // в режиме «свои» — её нет.
                if (gridOrders.Columns.Contains("Customer"))
                    gridOrders.Columns["Customer"]!.HeaderText = "Покупатель";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки заказов: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // === Кнопка «Назад
    private void btnBack_Click(object? sender, EventArgs e)
    {
        Close();
    }
}