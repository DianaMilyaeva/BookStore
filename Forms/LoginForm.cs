using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace BookStore.Forms;
public partial class LoginForm : Form
{
    public LoginForm()
    {
        // создаёт кнопки, текстовые поля и т.д.
        InitializeComponent();
        btnLogin.Click += btnLogin_Click;
        btnRegister.Click += btnRegister_Click;
        // AcceptButton — какая кнопка срабатывает при нажатии Enter.
        AcceptButton = btnLogin;
    }
    // Войти
    private void btnLogin_Click(object? sender, EventArgs e)
    {
        // Trim() — убирает пробелы в начале и конце строки.
        // ToLowerInvariant() — приводит строку к нижнему регистру
        string email = txtEmail.Text.Trim().ToLowerInvariant();
        string password = txtPassword.Text;
        if (email.Length == 0 || password.Length == 0)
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
        try
        {
            // using var conn — открываем соединение, оно закроется в конце метода.
            using var conn = Program.Db.GetConnection();
            conn.Open(); // физически подключаемся к БД
            const string sql = @"
SELECT u.UserID, u.FirstName, u.LastName, u.Email, u.Phone, u.PasswordHash, r.RoleName
FROM Users u
JOIN Roles r ON r.RoleID = u.RoleID
WHERE u.Email = @Email";
            // SqlCommand — объект, который отправляет SQL-запрос в БД.
            using var cmd = new SqlCommand(sql, conn);
            // AddWithValue — подставляет значение вместо @Email.
            cmd.Parameters.AddWithValue("@Email", email);
            // ExecuteReader — выполняет SELECT и возвращает объект для чтения строк.
            using var reader = cmd.ExecuteReader();
            // reader.Read() — переходит к следующей строке результата.
            // Возвращает true, если строка есть, и false, если строк больше нет.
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
            // пароль по хешу 
            // GetString(5) — 6-я колонка
            // 0=UserID, 1=FirstName, 2=LastName, 3=Email, 4=Phone, 5=PasswordHash, 6=RoleName.
            string storedHash = reader.GetString(5);
            // Program.VerifyPassword — сравнивает введённый пароль с хешем из БД.
            if (!Program.VerifyPassword(password, storedHash))
            {
                MessageBox.Show("Неверный пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Program.CurrentUser.Set — заполняет static-поля текущего пользователя.
            // Читаем оставшиеся поля из той же строки reader.
            Program.CurrentUser.Set(
                reader.GetInt32(0),   
                reader.GetString(1),  
                reader.GetString(2),  
                reader.GetString(3), 
                reader.GetString(4), 
                reader.GetString(6)); 
            // Закрываем reader (он держит соединение открытым)
            reader.Close();
            // Hide() — убираем LoginForm (не закрываем, чтобы приложение не завершилось).
            Hide();
            var catalog = new CatalogForm();
            catalog.FormClosed += OnCatalogClosed;
            // Show() — показываем форму без блокировки
            catalog.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка входа: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    // Обработчик события FormClosed для CatalogForm.
    private void OnCatalogClosed(object? sender, FormClosedEventArgs e)
    {
        Close();
    }
    private void btnRegister_Click(object? sender, EventArgs e)
    {
        var reg = new RegisterForm();
        reg.ShowDialog();
    }
    private static bool IsValidEmail(string email)
    {
        try
        {
            // MailAddress — класс, который умеет разбирать email.
            // Если строка не похожа на email — выбрасывает исключение.
            var addr = new MailAddress(email);
            // Проверяем, что email не изменился после разбора
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}