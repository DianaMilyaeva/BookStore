using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class CartForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private DataGridView gridCart = null!;
    private Label lblTotal = null!;
    private Button btnRemove = null!;
    private Button btnCheckout = null!;
    private Button btnCatalog = null!;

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
        lblTitle.Text = "Корзина";
        gridCart = new DataGridView();
        gridCart.Location = new Point(24, 76);
        gridCart.Size = new Size(600, 260);
        gridCart.ReadOnly = true;
        gridCart.AllowUserToAddRows = false;
        gridCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        lblTotal = new Label();
        lblTotal.AutoSize = true;
        lblTotal.Location = new Point(24, 52);
        lblTotal.Text = "Итого: 0,00";
        btnRemove = new Button();
        btnRemove.Location = new Point(24, 390);
        btnRemove.Size = new Size(190, 32);
        btnRemove.Text = "Удалить";
        btnCheckout = new Button();
        btnCheckout.Location = new Point(234, 390);
        btnCheckout.Size = new Size(190, 32);
        btnCheckout.Text = "Перейти к оплате";
        btnCatalog = new Button();
        btnCatalog.Location = new Point(24, 432);
        btnCatalog.Size = new Size(190, 32);
        btnCatalog.Text = "В каталог";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "CartForm";
        Controls.Add(lblTitle);
        Controls.Add(gridCart);
        Controls.Add(lblTotal);
        Controls.Add(btnRemove);
        Controls.Add(btnCheckout);
        Controls.Add(btnCatalog);
    }
}
