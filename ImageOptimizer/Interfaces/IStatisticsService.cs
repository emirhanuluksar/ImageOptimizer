using ImageOptimizer.Models;

namespace ImageOptimizer.Interfaces;

public interface IStatisticsService
{
    void RecordResult(OptimizationResult result);
    string GetSummaryReport();
    (int ProcessedCount, int SuccessCount, int FailureCount, long BytesSaved) GetCurrentMetrics();
}
