using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class PaymentForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private DataGridView gridItems = null!;
    private Label lblTotal = null!;
    private RadioButton rbBankCard = null!;
    private RadioButton rbSbp = null!;
    private Button btnPay = null!;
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
        lblTitle.Text = "Оформление и оплата";
        gridItems = new DataGridView();
        gridItems.Location = new Point(24, 76);
        gridItems.Size = new Size(600, 260);
        gridItems.ReadOnly = true;
        gridItems.AllowUserToAddRows = false;
        gridItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        lblTotal = new Label();
        lblTotal.AutoSize = true;
        lblTotal.Location = new Point(24, 52);
        lblTotal.Text = "Итого:";
        rbBankCard = new RadioButton();
        rbBankCard.Location = new Point(24, 390);
        rbBankCard.Size = new Size(190, 32);
        rbBankCard.Text = "Банковская карта";
        rbSbp = new RadioButton();
        rbSbp.Location = new Point(234, 390);
        rbSbp.Size = new Size(190, 32);
        rbSbp.Text = "СБП";
        btnPay = new Button();
        btnPay.Location = new Point(24, 432);
        btnPay.Size = new Size(190, 32);
        btnPay.Text = "Оплатить";
        btnCancel = new Button();
        btnCancel.Location = new Point(234, 432);
        btnCancel.Size = new Size(190, 32);
        btnCancel.Text = "Отмена";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "PaymentForm";
        Controls.Add(lblTitle);
        Controls.Add(gridItems);
        Controls.Add(lblTotal);
        Controls.Add(rbBankCard);
        Controls.Add(rbSbp);
        Controls.Add(btnPay);
        Controls.Add(btnCancel);
    }
}
