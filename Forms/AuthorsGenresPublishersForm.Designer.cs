using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class AuthorsGenresPublishersForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblAuthors = null!;
    private DataGridView gridAuthors = null!;
    private Button btnAddAuthor = null!;
    private Button btnEditAuthor = null!;
    private Button btnDeleteAuthor = null!;
    private Label lblGenres = null!;
    private DataGridView gridGenres = null!;
    private Button btnAddGenre = null!;
    private Button btnEditGenre = null!;
    private Button btnDeleteGenre = null!;
    private Label lblPublishers = null!;
    private DataGridView gridPublishers = null!;
    private Button btnAddPublisher = null!;
    private Button btnEditPublisher = null!;
    private Button btnDeletePublisher = null!;
    private Button btnBack = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblAuthors = new Label();
        gridAuthors = new DataGridView();
        btnAddAuthor = new Button();
        btnEditAuthor = new Button();
        btnDeleteAuthor = new Button();
        lblGenres = new Label();
        gridGenres = new DataGridView();
        btnAddGenre = new Button();
        btnEditGenre = new Button();
        btnDeleteGenre = new Button();
        lblPublishers = new Label();
        gridPublishers = new DataGridView();
        btnAddPublisher = new Button();
        btnEditPublisher = new Button();
        btnDeletePublisher = new Button();
        btnBack = new Button();

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 18);
        lblTitle.Text = "Авторы, жанры и издательства";

        // Авторы
        lblAuthors.AutoSize = true;
        lblAuthors.Location = new Point(24, 58);
        lblAuthors.Text = "Авторы";

        gridAuthors.Location = new Point(24, 82);
        gridAuthors.Size = new Size(600, 120);
        gridAuthors.ReadOnly = true;
        gridAuthors.AllowUserToAddRows = false;
        gridAuthors.AllowUserToDeleteRows = false;
        gridAuthors.MultiSelect = false;
        gridAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridAuthors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridAuthors.RowHeadersVisible = false;

        btnAddAuthor.Location = new Point(24, 210);
        btnAddAuthor.Size = new Size(190, 32);
        btnAddAuthor.Text = "Добавить автора";

        btnEditAuthor.Location = new Point(234, 210);
        btnEditAuthor.Size = new Size(190, 32);
        btnEditAuthor.Text = "Изменить автора";

        btnDeleteAuthor.Location = new Point(444, 210);
        btnDeleteAuthor.Size = new Size(180, 32);
        btnDeleteAuthor.Text = "Удалить автора";

        // Жанры
        lblGenres.AutoSize = true;
        lblGenres.Location = new Point(24, 260);
        lblGenres.Text = "Жанры";

        gridGenres.Location = new Point(24, 284);
        gridGenres.Size = new Size(600, 120);
        gridGenres.ReadOnly = true;
        gridGenres.AllowUserToAddRows = false;
        gridGenres.AllowUserToDeleteRows = false;
        gridGenres.MultiSelect = false;
        gridGenres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridGenres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridGenres.RowHeadersVisible = false;

        btnAddGenre.Location = new Point(24, 412);
        btnAddGenre.Size = new Size(190, 32);
        btnAddGenre.Text = "Добавить жанр";

        btnEditGenre.Location = new Point(234, 412);
        btnEditGenre.Size = new Size(190, 32);
        btnEditGenre.Text = "Изменить жанр";

        btnDeleteGenre.Location = new Point(444, 412);
        btnDeleteGenre.Size = new Size(180, 32);
        btnDeleteGenre.Text = "Удалить жанр";

        // Издательства
        lblPublishers.AutoSize = true;
        lblPublishers.Location = new Point(24, 462);
        lblPublishers.Text = "Издательства";

        gridPublishers.Location = new Point(24, 486);
        gridPublishers.Size = new Size(600, 120);
        gridPublishers.ReadOnly = true;
        gridPublishers.AllowUserToAddRows = false;
        gridPublishers.AllowUserToDeleteRows = false;
        gridPublishers.MultiSelect = false;
        gridPublishers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridPublishers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridPublishers.RowHeadersVisible = false;

        btnAddPublisher.Location = new Point(24, 614);
        btnAddPublisher.Size = new Size(190, 32);
        btnAddPublisher.Text = "Добавить издательство";

        btnEditPublisher.Location = new Point(234, 614);
        btnEditPublisher.Size = new Size(190, 32);
        btnEditPublisher.Text = "Изменить издательство";

        btnDeletePublisher.Location = new Point(444, 614);
        btnDeletePublisher.Size = new Size(180, 32);
        btnDeletePublisher.Text = "Удалить издательство";

        // Назад
        btnBack.Location = new Point(24, 660);
        btnBack.Size = new Size(190, 32);
        btnBack.Text = "Назад";

        // Форма
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Авторы, жанры и издательства";
        Controls.Add(lblTitle);
        Controls.Add(lblAuthors);
        Controls.Add(gridAuthors);
        Controls.Add(btnAddAuthor);
        Controls.Add(btnEditAuthor);
        Controls.Add(btnDeleteAuthor);
        Controls.Add(lblGenres);
        Controls.Add(gridGenres);
        Controls.Add(btnAddGenre);
        Controls.Add(btnEditGenre);
        Controls.Add(btnDeleteGenre);
        Controls.Add(lblPublishers);
        Controls.Add(gridPublishers);
        Controls.Add(btnAddPublisher);
        Controls.Add(btnEditPublisher);
        Controls.Add(btnDeletePublisher);
        Controls.Add(btnBack);
    }
}