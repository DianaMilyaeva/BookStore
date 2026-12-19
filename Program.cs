using BookStore.Database;
using BookStore.Forms;

namespace BookStore;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        DatabaseTest test = new DatabaseTest();
        test.TestConnection();

        Application.Run(new LoginForm());
    }
}
