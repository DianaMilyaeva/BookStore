using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class ManagementForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private DataGridView gridBooks = null!;
    private Button btnAddBook = null!;
    private Button btnEditBook = null!;
    private Button btnDeleteBook = null!;
    private Button btnAuthorsGenresPublishers = null!;
    private Button btnOrders = null!;
    private Button btnUsers = null!;
    private Button btnBack = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(24, 18);
        lblTitle.Text = "Панель управления";
        gridBooks = new DataGridView();
        gridBooks.Location = new Point(24, 76);
        gridBooks.Size = new Size(600, 260);
        gridBooks.ReadOnly = true;
        gridBooks.AllowUserToAddRows = false;
        gridBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        btnAddBook = new Button();
        btnAddBook.Location = new Point(24, 390);
        btnAddBook.Size = new Size(190, 32);
        btnAddBook.Text = "Добавить книгу";
        btnEditBook = new Button();
        btnEditBook.Location = new Point(234, 390);
        btnEditBook.Size = new Size(190, 32);
        btnEditBook.Text = "Изменить книгу";
        btnDeleteBook = new Button();
        btnDeleteBook.Location = new Point(24, 432);
        btnDeleteBook.Size = new Size(190, 32);
        btnDeleteBook.Text = "Удалить книгу";
        btnAuthorsGenresPublishers = new Button();
        btnAuthorsGenresPublishers.Location = new Point(234, 432);
        btnAuthorsGenresPublishers.Size = new Size(190, 32);
        btnAuthorsGenresPublishers.Text = "Авторы, жанры и издательства";
        btnOrders = new Button();
        btnOrders.Location = new Point(24, 474);
        btnOrders.Size = new Size(190, 32);
        btnOrders.Text = "Заказы";
        btnUsers = new Button();
        btnUsers.Location = new Point(234, 474);
        btnUsers.Size = new Size(190, 32);
        btnUsers.Text = "Пользователи";
        btnBack = new Button();
        btnBack.Location = new Point(24, 516);
        btnBack.Size = new Size(190, 32);
        btnBack.Text = "Назад";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 608);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ManagementForm";
        Controls.Add(lblTitle);
        Controls.Add(gridBooks);
        Controls.Add(btnAddBook);
        Controls.Add(btnEditBook);
        Controls.Add(btnDeleteBook);
        Controls.Add(btnAuthorsGenresPublishers);
        Controls.Add(btnOrders);
        Controls.Add(btnUsers);
        Controls.Add(btnBack);
    }
}
