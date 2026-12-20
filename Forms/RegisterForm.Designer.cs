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
        lblFirstName = new Label();
        txtFirstName = new TextBox();
        lblLastName = new Label();
        txtLastName = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnRegister = new Button();
        btnBack = new Button();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(27, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(96, 20);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Регистрация";
        // 
        // lblFirstName
        // 
        lblFirstName.AutoSize = true;
        lblFirstName.Location = new Point(27, 69);
        lblFirstName.Name = "lblFirstName";
        lblFirstName.Size = new Size(39, 20);
        lblFirstName.TabIndex = 1;
        lblFirstName.Text = "Имя";
        // 
        // txtFirstName
        // 
        txtFirstName.Location = new Point(240, 69);
        txtFirstName.Margin = new Padding(3, 4, 3, 4);
        txtFirstName.Name = "txtFirstName";
        txtFirstName.Size = new Size(274, 27);
        txtFirstName.TabIndex = 2;
        // 
        // lblLastName
        // 
        lblLastName.AutoSize = true;
        lblLastName.Location = new Point(27, 115);
        lblLastName.Name = "lblLastName";
        lblLastName.Size = new Size(73, 20);
        lblLastName.TabIndex = 3;
        lblLastName.Text = "Фамилия";
        // 
        // txtLastName
        // 
        txtLastName.Location = new Point(240, 115);
        txtLastName.Margin = new Padding(3, 4, 3, 4);
        txtLastName.Name = "txtLastName";
        txtLastName.Size = new Size(274, 27);
        txtLastName.TabIndex = 4;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(27, 160);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(46, 20);
        lblEmail.TabIndex = 5;
        lblEmail.Text = "Email";
        // 
        // txtEmail
        // 
        txtEmail.Location = new Point(240, 160);
        txtEmail.Margin = new Padding(3, 4, 3, 4);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(274, 27);
        txtEmail.TabIndex = 6;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(27, 205);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(69, 20);
        lblPhone.TabIndex = 7;
        lblPhone.Text = "Телефон";
        // 
        // txtPhone
        // 
        txtPhone.Location = new Point(240, 205);
        txtPhone.Margin = new Padding(3, 4, 3, 4);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(274, 27);
        txtPhone.TabIndex = 8;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Location = new Point(27, 251);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(62, 20);
        lblPassword.TabIndex = 9;
        lblPassword.Text = "Пароль";
        // 
        // txtPassword
        // 
        txtPassword.Location = new Point(240, 251);
        txtPassword.Margin = new Padding(3, 4, 3, 4);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(274, 27);
        txtPassword.TabIndex = 10;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // btnRegister
        // 
        btnRegister.Location = new Point(27, 520);
        btnRegister.Margin = new Padding(3, 4, 3, 4);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(217, 43);
        btnRegister.TabIndex = 11;
        btnRegister.Text = "Зарегистрироваться";
        // 
        // btnBack
        // 
        btnBack.Location = new Point(267, 520);
        btnBack.Margin = new Padding(3, 4, 3, 4);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(217, 43);
        btnBack.TabIndex = 12;
        btnBack.Text = "Назад";
        // 
        // RegisterForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(777, 720);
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
        Margin = new Padding(3, 4, 3, 4);
        Name = "RegisterForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "RegisterForm";
        ResumeLayout(false);
        PerformLayout();
    }
}
