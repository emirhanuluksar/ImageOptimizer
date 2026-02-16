namespace ImageOptimizer.Models;

public record OptimizationOptions(
    string InputPath,
    string OutputPath,
    int Quality = 75,
    bool Simulate = false
);
