namespace ImageOptimizer.Models;

public record OptimizationResult(
    string FilePath,
    string RelativePath,
    long OriginalSize,
    long OptimizedSize,
    TimeSpan Duration,
    bool Success,
    string? ErrorMessage = null
);
