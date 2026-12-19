using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class ProfileForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblFirstName = null!;
    private TextBox txtFirstName = null!;
    private Label lblLastName = null!;
    private TextBox txtLastName = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Button btnSave = null!;
    private Button btnOrders = null!;
    private Button btnLogout = null!;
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
        lblTitle.Text = "Личный кабинет";
        lblFirstName = new Label();
        lblFirstName.AutoSize = true;
        lblFirstName.Location = new Point(24, 52);
        lblFirstName.Text = "Имя";
        txtFirstName = new TextBox();
        txtFirstName.Location = new Point(210, 52);
        txtFirstName.Size = new Size(240, 27);
        lblLastName = new Label();
        lblLastName.AutoSize = true;
        lblLastName.Location = new Point(24, 86);
        lblLastName.Text = "Фамилия";
        txtLastName = new TextBox();
        txtLastName.Location = new Point(210, 86);
        txtLastName.Size = new Size(240, 27);
        lblEmail = new Label();
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(24, 120);
        lblEmail.Text = "Email";
        txtEmail = new TextBox();
        txtEmail.Location = new Point(210, 120);
        txtEmail.Size = new Size(240, 27);
        btnSave = new Button();
        btnSave.Location = new Point(24, 390);
        btnSave.Size = new Size(190, 32);
        btnSave.Text = "Сохранить";
        btnOrders = new Button();
        btnOrders.Location = new Point(234, 390);
        btnOrders.Size = new Size(190, 32);
        btnOrders.Text = "Мои заказы";
        btnLogout = new Button();
        btnLogout.Location = new Point(24, 432);
        btnLogout.Size = new Size(190, 32);
        btnLogout.Text = "Выйти";
        btnBack = new Button();
        btnBack.Location = new Point(234, 432);
        btnBack.Size = new Size(190, 32);
        btnBack.Text = "Назад";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ProfileForm";
        Controls.Add(lblTitle);
        Controls.Add(lblFirstName);
        Controls.Add(txtFirstName);
        Controls.Add(lblLastName);
        Controls.Add(txtLastName);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(btnSave);
        Controls.Add(btnOrders);
        Controls.Add(btnLogout);
        Controls.Add(btnBack);
    }
}
