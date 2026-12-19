using System.Drawing;
using System.Windows.Forms;

namespace BookStore.Forms;

partial class UserManagementForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private DataGridView gridUsers = null!;
    private Label lblRole = null!;
    private ComboBox cmbRole = null!;
    private Button btnChangeRole = null!;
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
        lblTitle.Text = "Управление пользователями";
        gridUsers = new DataGridView();
        gridUsers.Location = new Point(24, 76);
        gridUsers.Size = new Size(600, 260);
        gridUsers.ReadOnly = true;
        gridUsers.AllowUserToAddRows = false;
        gridUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        lblRole = new Label();
        lblRole.AutoSize = true;
        lblRole.Location = new Point(24, 52);
        lblRole.Text = "Новая роль";
        cmbRole = new ComboBox();
        cmbRole.Location = new Point(210, 52);
        cmbRole.Size = new Size(240, 27);
        btnChangeRole = new Button();
        btnChangeRole.Location = new Point(24, 390);
        btnChangeRole.Size = new Size(190, 32);
        btnChangeRole.Text = "Изменить роль";
        btnBack = new Button();
        btnBack.Location = new Point(234, 390);
        btnBack.Size = new Size(190, 32);
        btnBack.Text = "Назад";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "UserManagementForm";
        Controls.Add(lblTitle);
        Controls.Add(gridUsers);
        Controls.Add(lblRole);
        Controls.Add(cmbRole);
        Controls.Add(btnChangeRole);
        Controls.Add(btnBack);
    }
}
