using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BookStore.Forms;

public partial class RegisterForm : Form
{
    public RegisterForm()
    {
        InitializeComponent();
        btnRegister.Click += BtnRegister_Click;
        btnBack.Click += BtnBack_Click;
        AcceptButton = btnRegister;
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        string firstName = txtFirstName.Text.Trim();
        string lastName = txtLastName.Text.Trim();
        string email = txtEmail.Text.Trim().ToLowerInvariant();
        string phone = txtPhone.Text.Trim();
        string password = txtPassword.Text;

        if (firstName.Length == 0 || lastName.Length == 0 ||
            email.Length == 0 || phone.Length == 0 || password.Length == 0)
        {
            MessageBox.Show("Заполните все поля", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!IsValidEmail(email))
        {
            MessageBox.Show("Некорректный формат email", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (password.Length < 6)
        {
            MessageBox.Show("Пароль должен быть не менее 6 символов", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            using (var check = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Email = @Email", conn))
            {
                check.Parameters.AddWithValue("@Email", email);
                if ((int)check.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Пользователь с таким email уже существует", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            const string sql = @"
INSERT INTO Users (FirstName, LastName, Email, Phone, PasswordHash, RoleID, RegistrationDate)
VALUES (@FirstName, @LastName, @Email, @Phone, @PasswordHash,
        (SELECT RoleID FROM Roles WHERE RoleName = @RoleName),
        SYSDATETIME());";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FirstName", firstName);
            cmd.Parameters.AddWithValue("@LastName", lastName);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Phone", phone);
            cmd.Parameters.AddWithValue("@PasswordHash", Program.HashPassword(password));
            cmd.Parameters.AddWithValue("@RoleName", Program.Roles.Customer);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Регистрация успешна. Теперь вы можете войти.", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка регистрации: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnBack_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}