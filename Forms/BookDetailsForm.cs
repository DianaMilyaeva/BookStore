using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace BookStore.Forms;

public partial class BookDetailsForm : Form
{
    // _bookId — ID книги, которую показываем.
    // readonly — присвоить значение можно только в конструкторе (после — нельзя).
    // Это защищает от случайного изменения ID после открытия формы.
    private readonly int _bookId;
    // Конструктор без параметров.
    public BookDetailsForm() : this(0) { }

    // Основной конструктор — принимает ID книги.
    public BookDetailsForm(int bookId)
    {
        // InitializeComponent — создаёт контролы из .Designer.cs.
        InitializeComponent();
        // Запоминаем ID.
        _bookId = bookId;
        // Привязываем события к методам.
        // Load — форма загружается (перед показом).
        Load += BookDetailsForm_Load;
        btnBack.Click += btnBack_Click;
        btnAddToCart.Click += btnAddToCart_Click;
    }

    // При загрузке формы
    private void BookDetailsForm_Load(object? sender, EventArgs e)
    {
        // Кнопка «В корзину» видна только авторизованным (не гостю).
        btnAddToCart.Visible = !Program.CurrentUser.IsGuest;

        // Загружаем данные книги из БД.
        LoadBook();
    }

    // Загрузка книги 
    private void LoadBook()
    {
        // Если ID не задан — ничего не делаем.
        if (_bookId <= 0) return;
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            // SQL-запрос: берём книгу по ID + издательство + склеенные авторы и жанры.
            // STRING_AGG(...) — склеивает строки через запятую в одну строку.
            // ISNULL(..., N'') — если результат NULL (авторов/жанров нет),
            //                    заменяем на пустую строку.
            const string sql = @"
SELECT b.Title, b.PublicationYear, b.Description, b.Price, b.CoverPath, p.PublisherName,
       ISNULL((SELECT STRING_AGG(a.AuthorName, ', ')
               FROM BookAuthors ba JOIN Authors a ON a.AuthorID = ba.AuthorID
               WHERE ba.BookID = b.BookID), N'') AS Authors,
       ISNULL((SELECT STRING_AGG(g.GenreName, ', ')
               FROM BookGenres bg JOIN Genres g ON g.GenreID = bg.GenreID
               WHERE bg.BookID = b.BookID), N'') AS Genres
FROM Books b
JOIN Publishers p ON p.PublisherID = b.PublisherID
WHERE b.BookID = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", _bookId);
            using var reader = cmd.ExecuteReader();
            // Если книги с таким ID нет — сообщаем и закрываем форму.
            if (!reader.Read())
            {
                MessageBox.Show("Книга не найдена", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }
            // Читаем колонки по индексам (0=Title, 1=Year, 2=Description,
            // 3=Price, 4=CoverPath, 5=PublisherName, 6=Authors, 7=Genres).
            // GetString(0) — взять строку из колонки 0.
            // GetInt32(1) — взять int из колонки 1.
            // GetDecimal(3) — взять decimal (деньги) из колонки 3.
            lblTitle.Text = reader.GetString(0);
            lblYear.Text = "Год издания: " + reader.GetInt32(1);
            lblDescription.Text = "Описание: " + reader.GetString(2);
            // ToString("0.00") — форматируем сумму: два знака после запятой.
            lblPrice.Text = "Цена: " + reader.GetDecimal(3).ToString("0.00") + " ₽";
            // IsDBNull(4) — «в колонке 4 пусто?» (в БД NULL).
            // Если пусто — null, иначе — строку.
            string coverPath = reader.IsDBNull(4) ? null : reader.GetString(4);
            lblPublisher.Text = "Издательство: " + reader.GetString(5);
            lblAuthors.Text = "Автор(ы): " + reader.GetString(6);
            lblGenres.Text = "Жанр(ы): " + reader.GetString(7);
            // Показываем обложку (или ничего, если её нет).
            SetCover(coverPath);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки книги: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    //  Показ обложки 
    private void SetCover(string coverPath)
    {
        try
        {
            // Если путь не пустой — пробуем загрузить картинку.
            if (!string.IsNullOrWhiteSpace(coverPath))
            {
                // Path.IsPathRooted — «это абсолютный путь?» (C:\...).
                // Если нет — считаем относительно папки .exe.
                string full = Path.IsPathRooted(coverPath)
                    ? coverPath
                    : Path.Combine(AppContext.BaseDirectory, coverPath);

                // File.Exists — «файл реально есть?».
                if (File.Exists(full))
                {
                    using var fs = new FileStream(full, FileMode.Open, FileAccess.Read);
                    picCover.Image = Image.FromStream(fs);
                    return; // картинка показана — выходим
                }
            }
            // Если ничего не нашли — просто убираем картинку.
            picCover.Image = null;
        }
        catch
        {
            picCover.Image = null;
        }
    }

    // Кнопка «Назад» 
    private void btnBack_Click(object? sender, EventArgs e)
    {
        Close();
    }

    // Кнопка В корзину
    private void btnAddToCart_Click(object? sender, EventArgs e)
    {
        // 1. Гость не может добавлять в корзину.
        if (Program.CurrentUser.IsGuest)
        {
            MessageBox.Show("Добавление в корзину недоступно", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // 2. ID книги должен быть задан.
        if (_bookId <= 0)
        {
            MessageBox.Show("Книга не выбрана", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // Получаем или создаём корзину пользователя.
            int cartId = GetOrCreateCart(conn);

            // Уже в корзине?
            if (IsInCart(conn, cartId, _bookId))
            {
                MessageBox.Show("Книга уже в корзине", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Уже куплена?
            if (IsAlreadyBought(conn, _bookId))
            {
                MessageBox.Show("Эта книга уже куплена", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Добавляем в корзину.
            using (var insert = new SqlCommand(
                "INSERT INTO CartItems (CartID, BookID, AddedAt) VALUES (@cid, @bid, SYSDATETIME())",
                conn))
            {
                insert.Parameters.AddWithValue("@cid", cartId);
                insert.Parameters.AddWithValue("@bid", _bookId);
                insert.ExecuteNonQuery();
            }

            MessageBox.Show("Книга успешно добавлена в корзину", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка добавления книги в корзину: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private int GetOrCreateCart(SqlConnection conn)
    {
        // Ищем корзину пользователя.
        using var getCart = new SqlCommand(
            "SELECT CartID FROM Carts WHERE UserID = @uid", conn);
        getCart.Parameters.AddWithValue("@uid", Program.CurrentUser.UserID);
        var res = getCart.ExecuteScalar();

        // Если нашли — возвращаем ID.
        if (res != null) return Convert.ToInt32(res);

        // Если нет — создаём новую (SCOPE_IDENTITY() вернёт её ID).
        using var createCart = new SqlCommand(
            "INSERT INTO Carts (UserID, CreatedAt) VALUES (@uid, SYSDATETIME()); SELECT SCOPE_IDENTITY();",
            conn);
        createCart.Parameters.AddWithValue("@uid", Program.CurrentUser.UserID);
        return Convert.ToInt32(createCart.ExecuteScalar());
    }

    private bool IsInCart(SqlConnection conn, int cartId, int bookId)
    {
        using var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM CartItems WHERE CartID = @cid AND BookID = @bid", conn);
        cmd.Parameters.AddWithValue("@cid", cartId);
        cmd.Parameters.AddWithValue("@bid", bookId);
        return (int)cmd.ExecuteScalar() > 0;
    }
    private bool IsAlreadyBought(SqlConnection conn, int bookId)
    {
        using var cmd = new SqlCommand(@"
SELECT COUNT(*)
FROM Orders o
JOIN OrderItems oi ON oi.OrderID = o.OrderID
WHERE o.UserID = @uid AND oi.BookID = @bid
  AND o.OrderStatus IN (@paid, @open)", conn);
        cmd.Parameters.AddWithValue("@uid", Program.CurrentUser.UserID);
        cmd.Parameters.AddWithValue("@bid", bookId);
        cmd.Parameters.AddWithValue("@paid", Program.OrderStatuses.Paid);
        cmd.Parameters.AddWithValue("@open", Program.OrderStatuses.AccessOpen);
        return (int)cmd.ExecuteScalar() > 0;
    }
}