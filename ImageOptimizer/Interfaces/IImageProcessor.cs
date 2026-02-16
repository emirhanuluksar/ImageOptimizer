using ImageOptimizer.Models;

namespace ImageOptimizer.Interfaces;

public interface IImageProcessor
{
    Task<OptimizationResult> ProcessAsync(string inputPath, string outputBaseDir, OptimizationOptions options, CancellationToken cancellationToken = default);
}
