namespace WebShop.Tests.Conventions;

/// <summary>Localiza los ficheros fuente del proyecto de tests a partir de la carpeta de salida.</summary>
internal static class RepositoryPaths
{
    public static DirectoryInfo ProjectDirectory { get; } = FindProjectDirectory();

    public static IEnumerable<FileInfo> SourceFiles(string pattern) =>
        ProjectDirectory.EnumerateFiles(pattern, SearchOption.AllDirectories)
            .Where(f => !IsUnder(f, "bin") && !IsUnder(f, "obj") && !IsUnder(f, "TestResults"))
            .Where(f => !f.Name.EndsWith(".feature.cs", StringComparison.Ordinal)); // generado por Reqnroll

    public static string Relative(FileInfo file) =>
        Path.GetRelativePath(ProjectDirectory.FullName, file.FullName).Replace('\\', '/');

    private static bool IsUnder(FileInfo file, string folder) =>
        Relative(file).StartsWith(folder + "/", StringComparison.Ordinal);

    private static DirectoryInfo FindProjectDirectory()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (dir.GetFiles("WebShop.Tests.csproj").Length > 0)
            {
                return dir;
            }
        }

        throw new DirectoryNotFoundException("No se encontró WebShop.Tests.csproj por encima de la carpeta de salida.");
    }
}
