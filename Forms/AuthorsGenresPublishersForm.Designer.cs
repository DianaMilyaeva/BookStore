using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class AuthorsGenresPublishersForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblAuthors = null!;
    private DataGridView gridAuthors = null!;
    private Label lblGenres = null!;
    private DataGridView gridGenres = null!;
    private Label lblPublishers = null!;
    private DataGridView gridPublishers = null!;
    private Button btnAddAuthor = null!;
    private Button btnEditAuthor = null!;
    private Button btnDeleteAuthor = null!;
    private Button btnAddGenre = null!;
    private Button btnEditGenre = null!;
    private Button btnDeleteGenre = null!;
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
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(24, 18);
        lblTitle.Text = "Авторы, жанры и издательства";
        lblAuthors = new Label();
        lblAuthors.AutoSize = true;
        lblAuthors.Location = new Point(24, 52);
        lblAuthors.Text = "Авторы";
        gridAuthors = new DataGridView();
        gridAuthors.Location = new Point(24, 76);
        gridAuthors.Size = new Size(600, 260);
        gridAuthors.ReadOnly = true;
        gridAuthors.AllowUserToAddRows = false;
        gridAuthors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        lblGenres = new Label();
        lblGenres.AutoSize = true;
        lblGenres.Location = new Point(24, 86);
        lblGenres.Text = "Жанры";
        gridGenres = new DataGridView();
        gridGenres.Location = new Point(24, 76);
        gridGenres.Size = new Size(600, 260);
        gridGenres.ReadOnly = true;
        gridGenres.AllowUserToAddRows = false;
        gridGenres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        lblPublishers = new Label();
        lblPublishers.AutoSize = true;
        lblPublishers.Location = new Point(24, 120);
        lblPublishers.Text = "Издательства";
        gridPublishers = new DataGridView();
        gridPublishers.Location = new Point(24, 76);
        gridPublishers.Size = new Size(600, 260);
        gridPublishers.ReadOnly = true;
        gridPublishers.AllowUserToAddRows = false;
        gridPublishers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        btnAddAuthor = new Button();
        btnAddAuthor.Location = new Point(24, 390);
        btnAddAuthor.Size = new Size(190, 32);
        btnAddAuthor.Text = "Добавить автора";
        btnEditAuthor = new Button();
        btnEditAuthor.Location = new Point(234, 390);
        btnEditAuthor.Size = new Size(190, 32);
        btnEditAuthor.Text = "Изменить автора";
        btnDeleteAuthor = new Button();
        btnDeleteAuthor.Location = new Point(24, 432);
        btnDeleteAuthor.Size = new Size(190, 32);
        btnDeleteAuthor.Text = "Удалить автора";
        btnAddGenre = new Button();
        btnAddGenre.Location = new Point(234, 432);
        btnAddGenre.Size = new Size(190, 32);
        btnAddGenre.Text = "Добавить жанр";
        btnEditGenre = new Button();
        btnEditGenre.Location = new Point(24, 474);
        btnEditGenre.Size = new Size(190, 32);
        btnEditGenre.Text = "Изменить жанр";
        btnDeleteGenre = new Button();
        btnDeleteGenre.Location = new Point(234, 474);
        btnDeleteGenre.Size = new Size(190, 32);
        btnDeleteGenre.Text = "Удалить жанр";
        btnAddPublisher = new Button();
        btnAddPublisher.Location = new Point(24, 516);
        btnAddPublisher.Size = new Size(190, 32);
        btnAddPublisher.Text = "Добавить издательство";
        btnEditPublisher = new Button();
        btnEditPublisher.Location = new Point(234, 516);
        btnEditPublisher.Size = new Size(190, 32);
        btnEditPublisher.Text = "Изменить издательство";
        btnDeletePublisher = new Button();
        btnDeletePublisher.Location = new Point(24, 558);
        btnDeletePublisher.Size = new Size(190, 32);
        btnDeletePublisher.Text = "Удалить издательство";
        btnBack = new Button();
        btnBack.Location = new Point(234, 558);
        btnBack.Size = new Size(190, 32);
        btnBack.Text = "Назад";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 650);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "AuthorsGenresPublishersForm";
        Controls.Add(lblTitle);
        Controls.Add(lblAuthors);
        Controls.Add(gridAuthors);
        Controls.Add(lblGenres);
        Controls.Add(gridGenres);
        Controls.Add(lblPublishers);
        Controls.Add(gridPublishers);
        Controls.Add(btnAddAuthor);
        Controls.Add(btnEditAuthor);
        Controls.Add(btnDeleteAuthor);
        Controls.Add(btnAddGenre);
        Controls.Add(btnEditGenre);
        Controls.Add(btnDeleteGenre);
        Controls.Add(btnAddPublisher);
        Controls.Add(btnEditPublisher);
        Controls.Add(btnDeletePublisher);
        Controls.Add(btnBack);
    }
}
