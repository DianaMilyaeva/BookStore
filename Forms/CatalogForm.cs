using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace BookStore.Forms;
public partial class CatalogForm : Form
{
    // _loading — флаг «мы сейчас загружаем данные».
    // Нужен, чтобы события изменения ComboBox не вызывали LoadBooks повторно,
    // когда мы сами заполняем список (например, при загрузке формы).
    private bool _loading;
    public CatalogForm()
    {
        // InitializeComponent — создаёт кнопки, поля
        InitializeComponent();
        // Заполняем выпадающий список сортировки.
        // Clear() — очистить старые элементы (если были).
        cmbSort.Items.Clear();
        cmbSort.Items.Add("Цена: по возрастанию");
        cmbSort.Items.Add("Цена: по убыванию");
        // SelectedIndex = 0 — выбираем первый пункт по умолчанию.
        cmbSort.SelectedIndex = 0;
        // Привязываем события к методам.
        // Load — событие «форма загрузилась» (перед показом).
        Load += CatalogForm_Load;
        btnSearch.Click += btnSearch_Click;
        // SelectedIndexChanged — «пользователь выбрал другой пункт».
        cmbAuthor.SelectedIndexChanged += cmbAuthor_SelectedIndexChanged;
        cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;
        // SelectionChanged — «выделение в таблице изменилось».
        gridBooks.SelectionChanged += gridBooks_SelectionChanged;
        // CellDoubleClick — «двойной клик по ячейке» (e.RowIndex — номер строки).
        gridBooks.CellDoubleClick += gridBooks_CellDoubleClick;
        btnDetails.Click += btnDetails_Click;
        btnAddToCart.Click += btnAddToCart_Click;
        btnCart.Click += btnCart_Click;
        btnProfile.Click += btnProfile_Click;
        btnManagement.Click += btnManagement_Click;
        btnLogout.Click += btnLogout_Click;
    }

    // При загрузке формы 
    private void CatalogForm_Load(object? sender, EventArgs e)
    {
        ApplyRoleUi();  // скрываем кнопки, которые не положены роли
        LoadAuthors();  // заполняем ComboBox авторов
        LoadBooks();    // загружаем книги
    }

    // Скрываем/показываем кнопки в зависимости от роли.
    private void ApplyRoleUi()
    {
        // ! — отрицание. !IsGuest = «не гость» (т.е. авторизован).
        bool auth = !Program.CurrentUser.IsGuest;
        // CanManage = «менеджер или админ» (уже есть в Program.cs).
        bool manage = Program.CurrentUser.CanManage;
        // Visible — «виден ли элемент на форме».
        btnAddToCart.Visible = auth;
        btnCart.Visible = auth;
        btnProfile.Visible = auth;
        btnLogout.Visible = auth;
        btnManagement.Visible = manage;
    }

