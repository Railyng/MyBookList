using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MyBookList.Models;
using MyBookList.Services;
using MyBookList.Messages;

namespace MyBookList.ViewModels;

[QueryProperty(nameof(Book), "Book")]
public partial class BookDetailViewModel : ObservableObject
{
    private readonly BookDatabase _db;

    public BookDetailViewModel(BookDatabase db)
    {
        _db = db;
    }

    [ObservableProperty]
    Book book;

    [RelayCommand]
    private async Task SaveFavorite()
    {
        var saved = new SavedBook
        {
            Title = Book.Title,
            Authors = Book.Authors,
            Thumbnail = Book.Thumbnail,
            Description = Book.Description,
            Category = Book.Category,
            PageCount = Book.PageCount
        };

        await _db.SaveBookAsync(saved);

        WeakReferenceMessenger.Default.Send(new BookSavedMessage(saved));

        await Shell.Current.DisplayAlert("Favoritos", "Libro guardado", "OK");
    }
}

