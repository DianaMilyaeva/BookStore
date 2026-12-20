using System.Security.Cryptography;
using System.Text;
using BookStore.Database;
using BookStore.Forms;
using Microsoft.Data.SqlClient;

namespace BookStore;

internal static class Program
{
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

    public static DatabaseConnection Db { get; } = new DatabaseConnection();

    public static class CurrentUser
    {
        public static int UserID { get; private set; } = 0;
        public static string FirstName { get; private set; } = "";
        public static string LastName { get; private set; } = "";
        public static string Email { get; private set; } = "";
        public static string Phone { get; private set; } = "";
        public static string RoleName { get; private set; } = Roles.Guest;

        public static bool IsGuest => RoleName == Roles.Guest;
        public static bool IsCustomer => RoleName == Roles.Customer;
        public static bool IsManager => RoleName == Roles.Manager;
        public static bool IsAdmin => RoleName == Roles.Admin;
        public static bool CanManage => IsManager || IsAdmin;

        public static void Set(int userId, string firstName, string lastName,
                               string email, string phone, string roleName)
        {
            UserID = userId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Phone = phone;
            RoleName = roleName;
        }

        public static void Clear()
        {
            UserID = 0;
            FirstName = "";
            LastName = "";
            Email = "";
            Phone = "";
            RoleName = Roles.Guest;
        }
    }

    public static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = ComputeHash(salt, password);
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }

    public static bool VerifyPassword(string password, string stored)
    {
        if (string.IsNullOrEmpty(stored)) return false;
        var parts = stored.Split(':');
        if (parts.Length != 2) return false;

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expected = Convert.FromBase64String(parts[1]);
        byte[] actual = ComputeHash(salt, password);
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }

    private static byte[] ComputeHash(byte[] salt, string password)
    {
        using var sha = SHA256.Create();
        using var ms = new MemoryStream();
        ms.Write(salt, 0, salt.Length);
        var pwd = Encoding.UTF8.GetBytes(password);
        ms.Write(pwd, 0, pwd.Length);
        return sha.ComputeHash(ms.ToArray());
    }

    public static void EnsureAdmin()
    {
        const string checkSql = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
        const string insertSql = @"
INSERT INTO Users (FirstName, LastName, Email, Phone, PasswordHash, RoleID, RegistrationDate)
VALUES (@FirstName, @LastName, @Email, @Phone, @PasswordHash,
        (SELECT RoleID FROM Roles WHERE RoleName = @RoleName),
        SYSDATETIME());";

        using var conn = Db.GetConnection();
        conn.Open();

        using (var check = new SqlCommand(checkSql, conn))
        {
            check.Parameters.AddWithValue("@Email", "admin@bookstore.local");
            if ((int)check.ExecuteScalar() > 0) return;
        }

        using var cmd = new SqlCommand(insertSql, conn);
        cmd.Parameters.AddWithValue("@FirstName", "Администратор");
        cmd.Parameters.AddWithValue("@LastName", "BookStore");
        cmd.Parameters.AddWithValue("@Email", "admin@bookstore.local");
        cmd.Parameters.AddWithValue("@Phone", "+79990000005");
        cmd.Parameters.AddWithValue("@PasswordHash", HashPassword("Admin123!"));
        cmd.Parameters.AddWithValue("@RoleName", Roles.Admin);
        cmd.ExecuteNonQuery();
    }

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            EnsureAdmin();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка подключения к БД: " + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new LoginForm());
    }
}