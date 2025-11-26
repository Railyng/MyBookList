using MyBookList.Views;
namespace MyBookList;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(BookDetailPage), typeof(BookDetailPage));
    }
}

