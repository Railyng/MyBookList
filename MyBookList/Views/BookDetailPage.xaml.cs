using MyBookList.ViewModels;

namespace MyBookList.Views;

public partial class BookDetailPage : ContentPage
{
    public BookDetailPage(BookDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
