using ImageOptimizer;
using ImageOptimizer.Interfaces;
using ImageOptimizer.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

// Register Services
builder.Services.AddTransient<IFileDiscoveryService, FileDiscoveryService>();
builder.Services.AddTransient<IImageProcessor, ImageProcessor>();
builder.Services.AddSingleton<IStatisticsService, StatisticsService>(); // Singleton to maintain state across calls if needed, though App is transient. safer as singleton.
builder.Services.AddSingleton<IConsoleService, ConsoleService>();
builder.Services.AddTransient<ImageOptimizerApp>();

using IHost host = builder.Build();

try
{
    var app = host.Services.GetRequiredService<ImageOptimizerApp>();
    await app.RunAsync(args);
}
catch (Exception ex)
{
    // Fallback error logging
    Console.Error.WriteLine($"Critical Error: {ex.Message}");
    Console.Error.WriteLine(ex.StackTrace);
    Environment.Exit(1);
}
