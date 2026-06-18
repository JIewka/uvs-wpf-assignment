using System.IO;

namespace UVS_WPF_Assignment.Infrastructure;

public static class PathResolver
{
    public static string GetSolutionRoot()
    {
        var currentDirectory = new DirectoryInfo(AppContext.BaseDirectory);

        while (currentDirectory is not null)
        {
            if (currentDirectory.EnumerateFiles("*.sln").Any())
            {
                return currentDirectory.FullName;
            }

            currentDirectory = currentDirectory.Parent;
        }

        return Directory.GetCurrentDirectory();
    }
}