    // Загрузка авторов в ComboBox
    private void LoadAuthors()
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            using var cmd = new SqlCommand(
                "SELECT AuthorID, AuthorName FROM Authors ORDER BY AuthorName", conn);
            // ExecuteReader — читаем строки по одной.
            using var reader = cmd.ExecuteReader();
            // _loading = true — «мы сейчас заполняем список», чтобы
            // SelectedIndexChanged не вызвал LoadBooks посреди заполнения.
            _loading = true;
            cmbAuthor.Items.Clear();
            // Первый пункт — «Все авторы» (означает «фильтр не выбран»).
            cmbAuthor.Items.Add("Все авторы");
            // reader.Read() — перейти к следующей строке.
            // Возвращает false, когда строки кончились.
            while (reader.Read())
            {
                // GetString(1) — вторая колонка (AuthorName), индексы с 0.
                cmbAuthor.Items.Add(reader.GetString(1));
            }
            cmbAuthor.SelectedIndex = 0;
            _loading = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки авторов: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Загрузка книг (с поиском, фильтром по автору и сортировкой) 
    private void LoadBooks()
    {
        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            // Строка поиска (Trim убирает пробелы по краям).
            string search = txtSearch.Text.Trim();
            // ID выбранного автора (0 = «Все авторы»).
            int authorId = GetSelectedAuthorId();
            // true — по возрастанию, false — по убыванию.
            bool priceAsc = cmbSort.SelectedIndex == 0;
            // Большой SQL-запрос:
            // - выбирает книги, издательство, год, цену, путь к обложке;
            // - авторы и жанры «склеиваются» через STRING_AGG в строку через запятую;
            // - WHERE фильтрует по поиску и автору;
            // - ORDER BY сортирует по цене (по возрастанию/убыванию) и названию.
            const string sql = @"
SELECT b.BookID, b.Title, p.PublisherName, b.PublicationYear, b.Price, b.CoverPath,
       ISNULL((SELECT STRING_AGG(a.AuthorName, ', ')
               FROM BookAuthors ba JOIN Authors a ON a.AuthorID = ba.AuthorID
               WHERE ba.BookID = b.BookID), N'') AS Authors,
       ISNULL((SELECT STRING_AGG(g.GenreName, ', ')
               FROM BookGenres bg JOIN Genres g ON g.GenreID = bg.GenreID
               WHERE bg.BookID = b.BookID), N'') AS Genres
FROM Books b
JOIN Publishers p ON p.PublisherID = b.PublisherID
WHERE (@search = N'' OR b.Title LIKE N'%' + @search + N'%'
       OR EXISTS (SELECT 1 FROM BookAuthors ba2
                  JOIN Authors a2 ON a2.AuthorID = ba2.AuthorID
                  WHERE ba2.BookID = b.BookID AND a2.AuthorName LIKE N'%' + @search + N'%'))
  AND (@authorId = 0 OR EXISTS (SELECT 1 FROM BookAuthors ba3
                                WHERE ba3.BookID = b.BookID AND ba3.AuthorID = @authorId))
ORDER BY
  CASE WHEN @priceAsc = 1 THEN b.Price END ASC,
  CASE WHEN @priceAsc = 0 THEN b.Price END DESC,
  b.Title ASC;";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@search", search);
            cmd.Parameters.AddWithValue("@authorId", authorId);
            // @priceAsc — 1 (по возрастанию) или 0 (по убыванию).
            cmd.Parameters.AddWithValue("@priceAsc", priceAsc ? 1 : 0);
            // DataTable — «таблица в памяти». SqlDataAdapter заполняет её результатом запроса.
            var table = new DataTable();
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(table); // выполняет запрос и кладёт строки в table
            }
            // Привязываем таблицу к DataGridView — строки появятся автоматически.
            gridBooks.DataSource = table;
            // Настраиваем колонки (если они есть).
            if (gridBooks.Columns.Count > 0)
            {
                gridBooks.Columns["BookID"]!.Visible = false;    // скрываем ID
                gridBooks.Columns["CoverPath"]!.Visible = false; // путь к обложке не показываем
                // HeaderText — заголовок колонки.
                gridBooks.Columns["Title"]!.HeaderText = "Название";
                gridBooks.Columns["PublisherName"]!.HeaderText = "Издательство";
                gridBooks.Columns["PublicationYear"]!.HeaderText = "Год";
                gridBooks.Columns["Price"]!.HeaderText = "Цена";
                gridBooks.Columns["Authors"]!.HeaderText = "Автор(ы)";
                gridBooks.Columns["Genres"]!.HeaderText = "Жанр(ы)";
            }
            UpdateCover(); // обновляем обложку под выбранную книгу
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки каталога: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Получить ID автора из ComboBox (0 = «Все авторы»)
    private int GetSelectedAuthorId()
    {
        // SelectedIndex — номер выбранного пункта (0 — «Все авторы»).
        int idx = cmbAuthor.SelectedIndex;
        // Если ничего не выбрано или выбран «Все авторы» — возвращаем 0.
        if (idx <= 0) return 0;

        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // OFFSET @skip ROWS FETCH NEXT 1 ROWS ONLY —
            // «пропустить @skip строк и взять 1» — так получаем N-го автора
            // (порядок тот же, что и при загрузке списка: ORDER BY AuthorName).
            using var cmd = new SqlCommand(
                "SELECT AuthorID FROM Authors ORDER BY AuthorName OFFSET @skip ROWS FETCH NEXT 1 ROWS ONLY",
                conn);
            // @skip = idx - 1 (если выбран первый автор после «Все авторы» — idx=1, skip=0).
            cmd.Parameters.AddWithValue("@skip", idx - 1);

            // ExecuteScalar — вернёт AuthorID или null.
            var res = cmd.ExecuteScalar();
            // null — не нашли, 0. Иначе — число (приводим к int).
            return res == null ? 0 : Convert.ToInt32(res);
        }
        catch
        {
            return 0; // при ошибке — «Все авторы»
        }
    }

    // ID книги из выбранной строки
    private int SelectedBookId()
    {
        // CurrentRow — выделенная строка; если её нет — null.
        if (gridBooks.CurrentRow == null) return 0;
        // Cells["BookID"] — значение в колонке BookID (она скрыта, но значение есть).
        var val = gridBooks.CurrentRow.Cells["BookID"].Value;
        // Если значение null или DBNull (пусто в БД) — 0.
        return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
    }

    // Обновить обложку под выбранную книгу 
    private void UpdateCover()
    {
        int bookId = SelectedBookId();
        if (bookId == 0)
        {
            // Нет выбранной книги — убираем картинку, показываем заглушку.
            picCover.Image = null;
            lblCoverPlaceholder.Visible = true;
            return;
        }

        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT CoverPath FROM Books WHERE BookID = @id", conn);
            cmd.Parameters.AddWithValue("@id", bookId);
            // as string — приводит результат к string (или null, если не строка).
            var path = cmd.ExecuteScalar() as string;
            // Если путь не пустой — пробуем загрузить картинку.
            if (!string.IsNullOrWhiteSpace(path))
            {
                // Path.IsPathRooted — «это абсолютный путь?» (например C:\...).
                // Если нет — считаем путь относительно папки, где лежит .exe.
                string full = Path.IsPathRooted(path)
                    ? path
                    : Path.Combine(AppContext.BaseDirectory, path);

                // File.Exists — «файл реально есть на диске?».
                if (File.Exists(full))
                {
                    // Освобождаем старую картинку (иначе будет утечка памяти).
                    picCover.Image?.Dispose();

                    // Открываем файл только на чтение.
                    using var fs = new FileStream(full, FileMode.Open, FileAccess.Read);

                    // Image.FromStream — читает картинку из потока.
                    picCover.Image = Image.FromStream(fs);

                    // Заглушку скрываем.
                    lblCoverPlaceholder.Visible = false;
                    return; // выходим — картинка показана
                }
            }

            // Если дошли сюда — картинки нет. Показываем заглушку.
            picCover.Image?.Dispose();
            picCover.Image = null;
            lblCoverPlaceholder.Visible = true;
        }
        catch
        {
            // При любой ошибке (битый файл, нет доступа и т.п.) — заглушка.
            picCover.Image = null;
            lblCoverPlaceholder.Visible = true;
        }
    }

    //Обработчики событий 

    private void btnSearch_Click(object? sender, EventArgs e)
    {
        // Просто перезагружаем книги с новым поиском.
        LoadBooks();
    }

    private void cmbAuthor_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Если это не программное заполнение списка — перезагружаем книги.
        if (!_loading) LoadBooks();
    }

    private void cmbSort_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // То же самое: если не загружаем — перезагружаем книги.
        if (!_loading) LoadBooks();
    }

    private void gridBooks_SelectionChanged(object? sender, EventArgs e)
    {
        // При смене выбранной строки — обновляем обложку.
        UpdateCover();
    }

    private void gridBooks_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        // e.RowIndex — номер строки, по которой кликнули.
        // -1 значит «клик по заголовку», тогда ничего не делаем.
        if (e.RowIndex >= 0) OpenDetails();
    }

    private void btnDetails_Click(object? sender, EventArgs e)
    {
        OpenDetails();
    }

    private void btnAddToCart_Click(object? sender, EventArgs e)
    {
        AddToCart();
    }

    private void btnCart_Click(object? sender, EventArgs e)
    {
        // Создаём форму корзины и открываем её модально.
        var cart = new CartForm();
        cart.ShowDialog();
    }

    private void btnProfile_Click(object? sender, EventArgs e)
    {
        // Создаём форму профиля и открываем модально.
        var profile = new ProfileForm();
        profile.ShowDialog();
    }

    private void btnManagement_Click(object? sender, EventArgs e)
    {
        // Проверка роли: только менеджер или админ.
        if (!Program.CurrentUser.CanManage)
        {
            MessageBox.Show("Доступ запрещён", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var mgmt = new ManagementForm();
        mgmt.ShowDialog();
        // После закрытия панели — перезагружаем книги (могли что-то поменять).
        LoadBooks();
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        Logout();
    }

    // Действия 

    // Открыть детали книги.
    private void OpenDetails()
    {
        int bookId = SelectedBookId();
        if (bookId == 0)
        {
            MessageBox.Show("Выберите книгу", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Передаём ID книги в конструктор BookDetailsForm.
        var details = new BookDetailsForm(bookId);
        details.ShowDialog();

        // После закрытия деталей — перезагружаем каталог
        // (вдруг книгу добавили в корзину — обложка/список могли измениться).
        LoadBooks();
    }

    // Добавление в корзину (по блок-схеме).
    private void AddToCart()
    {
        // 1. Гость не может добавлять в корзину.
        if (Program.CurrentUser.IsGuest)
        {
            MessageBox.Show("Добавление в корзину недоступно", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int bookId = SelectedBookId();
        if (bookId == 0)
        {
            MessageBox.Show("Выберите книгу", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var conn = Program.Db.GetConnection();
            conn.Open();

            // Получаем или создаём корзину пользователя.
            int cartId = GetOrCreateCart(conn);

            // Проверяем, нет ли книги уже в корзине.
            if (IsInCart(conn, cartId, bookId))
            {
                MessageBox.Show("Книга уже в корзине", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Проверяем, не куплена ли книга уже.
            if (IsAlreadyBought(conn, bookId))
            {
                MessageBox.Show("Эта книга уже куплена", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Добавляем строку в корзину.
            using (var insert = new SqlCommand(
                "INSERT INTO CartItems (CartID, BookID, AddedAt) VALUES (@cid, @bid, SYSDATETIME())",
                conn))
            {
                insert.Parameters.AddWithValue("@cid", cartId);
                insert.Parameters.AddWithValue("@bid", bookId);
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

    // Получить корзину пользователя или создать новую.
    private int GetOrCreateCart(SqlConnection conn)
    {
        // Ищем корзину текущего пользователя.
        using var getCart = new SqlCommand(
            "SELECT CartID FROM Carts WHERE UserID = @uid", conn);
        getCart.Parameters.AddWithValue("@uid", Program.CurrentUser.UserID);
        var res = getCart.ExecuteScalar();

        // Если нашли — возвращаем её ID (приводим к int).
        if (res != null) return Convert.ToInt32(res);

        // Если не нашли — создаём новую корзину.
        // SCOPE_IDENTITY() возвращает ID только что вставленной строки.
        using var createCart = new SqlCommand(
            "INSERT INTO Carts (UserID, CreatedAt) VALUES (@uid, SYSDATETIME()); SELECT SCOPE_IDENTITY();",
            conn);
        createCart.Parameters.AddWithValue("@uid", Program.CurrentUser.UserID);
        return Convert.ToInt32(createCart.ExecuteScalar());
    }

    // Книга уже в корзине?
    private bool IsInCart(SqlConnection conn, int cartId, int bookId)
    {
        using var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM CartItems WHERE CartID = @cid AND BookID = @bid", conn);
        cmd.Parameters.AddWithValue("@cid", cartId);
        cmd.Parameters.AddWithValue("@bid", bookId);

        // ExecuteScalar вернёт число (0 или >0). >0 — значит, есть.
        return (int)cmd.ExecuteScalar() > 0;
    }

    // Книга уже куплена (есть заказ со статусом «Оплачен» или «Доступ открыт»)?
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

        // COUNT(*) > 0 — значит, такая книга уже есть в оплаченном заказе.
        return (int)cmd.ExecuteScalar() > 0;
    }

    // Выход: очищаем пользователя, прячем каталог, открываем вход.
    private void Logout()
    {
        Program.CurrentUser.Clear(); // сбрасываем текущего пользователя
        Hide();                      // прячем каталог

        var login = new LoginForm();
        login.FormClosed += OnLoginClosed; // когда закроется вход — закроется и каталог
        login.Show();
    }

    private void OnLoginClosed(object? sender, FormClosedEventArgs e)
    {
        Close();
    }
}