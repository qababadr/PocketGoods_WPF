using System.IO;
using System.Reflection;

namespace Core.Util.Miscellaneous;

public static class PathHelper
{
    public static string? GetAssemblyPath<T>()
    {
        Assembly assembly = typeof(T).Assembly;

        string assemblyLocation = assembly.Location;

        if (string.IsNullOrEmpty(assemblyLocation))
        {
            assemblyLocation = new Uri(assembly.Location)
                .LocalPath;
        }

        return Path.GetDirectoryName(assemblyLocation);
    }

    public static string CacheFolder =>
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData
            ),
            Constant.APP_NAME
        );

    public static void EnsureAppFolder(string folderPath)
    {
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
    }
}
