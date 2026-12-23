using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace BookStore.Forms;

public partial class BookEditForm : Form
{
    // _bookId — ID редактируемой книги. 0 = добавление новой.
    // readonly — присваивается только в конструкторе.
    private readonly int _bookId;

    // Конструктор без параметров — для дизайнера.
    // : this(0) — по умолчанию «новая книга».
    public BookEditForm() : this(0) { }

    // Основной конструктор.
    public BookEditForm(int bookId)
    {
        // InitializeComponent — создаёт кнопки, поля
        InitializeComponent();
        _bookId = bookId;

        // Привязываем события к методам.
        Load += BookEditForm_Load;
        btnSave.Click += btnSave_Click;
        btnCancel.Click += btnCancel_Click;
    }

    // При загрузке формы
    private void BookEditForm_Load(object? sender, EventArgs e)
    {
        // Заполняем ComboBox издательств и CheckedListBox авторов/жанров.
        LoadPublishers();
        LoadAuthors();
        LoadGenres();

        // Если это редактирование (ID > 0) — загружаем данные книги.
        if (_bookId > 0)
        {
            LoadBook();
        }
    }

    // Загрузка издательств в ComboBox
    private void LoadPublishers()
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT PublisherID, PublisherName FROM Publishers ORDER BY PublisherName", conn);
            using var reader = cmd.ExecuteReader();

            cmbPublisher.Items.Clear();
            while (reader.Read())
            {
                // ComboItem — вспомогательный класс (внизу файла),
                // хранит ID + название. ToString() вернёт название —
                // ComboBox покажет именно его.
                cmbPublisher.Items.Add(new ComboItem(
                    reader.GetInt32(0), reader.GetString(1)));
            }
            // Если что-то есть — выбираем первый пункт.
            if (cmbPublisher.Items.Count > 0)
                cmbPublisher.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки издательств: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Загрузка авторов в CheckedListBox
    private void LoadAuthors()
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT AuthorID, AuthorName FROM Authors ORDER BY AuthorName", conn);
            using var reader = cmd.ExecuteReader();

