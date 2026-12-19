using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class CatalogForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblAuthor = null!;
    private ComboBox cmbAuthor = null!;
    private Label lblSort = null!;
    private ComboBox cmbSort = null!;
    private DataGridView gridBooks = null!;
    private PictureBox picCover = null!;
    private Label lblCoverPlaceholder = null!;
    private Button btnSearch = null!;
    private Button btnDetails = null!;
    private Button btnAddToCart = null!;
    private Button btnCart = null!;
    private Button btnProfile = null!;
    private Button btnManagement = null!;
    private Button btnLogout = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Location = new Point(20, 15);
        lblTitle.Text = "Каталог электронных книг";

        lblSearch = new Label();
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(20, 58);
        lblSearch.Text = "Поиск:";

        txtSearch = new TextBox();
        txtSearch.Location = new Point(75, 54);
        txtSearch.Size = new Size(230, 27);

        lblAuthor = new Label();
        lblAuthor.AutoSize = true;
        lblAuthor.Location = new Point(325, 58);
        lblAuthor.Text = "Автор:";

        cmbAuthor = new ComboBox();
        cmbAuthor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAuthor.Location = new Point(375, 54);
        cmbAuthor.Size = new Size(210, 27);

        lblSort = new Label();
        lblSort.AutoSize = true;
        lblSort.Location = new Point(20, 96);
        lblSort.Text = "Цена:";

        cmbSort = new ComboBox();
        cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSort.Location = new Point(75, 92);
        cmbSort.Size = new Size(230, 27);

        btnSearch = new Button();
        btnSearch.Location = new Point(325, 90);
        btnSearch.Size = new Size(120, 30);
        btnSearch.Text = "Найти";

        gridBooks = new DataGridView();
        gridBooks.Location = new Point(20, 135);
        gridBooks.Size = new Size(600, 285);
        gridBooks.ReadOnly = true;
        gridBooks.AllowUserToAddRows = false;
        gridBooks.AllowUserToDeleteRows = false;
        gridBooks.MultiSelect = false;
        gridBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridBooks.RowHeadersVisible = false;

        picCover = new PictureBox();
        picCover.Location = new Point(640, 135);
        picCover.Size = new Size(180, 230);
        picCover.BorderStyle = BorderStyle.FixedSingle;
        picCover.SizeMode = PictureBoxSizeMode.Zoom;

        lblCoverPlaceholder = new Label();
        lblCoverPlaceholder.AutoSize = true;
        lblCoverPlaceholder.Location = new Point(680, 245);
        lblCoverPlaceholder.Text = "Нет обложки";

        btnDetails = new Button();
        btnDetails.Location = new Point(20, 435);
        btnDetails.Size = new Size(140, 32);
        btnDetails.Text = "Подробнее";

        btnAddToCart = new Button();
        btnAddToCart.Location = new Point(170, 435);
        btnAddToCart.Size = new Size(140, 32);
        btnAddToCart.Text = "В корзину";

        btnCart = new Button();
        btnCart.Location = new Point(320, 435);
        btnCart.Size = new Size(140, 32);
        btnCart.Text = "Корзина";

        btnProfile = new Button();
        btnProfile.Location = new Point(20, 480);
        btnProfile.Size = new Size(140, 32);
        btnProfile.Text = "Профиль";

        btnManagement = new Button();
        btnManagement.Location = new Point(170, 480);
        btnManagement.Size = new Size(180, 32);
        btnManagement.Text = "Панель управления";

        btnLogout = new Button();
        btnLogout.Location = new Point(360, 480);
        btnLogout.Size = new Size(100, 32);
        btnLogout.Text = "Выйти";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(850, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Каталог электронных книг";
        Controls.Add(lblTitle);
        Controls.Add(lblSearch);
        Controls.Add(txtSearch);
        Controls.Add(lblAuthor);
        Controls.Add(cmbAuthor);
        Controls.Add(lblSort);
        Controls.Add(cmbSort);
        Controls.Add(btnSearch);
        Controls.Add(gridBooks);
        Controls.Add(picCover);
        Controls.Add(lblCoverPlaceholder);
        Controls.Add(btnDetails);
        Controls.Add(btnAddToCart);
        Controls.Add(btnCart);
        Controls.Add(btnProfile);
        Controls.Add(btnManagement);
        Controls.Add(btnLogout);
    }
}
