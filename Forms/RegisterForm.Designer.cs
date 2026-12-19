using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class RegisterForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblFirstName = null!;
    private TextBox txtFirstName = null!;
    private Label lblLastName = null!;
    private TextBox txtLastName = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblPhone = null!;
    private TextBox txtPhone = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Button btnRegister = null!;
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
        lblTitle.Text = "Регистрация";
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
        lblPhone = new Label();
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(24, 154);
        lblPhone.Text = "Телефон";
        txtPhone = new TextBox();
        txtPhone.Location = new Point(210, 154);
        txtPhone.Size = new Size(240, 27);
        lblPassword = new Label();
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(24, 188);
        lblPassword.Text = "Пароль";
        txtPassword = new TextBox();
        txtPassword.Location = new Point(210, 188);
        txtPassword.Size = new Size(240, 27);
        txtPassword.UseSystemPasswordChar = true;
        btnRegister = new Button();
        btnRegister.Location = new Point(24, 390);
        btnRegister.Size = new Size(190, 32);
        btnRegister.Text = "Зарегистрироваться";
        btnBack = new Button();
        btnBack.Location = new Point(234, 390);
        btnBack.Size = new Size(190, 32);
        btnBack.Text = "Назад";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "RegisterForm";
        Controls.Add(lblTitle);
        Controls.Add(lblFirstName);
        Controls.Add(txtFirstName);
        Controls.Add(lblLastName);
        Controls.Add(txtLastName);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblPhone);
        Controls.Add(txtPhone);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(btnRegister);
        Controls.Add(btnBack);
    }
}
