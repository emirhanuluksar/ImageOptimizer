using System.Diagnostics;
using ImageOptimizer.Interfaces;
using ImageOptimizer.Models;
using ImageOptimizer.Constants;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;

namespace ImageOptimizer;

/// <summary>
/// Orchestrates the application workflow: 
/// Configuration -> Discovery -> Processing -> Reporting.
/// </summary>
public class ImageOptimizerApp
{
    private readonly IFileDiscoveryService _fileDiscoveryService;
    private readonly IImageProcessor _imageProcessor;
    private readonly IStatisticsService _statisticsService;
    private readonly IConsoleService _consoleService;

    public ImageOptimizerApp(
        IFileDiscoveryService fileDiscoveryService,
        IImageProcessor imageProcessor,
        IStatisticsService statisticsService,
        IConsoleService consoleService)
    {
        _fileDiscoveryService = fileDiscoveryService;
        _imageProcessor = imageProcessor;
        _statisticsService = statisticsService;
        _consoleService = consoleService;
    }

    /// <summary>
    /// Executes the main optimization pipeline.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    public async Task RunAsync(string[] args)
    {
        // 1. Configuration
        var options = _consoleService.PromptForOptions(args);
        
        // Resolve absolute paths to avoid ambiguity
        options = options with {
            InputPath = Path.GetFullPath(options.InputPath),
            OutputPath = Path.GetFullPath(options.OutputPath)
        };

        LogConfiguration(options);

        // 2. Environment Setup (Input/Output Directories)
        bool inputCreated = EnsureDirectoriesExist(options);

        // 3. Sample Data Generation (if needed)
        bool readyToProcess = await HandleSampleDataGeneration(options, inputCreated);
        if (!readyToProcess) return;

        // 4. File Discovery
        var files = await DiscoverFilesAsync(options.InputPath);
        
        // Re-check for empty folder after potential sample generation
        if (files.Count == 0)
        {
             // Input was empty. Offer to create samples.
             if (_consoleService.Confirm(AppConstants.Messages.ConfirmNoImagesFound))
            {
                await CreateSampleImages(options.InputPath);
                _consoleService.LogInfo(string.Format(AppConstants.Messages.SamplesCreated, AppConstants.Defaults.SampleImageCount, options.InputPath));
                
                // Re-scan
                files = await DiscoverFilesAsync(options.InputPath);
            }
            else
            {
                _consoleService.LogInfo(AppConstants.Messages.AddImagesInstruction);
                return;
            }
        }

        if (files.Count == 0)
        {
            _consoleService.LogInfo(AppConstants.Messages.StillNoImagesFound);
            return;
        }

        _consoleService.LogInfo(string.Format(AppConstants.Messages.FoundImages, files.Count));

        // 5. Concurrent Processing
        await ProcessImagesAsync(files, options);

        // 6. Reporting
        _consoleService.DisplaySummary(_statisticsService, options.OutputPath);
    }
    
    private void LogConfiguration(OptimizationOptions options)
    {
        _consoleService.LogInfo(AppConstants.Logs.ConfigHeader);
        _consoleService.LogInfo(string.Format(AppConstants.Logs.ConfigInput, options.InputPath));
        _consoleService.LogInfo(string.Format(AppConstants.Logs.ConfigOutput, options.OutputPath));
        _consoleService.LogInfo(string.Format(AppConstants.Logs.ConfigQuality, options.Quality));
        _consoleService.LogInfo(string.Format(AppConstants.Logs.ConfigMode, 
            options.Simulate ? AppConstants.Logs.ModeSimulation : AppConstants.Logs.ModeActive));
        
        if (options.Simulate)
        {
            _consoleService.LogInfo(AppConstants.Messages.SimulationModeWarning);
        }
    }

    private bool EnsureDirectoriesExist(OptimizationOptions options)
    {
        bool inputCreated = false;
        if (!Directory.Exists(options.InputPath))
        {
            try
            {
                Directory.CreateDirectory(options.InputPath);
                _consoleService.LogInfo(string.Format(AppConstants.Messages.InputDirCreated, options.InputPath));
                inputCreated = true;
            }
            catch (Exception ex)
            {
                 _consoleService.LogError(string.Format(AppConstants.Messages.ErrorCreatingInput, ex.Message));
                 // Treating as fatal if we can't create input dir
                 throw; 
            }
        }

        if (!Directory.Exists(options.OutputPath))
        {
             Directory.CreateDirectory(options.OutputPath);
             _consoleService.LogInfo(string.Format(AppConstants.Messages.OutputDirCreated, options.OutputPath));
        }
        return inputCreated;
    }

    private async Task<bool> HandleSampleDataGeneration(OptimizationOptions options, bool inputCreated)
    {
        if (inputCreated)
        {
            if (_consoleService.Confirm(AppConstants.Messages.ConfirmInputEmpty))
            {
                await CreateSampleImages(options.InputPath);
                _consoleService.LogInfo(string.Format(AppConstants.Messages.SamplesCreated, AppConstants.Defaults.SampleImageCount, options.InputPath));
            }
            else
            {
                _consoleService.LogInfo(AppConstants.Messages.AddImagesInstruction);
                return false;
            }
        }
        return true;
    }

    private async Task<List<string>> DiscoverFilesAsync(string path)
    {
        List<string> files = new();
        await _consoleService.RunProgressAsync(AppConstants.Messages.Scanning, async ctx =>
        {
            var discoveryTask = ctx.AddTask("Scanning...", new ProgressTaskSettings { MaxValue = 1 });
            discoveryTask.IsIndeterminate = true;
            discoveryTask.StartTask();

            // Force evaluation to list to get count
            files = _fileDiscoveryService.FindImages(path).ToList();
            
            discoveryTask.Value = 1;
            discoveryTask.StopTask();
            await Task.CompletedTask;
        });
        return files;
    }

    private async Task ProcessImagesAsync(List<string> files, OptimizationOptions options)
    {
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = Environment.ProcessorCount
        };

        await _consoleService.RunProgressAsync(AppConstants.Messages.Optimizing, async ctx =>
        {
            var processTask = ctx.AddTask($"Processing {files.Count} files", new ProgressTaskSettings 
            { 
                MaxValue = files.Count,
                AutoStart = true
            });

            await Parallel.ForEachAsync(files, parallelOptions, async (file, token) =>
            {
                var result = await _imageProcessor.ProcessAsync(file, options.OutputPath, options, token);
                _statisticsService.RecordResult(result);
                processTask.Increment(1);
            });
        });
    }

    private async Task CreateSampleImages(string path)
    {
        for (int i = 1; i <= AppConstants.Defaults.SampleImageCount; i++)
        {
            int width = 800 + (i * 100);
            int height = 600 + (i * 100);
            using var image = new Image<Rgba32>(width, height);
            
            // Generate a distinct color for each sample
            var color = SixLabors.ImageSharp.Color.FromRgba((byte)(i * 50), 100, (byte)(200 - i * 40), 255);
            image.Mutate(x => x.BackgroundColor(color));

            string fileName = Path.Combine(path, $"{AppConstants.Defaults.SampleFileNamePrefix}{i}{AppConstants.FileExtensions.Png}");
            await image.SaveAsPngAsync(fileName);
        }
    }
}
