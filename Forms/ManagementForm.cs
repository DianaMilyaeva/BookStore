using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace BookStore.Forms;
public partial class ManagementForm : Form
{
    public ManagementForm()
    {
        InitializeComponent();

        // Привязываем события к методам.
        Load += ManagementForm_Load;
        btnAddBook.Click += btnAddBook_Click;
        btnEditBook.Click += btnEditBook_Click;
        btnDeleteBook.Click += btnDeleteBook_Click;
        btnAuthorsGenresPublishers.Click += btnAuthorsGenresPublishers_Click;
        btnOrders.Click += btnOrders_Click;
        btnUsers.Click += btnUsers_Click;
        btnBack.Click += btnBack_Click;
    }

    // При загрузке формы
    private void ManagementForm_Load(object? sender, EventArgs e)
    {
        // Кнопка «Пользователи» видна только админу.
        btnUsers.Visible = Program.CurrentUser.IsAdmin;
        // Загружаем список книг.
        LoadBooks();
    }

    // Загрузка книг
    private void LoadBooks()
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // Простой SELECT: книги + издательство.
            const string sql = @"
SELECT b.BookID, b.Title, p.PublisherName, b.PublicationYear, b.Price
FROM Books b
JOIN Publishers p ON p.PublisherID = b.PublisherID
ORDER BY b.Title";

            using var cmd = new SqlCommand(sql, conn);
            var table = new DataTable();
            using (var da = new SqlDataAdapter(cmd)) da.Fill(table);

            // Привязываем к DataGridView.
            gridBooks.DataSource = table;

            // Настраиваем колонки.
            if (gridBooks.Columns.Count > 0)
            {
                gridBooks.Columns["BookID"]!.Visible = false;
                gridBooks.Columns["Title"]!.HeaderText = "Название";
                gridBooks.Columns["PublisherName"]!.HeaderText = "Издательство";
                gridBooks.Columns["PublicationYear"]!.HeaderText = "Год";
                gridBooks.Columns["Price"]!.HeaderText = "Цена";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки книг: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ID выбранной книги 
    private int SelectedBookId()
    {
        if (gridBooks.CurrentRow == null) return 0;
        var val = gridBooks.CurrentRow.Cells["BookID"].Value;
        return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
    }

    // === Добавить книгу ===
    private void btnAddBook_Click(object? sender, EventArgs e)
    {
        // 0 = «новая книга» (BookEditForm сам поймёт, что нужно добавить, а не редактировать).
        var edit = new BookEditForm(0);
        // ShowDialog возвращает DialogResult. Если OK (книга добавлена) — перезагружаем список.
        if (edit.ShowDialog() == DialogResult.OK)
            LoadBooks();
    }

    // Изменить книгу 
    private void btnEditBook_Click(object? sender, EventArgs e)
    {
        int bookId = SelectedBookId();
        if (bookId == 0)
        {
            MessageBox.Show("Выберите книгу", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Передаём ID книги в BookEditForm — он загрузит её данные.
        var edit = new BookEditForm(bookId);
        if (edit.ShowDialog() == DialogResult.OK)
            LoadBooks();
    }

    // Удалить книгу 
    private void btnDeleteBook_Click(object? sender, EventArgs e)
    {
        int bookId = SelectedBookId();
        if (bookId == 0)
        {
            MessageBox.Show("Выберите книгу", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Подтверждение удаления.
        var answer = MessageBox.Show("Удалить выбранную книгу?", "Подтверждение",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "DELETE FROM Books WHERE BookID = @id", conn);
            cmd.Parameters.AddWithValue("@id", bookId);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Книга удалена", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadBooks();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Кнопка Авторы, жанры и издательства
    private void btnAuthorsGenresPublishers_Click(object? sender, EventArgs e)
    {
        var form = new AuthorsGenresPublishersForm();
        form.ShowDialog();
    }

    // Кнопка Заказы (все заказы) 
    private void btnOrders_Click(object? sender, EventArgs e)
    {
        // true = «показывать все заказы».
        var orders = new OrdersForm(true);
        orders.ShowDialog();
    }

    // Кнопка «Пользователи» (только админ)
    private void btnUsers_Click(object? sender, EventArgs e)
    {
        if (!Program.CurrentUser.IsAdmin)
        {
            MessageBox.Show("Доступ запрещён", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var users = new UserManagementForm();
        users.ShowDialog();
    }

    // Кнопка Назад
    private void btnBack_Click(object? sender, EventArgs e)
    {
        Close();
    }
}