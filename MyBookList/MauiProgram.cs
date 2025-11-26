using Microsoft.Extensions.Logging;
using MyBookList.Services;
using MyBookList.ViewModels;
using MyBookList.Views;

namespace MyBookList;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        // Database path
        string dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "books.db");

        builder.Services.AddSingleton(new BookDatabase(dbPath));

        // Services
        builder.Services.AddSingleton<BookApiService>();

        // ViewModels
        builder.Services.AddTransient<SearchViewModel>();
        builder.Services.AddTransient<FavoritesViewModel>();
        builder.Services.AddTransient<BookDetailViewModel>();

        // Views
        builder.Services.AddTransient<SearchPage>();
        builder.Services.AddTransient<FavoritesPage>();
        builder.Services.AddTransient<BookDetailPage>();
        


        return builder.Build();
    }
}
