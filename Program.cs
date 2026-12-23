using System.Security.Cryptography;
using System.Text;
using BookStore.Database;
using BookStore.Forms;
using Microsoft.Data.SqlClient;
namespace BookStore;
public static class Program
{
    // Чтобы не писать в коде одни и те же строки вручную и не ошибиться в них.
    public static class Roles
    {
        public const string Guest = "guest";       
        public const string Customer = "customer"; 
        public const string Manager = "manager"; 
        public const string Admin = "admin";     
    }
    public static class OrderStatuses
    {
        public const string New = "Новый";      
        public const string Paid = "Оплачен";       
        public const string AccessOpen = "Доступ открыт"; 
    }
    public static class PaymentStatuses
    {
        public const string NotPaid = "Не оплачен"; 
        public const string Paid = "Оплачен";  
    }
    public static class PaymentMethods
    {
        public const string Card = "Банковская карта"; 
        public const string Sbp = "СБП";  
    }
    // Подключение к БД
    // get — только чтение: присвоить новое значение извне нельзя, но сам объект DatabaseConnection создаётся один раз при старте.
    public static DatabaseConnection Db { get; } = new DatabaseConnection();
    // Текущий пользователь
    public static class CurrentUser
    {
        public static int UserID { get; private set; } = 0;
        public static string FirstName { get; private set; } = "";
        public static string LastName { get; private set; } = "";
        public static string Email { get; private set; } = "";
        public static string Phone { get; private set; } = "";
        public static string RoleName { get; private set; } = Roles.Guest; // по умолчанию — гость

        // это то же самое, что метод, который просто возвращает true/false. Нужны, чтобы в формах писать
        // Program.CurrentUser.IsGuest вместо длинного сравнения.
        public static bool IsGuest => RoleName == Roles.Guest;       // сейчас гость?
        public static bool IsCustomer => RoleName == Roles.Customer; 
        public static bool IsManager => RoleName == Roles.Manager;   
        public static bool IsAdmin => RoleName == Roles.Admin;   
        public static bool CanManage => IsManager || IsAdmin;

        // Метод «запомнить пользователя» — вызывается после успешного входа
        // Принимает все данные о пользователе, которые прочитали из БД
        public static void Set(int userId, string firstName, string lastName, string email, string phone, string roleName)
        {
            UserID = userId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            RoleName = roleName;
        }

        // Метод «забыть пользователя» — вызывается при выходе.
        public static void Clear()
        {
            UserID = 0;
            FirstName = "";
            LastName = "";
            Email = "";
            Phone = "";
            RoleName = Roles.Guest; // снова гость
        }
    }
    // Хеширование пароля
    // Соль — случайные байты, которые подмешиваются к паролю,
    // чтобы одинаковые пароли давали разные хеши.
    public static string HashPassword(string password)
    {
        // RandomNumberGenerator.GetBytes(16) — генерирует 16 случайных байт (соль).
        // 16 байт = 128 бит — стандартная длина соли.
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        // ComputeHash - Считаем хеш от соли + пароля
        byte[] hash = ComputeHash(salt, password);
        // Convert.ToBase64String — превращает массив байт в строку, чтобы её можно было удобно хранить в БД
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }
    // Проверка пароля по сохранённому хешу
    public static bool VerifyPassword(string password, string stored)
    {
        // Если в БД пусто — сразу false пароль не подходит
        if (string.IsNullOrEmpty(stored)) return false;
        // Split(':') — режет строку на массив частей по символу ':'
        var parts = stored.Split(':');
        // Если частей не 2 — строка повреждена, считаем пароль неверным.
        if (parts.Length != 2) return false;
        // Обратно из Base64 в байты: соль и ожидаемый хеш.
        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expected = Convert.FromBase64String(parts[1]);
        // Считаем хеш от введённого пароля с той же солью.
        byte[] actual = ComputeHash(salt, password);
        // FixedTimeEquals — сравнивает два массива байт за одинаковое время, чтобы по времени ответа нельзя было угадать, сколько байт совпало.
        // Возвращает true, если массивы одинаковые.
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
    // считает SHA256 от соли + пароля
    // SHA256 превращает любые данные в строку фиксированной длины (32 байта), при этом восстановить исходные данные обратно невозможно.
    private static byte[] ComputeHash(byte[] salt, string password)
    {
        // SHA256.Create() — создаёт объект для хеширования SHA256.
        using var sha = SHA256.Create();
        // MemoryStream — «блокнот в памяти», куда мы пишем байты.
        using var ms = new MemoryStream();
        // Записываем в блокнот соль (16 байт).
        ms.Write(salt, 0, salt.Length);
        // Encoding.UTF8.GetBytes — превращает строку (пароль) в массив байт.
        var pwd = Encoding.UTF8.GetBytes(password);
        // Дописываем в блокнот байты пароля.
        ms.Write(pwd, 0, pwd.Length);
        // ToArray() — берём все записанные в блокнот байты одним массивом.
        // ComputeHash — считает SHA256 от этого массива и возвращает 32 байта.
        return sha.ComputeHash(ms.ToArray());
    }
    // Создаём админа при первом запуске
    public static void EnsureAdmin()
    {
        // checkSql — проверяет, есть ли уже админ с таким email. insertSql — создаёт нового пользователя с ролью Admin.
        const string checkSql = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
        const string insertSql = @"
INSERT INTO Users (FirstName, LastName, Email, Phone, PasswordHash, RoleID, RegistrationDate)
VALUES (@FirstName, @LastName, @Email, @Phone, @PasswordHash,
        (SELECT RoleID FROM Roles WHERE RoleName = @RoleName),
        SYSDATETIME());";
        // using var conn — открываем подключение и «автоматически закрываем»
        // в конце метода (даже если будет исключение).
        using var conn = Db.GetConnection();
        // Open() — физически подключаемся к SQL Server.
        conn.Open();
        // Проверяем: есть ли уже админ с таким email?
        using (var check = new SqlCommand(checkSql, conn))
        {
            // AddWithValue — добавляет параметр @Email со значением.
            // Параметры защищают от SQL-инъекций.
            check.Parameters.AddWithValue("@Email", "admin@bookstore.local");
            // ExecuteScalar — выполняет запрос и возвращает первое значение
            // первой строки (тут — число). Приводим к int.
            if ((int)check.ExecuteScalar() > 0) return; // админ уже есть — выходим
        }
        // Если админа нет — создаём.
        using var cmd = new SqlCommand(insertSql, conn);
        cmd.Parameters.AddWithValue("@FirstName", "Администратор");
        cmd.Parameters.AddWithValue("@LastName", "BookStore");
        cmd.Parameters.AddWithValue("@Email", "admin@bookstore.local");
        cmd.Parameters.AddWithValue("@Phone", "+79990000005");
        cmd.Parameters.AddWithValue("@PasswordHash", HashPassword("Admin123!"));
        cmd.Parameters.AddWithValue("@RoleName", Roles.Admin);
        // ExecuteNonQuery — выполняет INSERT/UPDATE/DELETE, возвращает число строк.
        cmd.ExecuteNonQuery();
    }
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        try
        {
            EnsureAdmin(); // создаём админа, если его нет
        }
        catch (Exception ex)
        {
            // Если не подключились к БД — показываем сообщение и выходим.
            MessageBox.Show("Ошибка подключения к БД: " + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        // Application.Run — запускает главный цикл WinForms
        // и открывает форму LoginForm.
        Application.Run(new LoginForm());
    }
}