using SQLite;

namespace MyBookList.Models;

public class SavedBook
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Title { get; set; } = "";
    public string Authors { get; set; } = "";
    public string Thumbnail { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public int PageCount { get; set; }
}
