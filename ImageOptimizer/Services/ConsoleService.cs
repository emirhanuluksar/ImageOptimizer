using ImageOptimizer.Constants;
using ImageOptimizer.Interfaces;
using ImageOptimizer.Models;
using Spectre.Console;

namespace ImageOptimizer.Services;

/// <summary>
/// Provides user interaction services via the console.
/// Wraps Spectre.Console for consistent UI/UX.
/// </summary>
public class ConsoleService : IConsoleService
{
    private const string DefaultPromptInput = AppConstants.Messages.PromptInputDirectory;
    private const string DefaultPromptOutput = AppConstants.Messages.PromptOutputDirectory;

    /// <summary>
    /// Prompts the user for execution options or parses them from CLI arguments.
    /// </summary>
    public OptimizationOptions PromptForOptions(string[] args)
    {
        // Simple argument parsing logic combined with interactive fallback
        // Priority: Args > Prompt

        string inputPath = args.Length > 0 ? args[0] : AnsiConsole.Ask<string>(AppConstants.Messages.PromptInputDirectory);
        string outputPath = args.Length > 1 ? args[1] : AnsiConsole.Ask<string>(AppConstants.Messages.PromptOutputDirectory);
        int quality = args.Length > 2 && int.TryParse(args[2], out var q) 
            ? q 
            : AnsiConsole.Ask<int>(AppConstants.Messages.PromptQuality, AppConstants.Defaults.DefaultQuality);
        
        bool simulate = args.Length > 3 && bool.TryParse(args[3], out var s) 
            ? s 
            : AnsiConsole.Confirm(AppConstants.Messages.PromptSimulate, false);

        return new OptimizationOptions(inputPath, outputPath, quality, simulate);
    }

    /// <summary>
    /// Displays a confirmation prompt to the user.
    /// </summary>
    public bool Confirm(string message)
    {
        return AnsiConsole.Confirm(message);
    }

    /// <summary>
    /// Runs a long-running task with a visual progress indicator.
    /// </summary>
    public async Task RunProgressAsync(string title, Func<ProgressContext, Task> action)
    {
        await AnsiConsole.Progress()
            .AutoRefresh(true)
            .AutoClear(false)
            .HideCompleted(false)
            .Columns(new ProgressColumn[] 
            {
                new TaskDescriptionColumn(),    // Task description
                new ProgressBarColumn(),        // Progress bar
                new PercentageColumn(),         // Percentage
                new RemainingTimeColumn(),      // Remaining time
                new SpinnerColumn(),            // Spinner
            })
            .StartAsync(async ctx =>
            {
                await action(ctx);
            });
    }

    /// <summary>
    /// Outputs a summary report of the optimization statistics.
    /// </summary>
    public void DisplaySummary(IStatisticsService statistics, string outputDir)
    {
        var metrics = statistics.GetCurrentMetrics();
        
        var table = new Table();
        table.Title(AppConstants.Messages.ReportTitle);
        table.AddColumn("Metric");
        table.AddColumn("Value");

        table.AddRow(AppConstants.Messages.ReportProcessed, metrics.ProcessedCount.ToString());
        table.AddRow(AppConstants.Messages.ReportSuccess, metrics.SuccessCount.ToString());
        table.AddRow(AppConstants.Messages.ReportFailed, metrics.FailureCount.ToString());
        table.AddRow(AppConstants.Messages.ReportSaved, SizeSuffix(metrics.BytesSaved));
        table.AddRow(AppConstants.Messages.ReportOutput, outputDir);

        AnsiConsole.Write(table);
    }

    public void LogError(string message)
    {
        AnsiConsole.MarkupLine($"{AppConstants.Logs.ErrorPrefix}{message}");
    }

    public void LogInfo(string message)
    {
        // Simple formatting to support markup if passed, otherwise plain text logging could be safer 
        // but Spectre supports markup directly.
        AnsiConsole.MarkupLine($"{AppConstants.Logs.InfoPrefix}{message}");
    }

    private static readonly string[] SizeSuffixes = { "bytes", "KB", "MB", "GB", "TB" };
    
    private static string SizeSuffix(long value, int decimalPlaces = 1)
    {
        if (value < 0) { return "-" + SizeSuffix(-value, decimalPlaces); } 
        if (value == 0) { return "0.0 bytes"; }

        int mag = (int)Math.Log(value, 1024);
        decimal adjustedSize = (decimal)value / (1L << (mag * 10));

        if (Math.Round(adjustedSize, decimalPlaces) >= 1000)
        {
            mag += 1;
            adjustedSize /= 1024;
        }

        return string.Format("{0:n" + decimalPlaces + "} {1}", adjustedSize, SizeSuffixes[mag]);
    }
}
