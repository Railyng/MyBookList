using MyBookList.Models;
using System.Net.Http.Json;

namespace MyBookList.Services;

public class BookApiService
{
    private readonly HttpClient _httpClient = new();

    public async Task<List<Book>> SearchBooksAsync(string query)
    {
        string url = $"https://www.googleapis.com/books/v1/volumes?q={query}";
        var response = await _httpClient.GetFromJsonAsync<GoogleBooksResponse>(url);

        if (response?.Items == null)
            return new List<Book>();

        return response.Items.Select(item => new Book
        {
            Title = item.VolumeInfo.Title,
            Authors = item.VolumeInfo.Authors != null
                      ? string.Join(", ", item.VolumeInfo.Authors)
                      : "Desconocido",
            Thumbnail = item.VolumeInfo.ImageLinks?.Thumbnail,
            Description = item.VolumeInfo.Description,
            PageCount = item.VolumeInfo.PageCount,
            Category = item.VolumeInfo.Categories != null
                      ? item.VolumeInfo.Categories.First()
                      : "General"
        }).ToList();
    }
}
