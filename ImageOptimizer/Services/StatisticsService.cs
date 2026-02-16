using System.Collections.Concurrent;
using ImageOptimizer.Interfaces;
using ImageOptimizer.Models;

namespace ImageOptimizer.Services;

public class StatisticsService : IStatisticsService
{
    private int _processedCount;
    private int _successCount;
    private int _failureCount;
    private long _totalOriginalSize;
    private long _totalOptimizedSize;
    private readonly ConcurrentBag<string> _errors = new();
    private readonly ConcurrentBag<TimeSpan> _durations = new();

    public void RecordResult(OptimizationResult result)
    {
        Interlocked.Increment(ref _processedCount);
        if (result.Success)
        {
            Interlocked.Increment(ref _successCount);
            Interlocked.Add(ref _totalOriginalSize, result.OriginalSize);
            Interlocked.Add(ref _totalOptimizedSize, result.OptimizedSize);
        }
        else
        {
            Interlocked.Increment(ref _failureCount);
            if (!string.IsNullOrEmpty(result.ErrorMessage))
            {
                _errors.Add(result.ErrorMessage);
            }
        }
        _durations.Add(result.Duration);
    }

    public (int ProcessedCount, int SuccessCount, int FailureCount, long BytesSaved) GetCurrentMetrics()
    {
        long saved = Interlocked.Read(ref _totalOriginalSize) - Interlocked.Read(ref _totalOptimizedSize);
        return (_processedCount, _successCount, _failureCount, saved);
    }

    public string GetSummaryReport()
    {
        // Not used directly by ConsoleService for table, but could be useful for logging to file.
        // ConsoleService will use GetCurrentMetrics and internal state if needed.
        // For simplicity, we can let ConsoleService access properties via interface if we exposed them, 
        // but here we just return a formatted string.
        var saved = _totalOriginalSize - _totalOptimizedSize;
        return $"Processed: {_processedCount}, Success: {_successCount}, Failed: {_failureCount}, Saved: {SizeSuffix(saved)}";
    }

    // Helper for formatting bytes
    private static readonly string[] SizeSuffixes = { "bytes", "KB", "MB", "GB", "TB" };
    public static string SizeSuffix(long value, int decimalPlaces = 1)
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

    public double GetAverageDurationMs() 
    {
        if (_durations.IsEmpty) return 0;
        return _durations.Average(d => d.TotalMilliseconds);
    }
}
