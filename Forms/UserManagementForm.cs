using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BookStore.Forms;

public partial class UserManagementForm : Form
{
    public UserManagementForm()
    {
        InitializeComponent();

        // Привязываем события к методам.
        Load += UserManagementForm_Load;
        btnChangeRole.Click += btnChangeRole_Click;
        btnBack.Click += btnBack_Click;
    }

    // При загрузке формы
    private void UserManagementForm_Load(object? sender, EventArgs e)
    {
        LoadRoles();
        LoadUsers();
    }

    // Заполняем список ролей
    private void LoadRoles()
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            // Берём только три роли — без guest (его назначать нельзя).
            // WHERE RoleName IN ('customer','manager','admin') — фильтр.
            using var cmd = new SqlCommand(
                "SELECT RoleName FROM Roles WHERE RoleName IN ('customer','manager','admin') ORDER BY RoleID",
                conn);
            using var reader = cmd.ExecuteReader();

            cmbRole.Items.Clear();
            while (reader.Read())
                cmbRole.Items.Add(reader.GetString(0));
            if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки ролей: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Загружаем пользователей
    private void LoadUsers()
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
SELECT u.UserID, u.FirstName, u.LastName, u.Email, r.RoleName
FROM Users u
JOIN Roles r ON r.RoleID = u.RoleID
ORDER BY u.UserID", conn);
            var table = new DataTable();
            using (var da = new SqlDataAdapter(cmd)) da.Fill(table);

            gridUsers.DataSource = table;
            if (gridUsers.Columns.Count > 0)
            {
                gridUsers.Columns["UserID"]!.Visible = false;
                gridUsers.Columns["FirstName"]!.HeaderText = "Имя";
                gridUsers.Columns["LastName"]!.HeaderText = "Фамилия";
                gridUsers.Columns["Email"]!.HeaderText = "Email";
                gridUsers.Columns["RoleName"]!.HeaderText = "Роль";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Кнопка Изменить роль
    private void btnChangeRole_Click(object? sender, EventArgs e)
    {
        // Проверяем, что выбран пользователь и роль.
        if (gridUsers.CurrentRow == null)
        {
            MessageBox.Show("Выберите пользователя", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (cmbRole.SelectedItem == null)
        {
            MessageBox.Show("Выберите роль", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Берём ID выбранного пользователя из скрытой колонки UserID.
        var val = gridUsers.CurrentRow.Cells["UserID"].Value;
        if (val == null || val == DBNull.Value) return;
        int userId = Convert.ToInt32(val);

        // Название выбранной роли.
        string roleName = cmbRole.SelectedItem.ToString()!;

        // Нельзя менять роль самому себе (защита от случайной потери админа).
        if (userId == Program.CurrentUser.UserID)
        {
            MessageBox.Show("Нельзя менять роль самому себе", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            // UPDATE с подзапросом: находим RoleID по имени роли и ставим пользователю.
            using var cmd = new SqlCommand(@"
UPDATE Users SET RoleID = (SELECT RoleID FROM Roles WHERE RoleName = @r)
WHERE UserID = @id", conn);
            cmd.Parameters.AddWithValue("@r", roleName);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Роль изменена", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка изменения роли: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Назад
    private void btnBack_Click(object? sender, EventArgs e)
    {
        Close();
    }
}