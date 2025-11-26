using MyBookList.Models;
using SQLite;

namespace MyBookList.Services;

public class BookDatabase
{
    private readonly SQLiteAsyncConnection _db;

    public BookDatabase(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
        _db.CreateTableAsync<SavedBook>().Wait();
    }

    public Task<List<SavedBook>> GetBooksAsync() =>
        _db.Table<SavedBook>().ToListAsync();

    public Task<int> SaveBookAsync(SavedBook book) =>
        _db.InsertAsync(book);

    public Task<int> DeleteBookAsync(SavedBook book) =>
        _db.DeleteAsync(book);
}
