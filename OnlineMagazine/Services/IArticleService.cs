namespace OnlineMagazine.Services;

public interface IArticleService
{
    Task WriteNewArticleAsync(string articleName, string content);
    Task<List<string>> GetAllArticleNamesAsync();
    Task<string> GetArticleContentByNameAsync(string articleName);
    Task UpdateArticleAsync(string articleName, string newContent);
    Task DeleteArticleAsync(string articleName);
}
