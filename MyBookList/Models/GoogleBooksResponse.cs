namespace MyBookList.Models;

public class GoogleBooksResponse
{
    public List<Item>? Items { get; set; }
}

public class Item
{
    public VolumeInfo VolumeInfo { get; set; } = new();
}

public class VolumeInfo
{
    public string? Title { get; set; }
    public List<string>? Authors { get; set; }
    public string? Description { get; set; }
    public int PageCount { get; set; }
    public List<string>? Categories { get; set; }
    public ImageLinks? ImageLinks { get; set; }
}

public class ImageLinks
{
    public string? Thumbnail { get; set; }
}
