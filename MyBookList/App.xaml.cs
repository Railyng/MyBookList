namespace MyBookList;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Inicia con Shell
        MainPage = new AppShell();
    }
}
