using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class BookEditForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblBookTitle = null!;
    private TextBox txtBookTitle = null!;
    private Label lblPublisher = null!;
    private ComboBox cmbPublisher = null!;
    private Label lblYear = null!;
    private NumericUpDown numPublicationYear = null!;
    private Label lblDescription = null!;
    private TextBox txtDescription = null!;
    private Label lblPrice = null!;
    private NumericUpDown numPrice = null!;
    private Label lblAuthors = null!;
    private CheckedListBox clbAuthors = null!;
    private Label lblGenres = null!;
    private CheckedListBox clbGenres = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblBookTitle = new Label();
        txtBookTitle = new TextBox();
        lblPublisher = new Label();
        cmbPublisher = new ComboBox();
        lblYear = new Label();
        numPublicationYear = new NumericUpDown();
        lblDescription = new Label();
        txtDescription = new TextBox();
        lblPrice = new Label();
        numPrice = new NumericUpDown();
        lblAuthors = new Label();
        clbAuthors = new CheckedListBox();
        lblGenres = new Label();
        clbGenres = new CheckedListBox();
        btnSave = new Button();
        btnCancel = new Button();

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitle.Location = new Point(24, 18);
        lblTitle.Text = "Добавление / редактирование книги";

        // Название
        lblBookTitle.AutoSize = true;
        lblBookTitle.Location = new Point(24, 62);
        lblBookTitle.Text = "Название";
        txtBookTitle.Location = new Point(210, 58);
        txtBookTitle.Size = new Size(300, 27);

        // Издательство
        lblPublisher.AutoSize = true;
        lblPublisher.Location = new Point(24, 100);
        lblPublisher.Text = "Издательство";
        cmbPublisher.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPublisher.Location = new Point(210, 96);
        cmbPublisher.Size = new Size(300, 27);

        // Год
        lblYear.AutoSize = true;
        lblYear.Location = new Point(24, 138);
        lblYear.Text = "Год издания";
        numPublicationYear.Location = new Point(210, 134);
        numPublicationYear.Size = new Size(120, 27);
        numPublicationYear.Minimum = 1000;
        numPublicationYear.Maximum = 2100;
        numPublicationYear.Value = 2024;

        // Описание
        lblDescription.AutoSize = true;
        lblDescription.Location = new Point(24, 176);
        lblDescription.Text = "Описание";
        txtDescription.Location = new Point(210, 172);
        txtDescription.Size = new Size(300, 75);
        txtDescription.Multiline = true;
        txtDescription.ScrollBars = ScrollBars.Vertical;

        // Цена
        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(24, 260);
        lblPrice.Text = "Цена";
        numPrice.Location = new Point(210, 256);
        numPrice.Size = new Size(120, 27);
        numPrice.Minimum = 0;
        numPrice.Maximum = 1000000;
        numPrice.DecimalPlaces = 2;
        numPrice.Increment = 10;
        numPrice.Value = 100;

        // Авторы
        lblAuthors.AutoSize = true;
        lblAuthors.Location = new Point(24, 300);
        lblAuthors.Text = "Авторы";
        clbAuthors.Location = new Point(210, 296);
        clbAuthors.Size = new Size(300, 72);
        clbAuthors.CheckOnClick = true;

        // Жанры
        lblGenres.AutoSize = true;
        lblGenres.Location = new Point(24, 380);
        lblGenres.Text = "Жанры";
        clbGenres.Location = new Point(210, 376);
        clbGenres.Size = new Size(300, 72);
        clbGenres.CheckOnClick = true;

        // Кнопки
        btnSave.Location = new Point(24, 470);
        btnSave.Size = new Size(190, 34);
        btnSave.Text = "Сохранить";
        btnCancel.Location = new Point(234, 470);
        btnCancel.Size = new Size(190, 34);
        btnCancel.Text = "Отмена";

        // Форма
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 530);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Книга";
        Controls.Add(lblTitle);
        Controls.Add(lblBookTitle);
        Controls.Add(txtBookTitle);
        Controls.Add(lblPublisher);
        Controls.Add(cmbPublisher);
        Controls.Add(lblYear);
        Controls.Add(numPublicationYear);
        Controls.Add(lblDescription);
        Controls.Add(txtDescription);
        Controls.Add(lblPrice);
        Controls.Add(numPrice);
        Controls.Add(lblAuthors);
        Controls.Add(clbAuthors);
        Controls.Add(lblGenres);
        Controls.Add(clbGenres);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
    }
}