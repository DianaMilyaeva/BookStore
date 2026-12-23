using System.Windows.Forms;
namespace BookStore.Forms;

public partial class TextEditForm : Form
{
    public string Value { get; private set; } = "";

    // Конструктор без параметров — для дизайнера.
    public TextEditForm()
    {
        InitializeComponent();
        // Привязываем события к методам.
        btnSave.Click += btnSave_Click;
        btnCancel.Click += btnCancel_Click;

        // Enter = «Сохранить».
        AcceptButton = btnSave;
    }

    // Конструктор с параметрами — вызывается из AuthorsGenresPublishersForm.
    // : this() — «сначала вызови конструктор без параметров» (он сделает InitializeComponent).
    public TextEditForm(string caption, string initial) : this()
    {
        // Меняем заголовок на переданный («Автор», «Жанр», «Издательство»).
        lblTitle.Text = caption;
        // Ставим начальное значение (для будущего редактирования).
        txtValue.Text = initial;
    }

    // Кнопка Сохранить
    private void btnSave_Click(object? sender, EventArgs e)
    {
        string v = txtValue.Text.Trim();
        if (v.Length == 0)
        {
            MessageBox.Show("Введите значение", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        // Запоминаем значение в свойство.
        Value = v;
        // Сообщаем вызывающей форме, что всё ок.
        DialogResult = DialogResult.OK;
        Close();
    }

    // Кнопка Отмена
    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}