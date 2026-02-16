using ImageOptimizer.Interfaces;
using ImageOptimizer.Constants;

namespace ImageOptimizer.Services;

/// <summary>
/// Provides high-performance file discovery services.
/// </summary>
public class FileDiscoveryService : IFileDiscoveryService
{
    private readonly string[] _validExtensions = { 
        AppConstants.FileExtensions.Jpg, 
        AppConstants.FileExtensions.Jpeg, 
        AppConstants.FileExtensions.Png, 
        AppConstants.FileExtensions.Webp 
    };

    /// <summary>
    /// Recursively scans a directory for image files with supported extensions.
    /// Utilizes deferred execution (IEnumerable) to minimize memory footprint.
    /// </summary>
    /// <param name="directoryPath">The root directory path to scan.</param>
    /// <returns>An enumerable collection of full file paths.</returns>
    /// <exception cref="DirectoryNotFoundException">Thrown if the directory does not exist.</exception>
    public IEnumerable<string> FindImages(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            throw new DirectoryNotFoundException($"Directory not found: {directoryPath}");
        }

        var options = new EnumerationOptions
        {
            IgnoreInaccessible = true,
            RecurseSubdirectories = true,
            MatchCasing = MatchCasing.CaseInsensitive
        };

        // Enumerate all files and filter by extension
        // Using lazy evaluation for memory efficiency over Directory.GetFiles()
        return Directory.EnumerateFiles(directoryPath, "*.*", options)
            .Where(file => _validExtensions.Contains(Path.GetExtension(file).ToLowerInvariant()));
    }
}
