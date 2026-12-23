using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace BookStore.Forms;
public partial class RegisterForm : Form
{
    public RegisterForm()
    {
        // InitializeComponent — создаёт кнопки, поля
        InitializeComponent();
        btnRegister.Click += btnRegister_Click;
        btnBack.Click += btnBack_Click;
        // Enter = «Зарегистрироваться».
        AcceptButton = btnRegister;
    }
    private void btnRegister_Click(object? sender, EventArgs e)
    {
        // Trim() — убирает пробелы по краям.
        // ToLowerInvariant() — приводит email к нижнему регистру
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
            // Открываем соединение с БД.
            using var conn = Program.Db.GetConnection();
            conn.Open();
            using (var check = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Email = @Email", conn))
            {
                // Подставляем значение в @Email.
                check.Parameters.AddWithValue("@Email", email);
                // ExecuteScalar — выполняет запрос и возвращает первое значение
                // (здесь — число пользователей с таким email). Приводим к int.
                if ((int)check.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Пользователь с таким email уже существует", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            // Добавляем пользователя 
            // SYSDATETIME() — функция SQL Server, возвращает текущие дату и время.
            // Роль берём по имени через подзапрос: (SELECT RoleID FROM Roles WHERE RoleName = @RoleName).
            const string sql = @"
INSERT INTO Users (FirstName, LastName, Email, Phone, PasswordHash, RoleID, RegistrationDate)
VALUES (@FirstName, @LastName, @Email, @Phone, @PasswordHash,
        (SELECT RoleID FROM Roles WHERE RoleName = @RoleName),
        SYSDATETIME());";
            using var cmd = new SqlCommand(sql, conn);
            // Заполняем параметры — подставляем значения из полей формы.
            cmd.Parameters.AddWithValue("@FirstName", firstName);
            cmd.Parameters.AddWithValue("@LastName", lastName);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Phone", phone);
            // Пароль не храним как текст — хешируем через Program.HashPassword.
            cmd.Parameters.AddWithValue("@PasswordHash", Program.HashPassword(password));
            cmd.Parameters.AddWithValue("@RoleName", Program.Roles.Customer);
            // ExecuteNonQuery — выполняет INSERT, возвращает число вставленных строк.
            cmd.ExecuteNonQuery();
            MessageBox.Show("Регистрация успешна. Теперь вы можете войти.", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            // DialogResult = OK — сообщаем вызывающей форме, что всё прошло успешно.
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка регистрации: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void btnBack_Click(object? sender, EventArgs e)
    {
        Close();
    }
    private static bool IsValidEmail(string email)
    {
        try
        {
            // MailAddress разбирает строку как email; если не похоже — исключение.
            var addr = new MailAddress(email);
            // Проверяем, что после разбора строка не изменилась.
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}