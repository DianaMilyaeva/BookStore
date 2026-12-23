using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace BookStore.Forms;
// partial — «часть класса». Вторая часть — в файле AuthorsGenresPublishersForm.Designer.cs.
// Компилятор склеивает их в один класс.
public partial class AuthorsGenresPublishersForm : Form
{
    // Конструктор формы — вызывается, когда форму создают (new AuthorsGenresPublishersForm()).
    public AuthorsGenresPublishersForm()
    {
        // InitializeComponent — создаёт кнопки, гриды, лейблы (из .Designer.cs).
        InitializeComponent();

        // Привязываем события к методам.
        // Событие «форма загрузилась» → метод AuthorsGenresPublishersForm_Load.
        Load += AuthorsGenresPublishersForm_Load;
        // Каждая кнопка привязана к своему методу-обработчику.
        // Когда пользователь нажмёт кнопку — WinForms вызовет этот метод.
        btnAddAuthor.Click += btnAddAuthor_Click;
        btnEditAuthor.Click += btnEditAuthor_Click;
        btnDeleteAuthor.Click += btnDeleteAuthor_Click;
        btnAddGenre.Click += btnAddGenre_Click;
        btnEditGenre.Click += btnEditGenre_Click;
        btnDeleteGenre.Click += btnDeleteGenre_Click;
        btnAddPublisher.Click += btnAddPublisher_Click;
        btnEditPublisher.Click += btnEditPublisher_Click;
        btnDeletePublisher.Click += btnDeletePublisher_Click;
        btnBack.Click += btnBack_Click;
    }

    // При загрузке формы
    private void AuthorsGenresPublishersForm_Load(object? sender, EventArgs e)
    {
        // Загружаем все три таблицы (авторы, жанры, издательства) в три грида.
        LoadAll();
    }

    // Загрузка всех трёх таблиц
    private void LoadAll()
    {
        // Загружаем авторов:
        // - грид gridAuthors,
        // - SQL-запрос: взять AuthorID и AuthorName, отсортировать по имени,
        // - колонка с ID — AuthorID (её скроем),
        // - колонка с названием — AuthorName,
        // - заголовок колонки — «Автор».
        LoadGrid(gridAuthors,
            "SELECT AuthorID, AuthorName FROM Authors ORDER BY AuthorName",
            "AuthorID", "AuthorName", "Автор");

        // То же для жанров.
        LoadGrid(gridGenres,
            "SELECT GenreID, GenreName FROM Genres ORDER BY GenreName",
            "GenreID", "GenreName", "Жанр");

        // То же для издательств.
        LoadGrid(gridPublishers,
            "SELECT PublisherID, PublisherName FROM Publishers ORDER BY PublisherName",
            "PublisherID", "PublisherName", "Издательство");
    }

