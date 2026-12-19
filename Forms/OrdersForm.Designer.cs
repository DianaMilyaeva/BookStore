using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class OrdersForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private DataGridView gridOrders = null!;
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
        lblTitle.Text = "История заказов";
        gridOrders = new DataGridView();
        gridOrders.Location = new Point(24, 76);
        gridOrders.Size = new Size(600, 260);
        gridOrders.ReadOnly = true;
        gridOrders.AllowUserToAddRows = false;
        gridOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        btnBack = new Button();
        btnBack.Location = new Point(24, 390);
        btnBack.Size = new Size(190, 32);
        btnBack.Text = "Назад";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "OrdersForm";
        Controls.Add(lblTitle);
        Controls.Add(gridOrders);
        Controls.Add(btnBack);
    }
}
