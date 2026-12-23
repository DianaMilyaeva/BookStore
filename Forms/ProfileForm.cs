using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace BookStore.Forms;
public partial class ProfileForm : Form
{
    public ProfileForm()
    {
        // InitializeComponent — создаёт кнопки, поля
        InitializeComponent();
        // Привязываем события к методам.
        Load += ProfileForm_Load;
        btnSave.Click += btnSave_Click;
        btnOrders.Click += btnOrders_Click;
        btnLogout.Click += btnLogout_Click;
        btnBack.Click += btnBack_Click;
    }

    // При загрузке формы
    private void ProfileForm_Load(object? sender, EventArgs e)
    {
        // Заполняем поля текущими данными пользователя (из Program.CurrentUser).
        txtFirstName.Text = Program.CurrentUser.FirstName;
        txtLastName.Text = Program.CurrentUser.LastName;
        txtEmail.Text = Program.CurrentUser.Email;
    }

    // Кнопка Сохранить
    private void btnSave_Click(object? sender, EventArgs e)
    {
        // Читаем данные из полей.
        // Trim — убрать пробелы по краям.
        // ToLowerInvariant — email в нижний регистр.
        string firstName = txtFirstName.Text.Trim();
        string lastName = txtLastName.Text.Trim();
        string email = txtEmail.Text.Trim().ToLowerInvariant();
        // Проверяем, что поля заполнены.
        if (firstName.Length == 0 || lastName.Length == 0 || email.Length == 0)
        {
            MessageBox.Show("Заполните все поля", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            // Проверяем, не занят ли email другим пользователем.
            // UserID <> @id — «все, кроме меня».
            using (var check = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Email = @Email AND UserID <> @id", conn))
            {
                check.Parameters.AddWithValue("@Email", email);
                check.Parameters.AddWithValue("@id", Program.CurrentUser.UserID);
                if ((int)check.ExecuteScalar() > 0)
                {
                    MessageBox.Show("Этот email уже занят", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            // Обновляем данные пользователя.
            using var cmd = new SqlCommand(
                "UPDATE Users SET FirstName = @f, LastName = @l, Email = @e WHERE UserID = @id",
                conn);
            cmd.Parameters.AddWithValue("@f", firstName);
            cmd.Parameters.AddWithValue("@l", lastName);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@id", Program.CurrentUser.UserID);
            cmd.ExecuteNonQuery();
            // Обновляем Program.CurrentUser, чтобы новые данные были видны
            // в других формах без повторного входа.
            Program.CurrentUser.Set(
                Program.CurrentUser.UserID,
                firstName, lastName, email,
                Program.CurrentUser.Phone,
                Program.CurrentUser.RoleName);

            MessageBox.Show("Данные сохранены", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Кнопка Мои заказы
    private void btnOrders_Click(object? sender, EventArgs e)
    {
        // false = «показывать только свои заказы».
        var orders = new OrdersForm(false);
        orders.ShowDialog();
    }

    // Кнопка Выйти
    private void btnLogout_Click(object? sender, EventArgs e)
    {
        // Очищаем текущего пользователя и закрываем форму.
        Program.CurrentUser.Clear();
        Close();
    }

    // Кнопка Назад
    private void btnBack_Click(object? sender, EventArgs e)
    {
        Close();
    }
}