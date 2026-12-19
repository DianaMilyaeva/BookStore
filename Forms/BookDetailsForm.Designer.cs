using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class BookDetailsForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private PictureBox picCover = null!;
    private Label lblAuthors = null!;
    private Label lblGenres = null!;
    private Label lblPublisher = null!;
    private Label lblYear = null!;
    private Label lblDescription = null!;
    private Label lblPrice = null!;
    private Button btnAddToCart = null!;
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
        lblTitle.Text = "Название книги";
        picCover = new PictureBox();
        picCover.Location = new Point(470, 76);
        picCover.Size = new Size(160, 210);
        picCover.BorderStyle = BorderStyle.FixedSingle;
        picCover.SizeMode = PictureBoxSizeMode.Zoom;
        lblAuthors = new Label();
        lblAuthors.AutoSize = true;
        lblAuthors.Location = new Point(24, 52);
        lblAuthors.Text = "Автор(ы):";
        lblGenres = new Label();
        lblGenres.AutoSize = true;
        lblGenres.Location = new Point(24, 86);
        lblGenres.Text = "Жанр(ы):";
        lblPublisher = new Label();
        lblPublisher.AutoSize = true;
        lblPublisher.Location = new Point(24, 120);
        lblPublisher.Text = "Издательство:";
        lblYear = new Label();
        lblYear.AutoSize = true;
        lblYear.Location = new Point(24, 154);
        lblYear.Text = "Год издания:";
        lblDescription = new Label();
        lblDescription.AutoSize = true;
        lblDescription.Location = new Point(24, 188);
        lblDescription.Text = "Описание:";
        lblPrice = new Label();
        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(24, 222);
        lblPrice.Text = "Цена:";
        btnAddToCart = new Button();
        btnAddToCart.Location = new Point(24, 390);
        btnAddToCart.Size = new Size(190, 32);
        btnAddToCart.Text = "В корзину";
        btnBack = new Button();
        btnBack.Location = new Point(234, 390);
        btnBack.Size = new Size(190, 32);
        btnBack.Text = "Назад";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "BookDetailsForm";
        Controls.Add(lblTitle);
        Controls.Add(picCover);
        Controls.Add(lblAuthors);
        Controls.Add(lblGenres);
        Controls.Add(lblPublisher);
        Controls.Add(lblYear);
        Controls.Add(lblDescription);
        Controls.Add(lblPrice);
        Controls.Add(btnAddToCart);
        Controls.Add(btnBack);
    }
}
