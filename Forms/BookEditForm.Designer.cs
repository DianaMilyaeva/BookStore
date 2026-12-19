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
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(24, 18);
        lblTitle.Text = "Добавление / редактирование книги";
        lblBookTitle = new Label();
        lblBookTitle.AutoSize = true;
        lblBookTitle.Location = new Point(24, 52);
        lblBookTitle.Text = "Название";
        txtBookTitle = new TextBox();
        txtBookTitle.Location = new Point(210, 52);
        txtBookTitle.Size = new Size(240, 27);
        lblPublisher = new Label();
        lblPublisher.AutoSize = true;
        lblPublisher.Location = new Point(24, 86);
        lblPublisher.Text = "Издательство";
        cmbPublisher = new ComboBox();
        cmbPublisher.Location = new Point(210, 86);
        cmbPublisher.Size = new Size(240, 27);
        lblYear = new Label();
        lblYear.AutoSize = true;
        lblYear.Location = new Point(24, 120);
        lblYear.Text = "Год издания";
        numPublicationYear = new NumericUpDown();
        numPublicationYear.Location = new Point(210, 120);
        numPublicationYear.Size = new Size(240, 27);
        lblDescription = new Label();
        lblDescription.AutoSize = true;
        lblDescription.Location = new Point(24, 154);
        lblDescription.Text = "Описание";
        txtDescription = new TextBox();
        txtDescription.Location = new Point(210, 154);
        txtDescription.Size = new Size(240, 27);
        txtDescription.Multiline = true;
        txtDescription.Size = new Size(300, 75);
        lblPrice = new Label();
        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(24, 188);
        lblPrice.Text = "Цена";
        numPrice = new NumericUpDown();
        numPrice.Location = new Point(210, 188);
        numPrice.Size = new Size(240, 27);
        lblAuthors = new Label();
        lblAuthors.AutoSize = true;
        lblAuthors.Location = new Point(24, 222);
        lblAuthors.Text = "Авторы";
        clbAuthors = new CheckedListBox();
        clbAuthors.Location = new Point(210, 222);
        clbAuthors.Size = new Size(220, 72);
        lblGenres = new Label();
        lblGenres.AutoSize = true;
        lblGenres.Location = new Point(24, 256);
        lblGenres.Text = "Жанры";
        clbGenres = new CheckedListBox();
        clbGenres.Location = new Point(210, 256);
        clbGenres.Size = new Size(220, 72);
        btnSave = new Button();
        btnSave.Location = new Point(24, 390);
        btnSave.Size = new Size(190, 32);
        btnSave.Text = "Сохранить";
        btnCancel = new Button();
        btnCancel.Location = new Point(234, 390);
        btnCancel.Size = new Size(190, 32);
        btnCancel.Text = "Отмена";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "BookEditForm";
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
