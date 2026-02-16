using ImageOptimizer.Models;
using Spectre.Console;

namespace ImageOptimizer.Interfaces;

public interface IConsoleService
{
    OptimizationOptions PromptForOptions(string[] args);
    bool Confirm(string message);
    Task RunProgressAsync(string title, Func<ProgressContext, Task> action);
    void DisplaySummary(IStatisticsService statistics, string outputDir);
    void LogError(string message);
    void LogInfo(string message);
}
