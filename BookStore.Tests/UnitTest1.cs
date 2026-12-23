using NUnit.Framework;
using Microsoft.Data.SqlClient;
namespace BookStore.Tests;

[TestFixture]
public class BookStoreTests
{
    [SetUp]
    public void SetUp()
    {
    }
    // 1. Хеширование пароля: хеш не пустой и не равен самому паролю.
    [Test]
    public void HashPassword_CreatesNonEmptyHash()
    {
        string password = "Admin123!";
        string hash = Program.HashPassword(password);
        Assert.That(hash, Is.Not.Null.And.Not.Empty, "Хеш не должен быть пустым");
        Assert.That(hash, Is.Not.EqualTo(password), "Хеш не должен совпадать с паролем");
    }

    // 2. Проверка пароля: правильный пароль проходит.
    [Test]
    public void VerifyPassword_AcceptsCorrectPassword()
    {
        string password = "Test123!";
        string hash = Program.HashPassword(password);
        bool result = Program.VerifyPassword(password, hash);
        Assert.That(result, Is.True, "Правильный пароль должен проходить проверку");
    }

    // 3. Проверка пароля: неправильный пароль не проходит.
    [Test]
    public void VerifyPassword_RejectsWrongPassword()
    {
        string hash = Program.HashPassword("Test123!");

        bool result = Program.VerifyPassword("Wrong123!", hash);

        Assert.That(result, Is.False, "Неправильный пароль не должен проходить проверку");
    }

    // 4. Константы статусов заказа совпадают с БД.
    [Test]
    public void OrderStatuses_AreCorrect()
    {
        Assert.That(Program.OrderStatuses.New, Is.EqualTo("Новый"));
        Assert.That(Program.OrderStatuses.Paid, Is.EqualTo("Оплачен"));
        Assert.That(Program.OrderStatuses.AccessOpen, Is.EqualTo("Доступ открыт"));
    }

    // BLACKBOX-ТЕСТЫ

    // 5. Подключение к БД работает, ролей не меньше 4.
    [Test]
    public void Database_Connection_RolesExist()
    {
        using var conn = Program.Db.GetConnection();
        conn.Open();
        using var cmd = new SqlCommand("SELECT COUNT(*) FROM Roles", conn);
        int count = (int)cmd.ExecuteScalar();
        Assert.That(count, Is.GreaterThanOrEqualTo(4), "В таблице Roles должно быть не меньше 4 ролей");
    }
    // 6. Админ создан (EnsureAdmin).
    [Test]
    public void Database_AdminExists()
    {
        using var conn = Program.Db.GetConnection();
        conn.Open();
        using var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM Users WHERE Email = 'admin@bookstore.local'", conn);
        int count = (int)cmd.ExecuteScalar();
        Assert.That(count, Is.GreaterThan(0), "Админ admin@bookstore.local должен существовать");
    }
}