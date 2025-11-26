using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MyBookList.Messages;
using MyBookList.Models;
using MyBookList.Services;
using System.Collections.ObjectModel;

namespace MyBookList.ViewModels;

public partial class SearchViewModel : ObservableObject
{
    private readonly BookApiService _api;
    private readonly BookDatabase _db;

    public SearchViewModel(BookApiService api, BookDatabase db)
    {
        _api = api;
        _db = db;
    }

    [ObservableProperty] string searchText;
    [ObservableProperty] bool isBusy;
    [ObservableProperty] ObservableCollection<Book> results = new();

    [RelayCommand]
    private async Task Search()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
            return;

        IsBusy = true;

        Results.Clear();
        var books = await _api.SearchBooksAsync(SearchText);

        foreach (var b in books)
            Results.Add(b);

        IsBusy = false;
    }

    // GUARDAR FAVORITO DESDE SEARCHPAGE
    [RelayCommand]
    private async Task SaveBook(Book book)
    {
        if (book == null) return;

        var saved = new SavedBook
        {
            Title = book.Title,
            Authors = book.Authors,
            Thumbnail = book.Thumbnail,
            Description = book.Description,
            Category = book.Category,
            PageCount = book.PageCount
        };

        await _db.SaveBookAsync(saved);

        WeakReferenceMessenger.Default.Send(new BookSavedMessage(saved));

        await Shell.Current.DisplayAlert("Favoritos", "Libro agregado a favoritos", "OK");
    }

}
