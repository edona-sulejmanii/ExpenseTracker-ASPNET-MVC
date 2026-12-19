namespace ExpenseTrackerApp.Tests.Configuration;

public sealed class SecretSourceTests
{
    [Fact]
    public void RepositorySourceDoesNotContainInitialAdminPasswordValue()
    {
        var current = Directory.GetCurrentDirectory();
        var root = FindRepositoryRoot(current);

        var files = Directory.GetFiles(root, "*", SearchOption.AllDirectories)
            .Where(path =>
                !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}") &&
                !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") &&
                !path.Contains($"{Path.DirectorySeparatorChar}.git{Path.DirectorySeparatorChar}") &&
                (path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) ||
                 path.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ||
                 path.EndsWith(".md", StringComparison.OrdinalIgnoreCase) ||
                 path.EndsWith(".cshtml", StringComparison.OrdinalIgnoreCase)))
            .ToArray();

        foreach (var file in files)
        {
            var content = File.ReadAllText(file);
            Assert.DoesNotContain("InitialAdmin:Password\" = \"", content);
        }
    }

    private static string FindRepositoryRoot(string start)
    {
        var directory = new DirectoryInfo(start);
        while (directory is not null)
        {
            if (Directory.Exists(Path.Combine(directory.FullName, ".git")) ||
                File.Exists(Path.Combine(directory.FullName, "ExpenseTrackerApp.csproj")))
            {
                return directory.FullName;
            }
            directory = directory.Parent;
        }
        throw new DirectoryNotFoundException("Repository root not found.");
    }
}
