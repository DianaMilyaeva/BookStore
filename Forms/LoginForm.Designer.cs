using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!;
    private Button btnRegister = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnRegister = new Button();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(27, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(133, 20);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "BookStore — вход";
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(27, 69);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(46, 20);
        lblEmail.TabIndex = 1;
        lblEmail.Text = "Email";
        // 
        // txtEmail
        // 
        txtEmail.Location = new Point(240, 69);
        txtEmail.Margin = new Padding(3, 4, 3, 4);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(274, 27);
        txtEmail.TabIndex = 2;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(27, 115);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(62, 20);
        lblPassword.TabIndex = 3;
        lblPassword.Text = "Пароль";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(240, 115);
        txtPassword.Margin = new Padding(3, 4, 3, 4);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(274, 27);
        txtPassword.TabIndex = 4;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // btnLogin
        // 
        btnLogin.Location = new Point(27, 520);
        btnLogin.Margin = new Padding(3, 4, 3, 4);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(217, 43);
        btnLogin.TabIndex = 5;
        btnLogin.Text = "Войти";
        // 
        // btnRegister
        // 
        btnRegister.Location = new Point(267, 520);
        btnRegister.Margin = new Padding(3, 4, 3, 4);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(217, 43);
        btnRegister.TabIndex = 6;
        btnRegister.Text = "Регистрация";
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(777, 720);
        Controls.Add(lblTitle);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);
        Controls.Add(btnRegister);
        Margin = new Padding(3, 4, 3, 4);
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "LoginForm";
        ResumeLayout(false);
        PerformLayout();
    }
}
