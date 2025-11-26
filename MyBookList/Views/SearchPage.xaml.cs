using MyBookList.Models;

namespace MyBookList.Views;

public partial class SearchPage : ContentPage
{
    public SearchPage(ViewModels.SearchViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private async void OnBookSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Book book)
        {
            // ENVIAR PARAMETRO A SHELL
            var navParam = new Dictionary<string, object>
            {
                { "Book", book }
            };

            await Shell.Current.GoToAsync(nameof(BookDetailPage), navParam);
        }

        ((CollectionView)sender).SelectedItem = null;
    }
}
