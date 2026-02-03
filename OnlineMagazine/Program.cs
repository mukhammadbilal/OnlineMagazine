using OnlineMagazine.Services;

IArticleService articleService = new ArticleService();

do
{
    ShowMenu();

    Console.Write("\nEnter your choice: ");

    if (int.TryParse(Console.ReadLine(), out int choice))
    {
        try
        {
            await HandleUserChoice(choice);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n[ERROR]: {ex.Message}");
        }
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a number");
    }
}
while (AskToContinue());

async Task HandleUserChoice(int choice)
{
    switch (choice)
    {
        case 1: await CreateProcess(); break;
        case 2: await ListProcess(); break;
        case 3: await ReadProcess(); break;
        case 4: await UpdateProcess(); break;
        case 5: await DeleteProcess(); break;
        default: Console.WriteLine("Invalid choice."); break;
    }
}

async Task CreateProcess()
{
    Console.Write("\nEnter article name: ");
    var name = Console.ReadLine();
    Console.Write("Enter article content: ");
    var content = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(content))
    {
        Console.WriteLine($"\nName and content are required.");
        return;
    }

    await articleService.WriteNewArticleAsync(name, content);
    Console.WriteLine("\nArticle saved successfully!");
}

async Task ListProcess()
{
    var articles = await articleService.GetAllArticleNamesAsync();

    if (articles.Count == 0)
    {
        Console.WriteLine("\nNo articles found.");
        return;
    }

    Console.WriteLine("\nArticles:");
    articles.ForEach(article => Console.WriteLine($"- {article}"));
}

async Task ReadProcess()
{
    Console.Write("Enter article name: ");
    var name = Console.ReadLine();

    var content = await articleService.GetArticleContentByNameAsync(name);
    Console.WriteLine($"\nContent: {content}");
}

async Task UpdateProcess()
{
    Console.Write("Enter article name: ");
    var name = Console.ReadLine();

    Console.Write("Enter new content: ");
    string newContent = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(newContent))
    {
        Console.WriteLine($"\nContent is required.");
        return;
    }

    await articleService.UpdateArticleAsync(name, newContent);
    Console.WriteLine("\nArticle content updated.");
}

async Task DeleteProcess()
{
    Console.Write("Enter article name to delete: ");
    var name = Console.ReadLine();

    await articleService.DeleteArticleAsync(name);
    Console.WriteLine("\nArticle deleted successfully.");
}

bool AskToContinue()
{
    while (true)
    {
        Console.Write("\nDo you want to continue? (y/n): ");
        var input = Console.ReadLine().Trim().ToLower();

        if (input.ToLower() == "y" || input.ToLower() == "yes")
        {
            return true;
        }
        if (input.ToLower() == "n" || input.ToLower() == "no")
        {
            return false;
        }

        Console.WriteLine("Please, enter 'yes/no' or 'y/n'");
    }
}

void ShowMenu()
{
    Console.Clear();
    Console.WriteLine("ONLINE MAGAZINE SYSTEM");
    Console.WriteLine("----------------------");
    Console.WriteLine("1. Write new article");
    Console.WriteLine("2. List all articles");
    Console.WriteLine("3. Read an article");
    Console.WriteLine("4. Update an article");
    Console.WriteLine("5. Delete an article");
}