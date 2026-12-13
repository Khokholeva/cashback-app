using Microsoft.Data.Sqlite; // или SQLite;

public class DatabaseInitializer
{
    private const string DbFileName = "main.db";

    // Путь к рабочей копии базы данных
    public static readonly string DatabasePath;


    static DatabaseInitializer()
    {
#if ANDROID
        var context = Android.App.Application.Context;
        var externalDir = context.GetExternalFilesDir(null)?.AbsolutePath;
        DatabasePath = Path.Combine(externalDir ?? FileSystem.AppDataDirectory, DbFileName);
#endif
    }

    public static async Task InitializeAsync()
    {

        // Проверяем, существует ли уже рабочая копия
        if (File.Exists(DatabasePath))
            return;

        // Копируем из ресурсов приложения
        using var stream = await FileSystem.OpenAppPackageFileAsync(DbFileName);
        using var destStream = File.Create(DatabasePath);
        await stream.CopyToAsync(destStream);
    }
}