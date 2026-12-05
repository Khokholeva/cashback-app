using Microsoft.Data.Sqlite; // или SQLite;

public class DatabaseInitializer
{
    private const string DbFileName = "preloaded.db";

    // Путь к рабочей копии базы данных
    public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, DbFileName);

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