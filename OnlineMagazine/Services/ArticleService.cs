
namespace OnlineMagazine.Services;

public class ArticleService : IArticleService
{
    private readonly string articleDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Articles");
    public string ArticleDirectory => articleDirectory;

    public async Task<string> GetArticleContentByNameAsync(string articleName)
    {
        var filePath = GetFilePath(articleName);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Article not found");
        }

        return await File.ReadAllTextAsync(filePath);
    }

    public async Task<List<string>> GetAllArticleNamesAsync()
    {
        EnsureDirectoryExists();

        var articles = Directory.GetFiles(articleDirectory, "*.txt")
            .Select(Path.GetFileNameWithoutExtension).ToList();

        return articles;
    }

    public async Task WriteNewArticleAsync(string articleName, string content)
    {
        EnsureDirectoryExists();
        var filePath = GetFilePath(articleName);

        if (File.Exists(filePath))
        {
            throw new IOException("Article already exists");
        }

        await File.WriteAllTextAsync(filePath, content);
    }

    public async Task UpdateArticleAsync(string articleName, string newContent)
    {
        var filePath = GetFilePath(articleName);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Article not found");
        }

        await File.WriteAllTextAsync(filePath, newContent);
    }

    public async Task DeleteArticleAsync(string articleName)
    {
        var filePath = GetFilePath(articleName);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Article not found");
        }

        File.Delete(filePath);
    }

    private string GetFilePath(string articleName) =>
        Path.Combine(articleDirectory, $"{articleName}.txt");


    private void EnsureDirectoryExists()
    {
        if (!Directory.Exists(articleDirectory))
        {
            Directory.CreateDirectory(articleDirectory);
        }
    }
}
