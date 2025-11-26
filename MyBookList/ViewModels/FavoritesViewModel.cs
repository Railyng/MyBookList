using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MyBookList.Messages;
using MyBookList.Models;
using MyBookList.Services;
using System.Collections.ObjectModel;

namespace MyBookList.ViewModels;

public partial class FavoritesViewModel : ObservableObject
{
    private readonly BookDatabase _db;

    [ObservableProperty]
    private ObservableCollection<SavedBook> savedBooks = new();

    public FavoritesViewModel(BookDatabase db)
    {
        _db = db;

        LoadBooks();

        // Escuchar cuando se guarda un libro
        WeakReferenceMessenger.Default.Register<BookSavedMessage>(this, (r, m) =>
        {
            SavedBooks.Add(m.Value);
        });

        // Escuchar cuando se elimina un libro
        WeakReferenceMessenger.Default.Register<BookDeletedMessage>(this, (r, m) =>
        {
            var item = SavedBooks.FirstOrDefault(b => b.Id == m.Value.Id);
            if (item != null)
                SavedBooks.Remove(item);
        });
    }

    public async void LoadBooks()
    {
        SavedBooks.Clear();
        var items = await _db.GetBooksAsync();

        foreach (var b in items)
            SavedBooks.Add(b);
    }

    [RelayCommand]
    private async Task RemoveBook(SavedBook book)
    {
        await _db.DeleteBookAsync(book);
        WeakReferenceMessenger.Default.Send(new BookDeletedMessage(book));
    }
}
