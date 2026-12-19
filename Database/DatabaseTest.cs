using System;
using System.Windows.Forms;

namespace BookStore.Database
{
    public class DatabaseTest
    {
        public void TestConnection()
        {
            DatabaseConnection db = new DatabaseConnection();

            try
            {
                using (var connection = db.GetConnection())
                {
                    connection.Open();
                    MessageBox.Show(
                        "Подключение к базе данных успешно!",
                        "Подключение к БД",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка подключения: " + ex.Message,
                    "Подключение к БД",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
