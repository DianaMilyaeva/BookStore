using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BookStore.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        btnLogin.Click += BtnLogin_Click;
        btnRegister.Click += BtnRegister_Click;
        AcceptButton = btnLogin;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim().ToLowerInvariant();
        string password = txtPassword.Text;

        // 1. Все обязательные поля заполнены?
        if (email.Length == 0 || password.Length == 0)
        {
            MessageBox.Show("Заполните все поля", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // 2. Формат email корректен?
        if (!IsValidEmail(email))
        {
            MessageBox.Show("Некорректный формат email", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // 3. Поиск пользователя по email
            const string sql = @"
SELECT u.UserID, u.FirstName, u.LastName, u.Email, u.Phone, u.PasswordHash, r.RoleName
FROM Users u
JOIN Roles r ON r.RoleID = u.RoleID
WHERE u.Email = @Email";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Email", email);

            using var reader = cmd.ExecuteReader();

            // 4. Пользователь с таким email найден?
            if (!reader.Read())
            {
                var answer = MessageBox.Show(
                    "Пользователь не найден. Создать аккаунт?",
                    "Вход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    reader.Close();
                    var reg = new RegisterForm();
                    reg.ShowDialog();
                }
                return;
            }

            // 5. Проверка пароля по хешу
            string storedHash = reader.GetString(5);
            if (!Program.VerifyPassword(password, storedHash))
            {
                MessageBox.Show("Неверный пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 6. Получить данные пользователя и его роль
            Program.CurrentUser.Set(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(6));

            reader.Close();

            // 7. Авторизовать и открыть каталог
            Hide();
            var catalog = new CatalogForm();
            catalog.FormClosed += (_, _) => Close();
            catalog.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка входа: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        var reg = new RegisterForm();
        reg.ShowDialog();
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