    // Универсальная загрузка грида
    // Принимает: грид, SQL, имя колонки с ID, имя колонки с названием, заголовок.
    // Один метод используется для трёх гридов, чтобы не дублировать код.
    private void LoadGrid(DataGridView grid, string sql, string idCol, string nameCol, string header)
    {
        try
        {
            // Открываем соединение с БД.
            // using — «после окончания блока освободить соединение».
            using var conn = Program.Db.GetConnection();
            conn.Open(); // физически подключаемся к SQL Server
            // SqlCommand — объект, который отправляет SQL-запрос в БД.
            using var cmd = new SqlCommand(sql, conn);
            // DataTable — «таблица в памяти».
            var table = new DataTable();
            // SqlDataAdapter — «мост» между SQL-запросом и DataTable.
            // Fill(table) — выполняет запрос и заполняет таблицу строками.
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(table);
            }
            // Привязываем таблицу к DataGridView — строки появятся автоматически.
            grid.DataSource = table;
            // Настраиваем колонки, если они есть.
            if (grid.Columns.Count > 0)
            {
                // Visible = false — скрываем колонку с ID (пользователю она не нужна).
                grid.Columns[idCol]!.Visible = false;
                // HeaderText — заголовок колонки (то, что видит пользователь).
                grid.Columns[nameCol]!.HeaderText = header;
            }
        }
        catch (Exception ex)
        {
            // Если что-то пошло не так — показываем сообщение с текстом ошибки.
            MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Получить ID из выделенной строки грида
    // Принимает: грид и имя колонки с ID.
    // Возвращает ID или 0, если ничего не выбрано.
    private int SelectedId(DataGridView grid, string idCol)
    {
        // CurrentRow — выделенная строка; если её нет — null.
        // Если строки нет, возвращаем 0 («ничего не выбрано»).
        if (grid.CurrentRow == null) return 0;
        // Cells[idCol].Value — значение в нужной колонке выделенной строки.
        var val = grid.CurrentRow.Cells[idCol].Value;
        // Если значение null или DBNull (пусто в БД) — 0.
        // Иначе — превращаем в int через Convert.ToInt32 и возвращаем.
        return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
    }

    // Авторы 
    // Кнопка Добавить автора
    private void btnAddAuthor_Click(object? sender, EventArgs e)
    {
        // Открываем TextEditForm — универсальную форму ввода одной строки.
        // Первый параметр — заголовок («Автор»), второй — начальное значение ("" — пусто).
        var f = new TextEditForm("Автор", "");
        // ShowDialog() — открываем форму модально (пока не закроют — сюда не вернёмся).
        // ShowDialog возвращает DialogResult: OK (нажали «Сохранить») или Cancel.
        // f.Value — свойство формы, куда она сохраняет введённое значение.
        // Условие: если OK И значение не пустое — добавляем автора.
        if (f.ShowDialog() == DialogResult.OK && f.Value.Length > 0)
        {
            // Вызываем InsertItem: таблица Authors, колонка AuthorName, значение — f.Value.
            InsertItem("Authors", "AuthorName", f.Value);
        }

        // Перезагружаем все гриды (чтобы новый автор появился в списке).
        LoadAll();
    }

    // Кнопка Изменить автора
    private void btnEditAuthor_Click(object? sender, EventArgs e)
    {
        // Берём ID выбранного автора из грида (0 — ничего не выбрано).
        int id = SelectedId(gridAuthors, "AuthorID");
        if (id == 0)
        {
            // Если не выбрано — предупреждаем и выходим.
            MessageBox.Show("Выберите автора", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Открываем форму ввода с заголовком «Автор».
        var f = new TextEditForm("Автор", "");
        if (f.ShowDialog() == DialogResult.OK && f.Value.Length > 0)
        {
            // Обновляем: таблица Authors, колонка AuthorName, ID = id,
            // колонка с ID = AuthorID, новое значение = f.Value.
            UpdateItem("Authors", "AuthorName", id, "AuthorID", f.Value);
        }

        LoadAll(); // перезагружаем гриды
    }

    // Кнопка Удалить автора
    private void btnDeleteAuthor_Click(object? sender, EventArgs e)
    {
        int id = SelectedId(gridAuthors, "AuthorID");
        if (id == 0)
        {
            MessageBox.Show("Выберите автора", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Подтверждение: YesNo — кнопки «Да/Нет».
        // answer — результат (DialogResult.Yes или DialogResult.No).
        var answer = MessageBox.Show("Удалить автора?", "Подтверждение",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        // Если нажали не «Да» — выходим, ничего не удаляем.
        if (answer != DialogResult.Yes) return;

        // Удаляем: таблица Authors, колонка AuthorID, ID = id.
        DeleteItem("Authors", "AuthorID", id);

        LoadAll();
    }

    // Жанры 
    // Всё аналогично авторам — только другие таблица/колонки/подписи.
    private void btnAddGenre_Click(object? sender, EventArgs e)
    {
        var f = new TextEditForm("Жанр", "");
        if (f.ShowDialog() == DialogResult.OK && f.Value.Length > 0)
            InsertItem("Genres", "GenreName", f.Value);
        LoadAll();
    }

    private void btnEditGenre_Click(object? sender, EventArgs e)
    {
        int id = SelectedId(gridGenres, "GenreID");
        if (id == 0)
        {
            MessageBox.Show("Выберите жанр", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var f = new TextEditForm("Жанр", "");
        if (f.ShowDialog() == DialogResult.OK && f.Value.Length > 0)
            UpdateItem("Genres", "GenreName", id, "GenreID", f.Value);
        LoadAll();
    }

    private void btnDeleteGenre_Click(object? sender, EventArgs e)
    {
        int id = SelectedId(gridGenres, "GenreID");
        if (id == 0)
        {
            MessageBox.Show("Выберите жанр", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var answer = MessageBox.Show("Удалить жанр?", "Подтверждение",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;
        DeleteItem("Genres", "GenreID", id);
        LoadAll();
    }

    // Издательства
    private void btnAddPublisher_Click(object? sender, EventArgs e)
    {
        var f = new TextEditForm("Издательство", "");
        if (f.ShowDialog() == DialogResult.OK && f.Value.Length > 0)
            InsertItem("Publishers", "PublisherName", f.Value);
        LoadAll();
    }

    private void btnEditPublisher_Click(object? sender, EventArgs e)
    {
        int id = SelectedId(gridPublishers, "PublisherID");
        if (id == 0)
        {
            MessageBox.Show("Выберите издательство", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var f = new TextEditForm("Издательство", "");
        if (f.ShowDialog() == DialogResult.OK && f.Value.Length > 0)
            UpdateItem("Publishers", "PublisherName", id, "PublisherID", f.Value);
        LoadAll();
    }

    private void btnDeletePublisher_Click(object? sender, EventArgs e)
    {
        int id = SelectedId(gridPublishers, "PublisherID");
        if (id == 0)
        {
            MessageBox.Show("Выберите издательство", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var answer = MessageBox.Show("Удалить издательство?", "Подтверждение",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;
        DeleteItem("Publishers", "PublisherID", id);
        LoadAll();
    }

    // Кнопка «Назад» — просто закрываем форму
    private void btnBack_Click(object? sender, EventArgs e)
    {
        Close();
    }

    // Общие SQL-операции 
    // Принимают имя таблицы и колонок параметрами,
    // чтобы не писать три одинаковых метода для авторов/жанров/издательств.

    // INSERT: добавить новую строку 
    private void InsertItem(string table, string nameCol, string value)
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // Склеиваем SQL из частей:
            // "INSERT INTO " + table + " (" + nameCol + ") VALUES (@v)"
            // Например: INSERT INTO Authors (AuthorName) VALUES (@v)
            //
            // Это безопасно, потому что table и nameCol — наши же константы из кода
            // ("Authors", "AuthorName" и т.д.), а не пользовательский ввод.
            // Пользовательское значение (value) передаётся через параметр @v —
            // это защищает от SQL-инъекций.
            using var cmd = new SqlCommand(
                "INSERT INTO " + table + " (" + nameCol + ") VALUES (@v)", conn);

            // Подставляем значение вместо @v.
            cmd.Parameters.AddWithValue("@v", value);

            // ExecuteNonQuery — выполняет INSERT, возвращает число вставленных строк.
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void UpdateItem(string table, string nameCol, int id, string idCol, string value)
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // SQL: "UPDATE " + table + " SET " + nameCol + " = @v WHERE " + idCol + " = @id"
            using var cmd = new SqlCommand(
                "UPDATE " + table + " SET " + nameCol + " = @v WHERE " + idCol + " = @id", conn);

            // Новое значение и ID — в параметры (защита от SQL-инъекций).
            cmd.Parameters.AddWithValue("@v", value);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery(); // выполняем UPDATE
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    private void DeleteItem(string table, string idCol, int id)
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // SQL: "DELETE FROM " + table + " WHERE " + idCol + " = @id"
            // Например: DELETE FROM Authors WHERE AuthorID = @id
            using var cmd = new SqlCommand(
                "DELETE FROM " + table + " WHERE " + idCol + " = @id", conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery(); // выполняем DELETE
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}