            clbAuthors.Items.Clear();
            while (reader.Read())
            {
                clbAuthors.Items.Add(new ComboItem(
                    reader.GetInt32(0), reader.GetString(1)));
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки авторов: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Загрузка жанров в CheckedListBox
    private void LoadGenres()
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT GenreID, GenreName FROM Genres ORDER BY GenreName", conn);
            using var reader = cmd.ExecuteReader();

            clbGenres.Items.Clear();
            while (reader.Read())
            {
                clbGenres.Items.Add(new ComboItem(
                    reader.GetInt32(0), reader.GetString(1)));
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки жанров: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Загрузка данных книги при редактировании
    private void LoadBook()
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // Основные поля книги.
            using var cmd = new SqlCommand(@"
SELECT Title, PublisherID, PublicationYear, Description, Price
FROM Books WHERE BookID = @id", conn);
            cmd.Parameters.AddWithValue("@id", _bookId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return;

            txtBookTitle.Text = reader.GetString(0);
            int publisherId = reader.GetInt32(1);
            numPublicationYear.Value = reader.GetInt32(2);
            txtDescription.Text = reader.GetString(3);
            numPrice.Value = reader.GetDecimal(4);
            // Закрываем reader, чтобы можно было выполнить следующие запросы
            // на том же соединении.
            reader.Close();
            // Выбираем издательство в ComboBox по ID.
            for (int i = 0; i < cmbPublisher.Items.Count; i++)
            {
                if (cmbPublisher.Items[i] is ComboItem ci && ci.Id == publisherId)
                {
                    cmbPublisher.SelectedIndex = i;
                    break;
                }
            }

            // Отмечаем авторов книги.
            // HashSet — коллекция без повторов (быстрый поиск «есть ли ID»).
            var authorIds = new HashSet<int>();
            using (var cmdA = new SqlCommand(
                "SELECT AuthorID FROM BookAuthors WHERE BookID = @id", conn))
            {
                cmdA.Parameters.AddWithValue("@id", _bookId);
                using var r = cmdA.ExecuteReader();
                while (r.Read()) authorIds.Add(r.GetInt32(0));
            }
            for (int i = 0; i < clbAuthors.Items.Count; i++)
            {
                if (clbAuthors.Items[i] is ComboItem ci && authorIds.Contains(ci.Id))
                    clbAuthors.SetItemChecked(i, true); // отметить галочкой
            }

            // Отмечаем жанры книги.
            var genreIds = new HashSet<int>();
            using (var cmdG = new SqlCommand(
                "SELECT GenreID FROM BookGenres WHERE BookID = @id", conn))
            {
                cmdG.Parameters.AddWithValue("@id", _bookId);
                using var r = cmdG.ExecuteReader();
                while (r.Read()) genreIds.Add(r.GetInt32(0));
            }
            for (int i = 0; i < clbGenres.Items.Count; i++)
            {
                if (clbGenres.Items[i] is ComboItem ci && genreIds.Contains(ci.Id))
                    clbGenres.SetItemChecked(i, true);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки книги: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Кнопка «Сохранить
    private void btnSave_Click(object? sender, EventArgs e)
    {
        string title = txtBookTitle.Text.Trim();
        string description = txtDescription.Text.Trim();

        // Проверяем, что заполнены обязательные поля.
        if (title.Length == 0 || description.Length == 0 ||
            cmbPublisher.SelectedItem == null)
        {
            MessageBox.Show("Заполните все обязательные поля", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Проверяем цену.
        decimal price = numPrice.Value;
        if (price <= 0)
        {
            MessageBox.Show("Некорректная цена", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Проверяем год.
        int year = (int)numPublicationYear.Value;
        if (year < 1000 || year > 2100)
        {
            MessageBox.Show("Некорректный год издания", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // ID выбранного издательства: SelectedItem — это ComboItem,
        // приводим к ComboItem и берём Id.
        int publisherId = ((ComboItem)cmbPublisher.SelectedItem).Id;

        // Собираем выбранных авторов.
        var authorIds = new List<int>();
        for (int i = 0; i < clbAuthors.Items.Count; i++)
        {
            if (clbAuthors.GetItemChecked(i) && clbAuthors.Items[i] is ComboItem ci)
                authorIds.Add(ci.Id);
        }

        // Собираем выбранные жанры.
        var genreIds = new List<int>();
        for (int i = 0; i < clbGenres.Items.Count; i++)
        {
            if (clbGenres.GetItemChecked(i) && clbGenres.Items[i] is ComboItem ci)
                genreIds.Add(ci.Id);
        }

        // Проверяем, что выбран хотя бы один автор и один жанр.
        if (authorIds.Count == 0)
        {
            MessageBox.Show("Выберите хотя бы одного автора", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (genreIds.Count == 0)
        {
            MessageBox.Show("Выберите хотя бы один жанр", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // Транзакция: либо всё сохранится, либо ничего (если ошибка).
            using var tx = conn.BeginTransaction();

            int bookId = _bookId;

            if (bookId == 0)
            {
                // Новая книга
                // SCOPE_IDENTITY() — ID только что вставленной строки.
                using var insert = new SqlCommand(@"
INSERT INTO Books (Title, PublisherID, PublicationYear, Description, Price, DateAdded, CoverPath)
VALUES (@t, @p, @y, @d, @pr, SYSDATETIME(), NULL);
SELECT SCOPE_IDENTITY();", conn, tx);
                insert.Parameters.AddWithValue("@t", title);
                insert.Parameters.AddWithValue("@p", publisherId);
                insert.Parameters.AddWithValue("@y", year);
                insert.Parameters.AddWithValue("@d", description);
                insert.Parameters.AddWithValue("@pr", price);
                bookId = Convert.ToInt32(insert.ExecuteScalar());
            }
            else
            {
                // Обновление
                using var update = new SqlCommand(@"
UPDATE Books SET Title = @t, PublisherID = @p, PublicationYear = @y,
                 Description = @d, Price = @pr
WHERE BookID = @id", conn, tx);
                update.Parameters.AddWithValue("@t", title);
                update.Parameters.AddWithValue("@p", publisherId);
                update.Parameters.AddWithValue("@y", year);
                update.Parameters.AddWithValue("@d", description);
                update.Parameters.AddWithValue("@pr", price);
                update.Parameters.AddWithValue("@id", bookId);
                update.ExecuteNonQuery();

                // Удаляем старые связи с авторами/жанрами.
                using var delAuthors = new SqlCommand(
                    "DELETE FROM BookAuthors WHERE BookID = @id", conn, tx);
                delAuthors.Parameters.AddWithValue("@id", bookId);
                delAuthors.ExecuteNonQuery();

                using var delGenres = new SqlCommand(
                    "DELETE FROM BookGenres WHERE BookID = @id", conn, tx);
                delGenres.Parameters.AddWithValue("@id", bookId);
                delGenres.ExecuteNonQuery();
            }

            // Добавляем связи с авторами.
            foreach (int authorId in authorIds)
            {
                using var ins = new SqlCommand(
                    "INSERT INTO BookAuthors (BookID, AuthorID) VALUES (@b, @a)", conn, tx);
                ins.Parameters.AddWithValue("@b", bookId);
                ins.Parameters.AddWithValue("@a", authorId);
                ins.ExecuteNonQuery();
            }

            // Добавляем связи с жанрами.
            foreach (int genreId in genreIds)
            {
                using var ins = new SqlCommand(
                    "INSERT INTO BookGenres (BookID, GenreID) VALUES (@b, @g)", conn, tx);
                ins.Parameters.AddWithValue("@b", bookId);
                ins.Parameters.AddWithValue("@g", genreId);
                ins.ExecuteNonQuery();
            }

            // Фиксируем транзакцию.
            tx.Commit();

            MessageBox.Show("Данные книги успешно обновлены", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Сообщаем ManagementForm, что всё ок.
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            // При ошибке транзакция откатится автоматически при Dispose.
            MessageBox.Show("Ошибка обновления данных книги: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Кнопка Отмена
    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // класс для ComboBox/CheckedListBox 
    // нельзя наследоваться (sealed).
    private sealed class ComboItem
    {
        public int Id { get; }   // ID (AuthorID, GenreID, PublisherID)
        public string Name { get; } // Название

        public ComboItem(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // ToString() — то, что увидит пользователь в ComboBox/CheckedListBox.
        public override string ToString() => Name;
    }
}