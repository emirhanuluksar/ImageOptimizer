
namespace ImageOptimizer.Interfaces;

public interface IFileDiscoveryService
{
    IEnumerable<string> FindImages(string directoryPath);
}
