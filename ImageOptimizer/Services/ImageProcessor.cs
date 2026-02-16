using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;
using System.Diagnostics;
using ImageOptimizer.Interfaces;
using ImageOptimizer.Models;
using ImageOptimizer.Constants;

namespace ImageOptimizer.Services;

/// <summary>
/// Handles core image processing tasks including loading, resizing, and compression.
/// </summary>
public class ImageProcessor : IImageProcessor
{
    /// <summary>
    /// Processes a single image file asynchronously.
    /// Resizes if larger than MaxWidth and compresses based on file extension.
    /// </summary>
    /// <param name="inputPath">Full path to the source image.</param>
    /// <param name="outputBaseDir">Root directory for output.</param>
    /// <param name="options">Optimization settings (Quality, Simulate, etc).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result object containing metrics and success status.</returns>
    public async Task<OptimizationResult> ProcessAsync(string inputPath, string outputBaseDir, OptimizationOptions options, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        long originalSize = new FileInfo(inputPath).Length;
        string relativePath = Path.GetRelativePath(options.InputPath, inputPath);
        string outputPath = Path.Combine(outputBaseDir, relativePath);

        try
        {
            using var image = await Image.LoadAsync(inputPath, cancellationToken);
            
            // Resize logic: Only resize if larger than MaxWidth
            if (image.Width > AppConstants.Defaults.MaxImageWidth)
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(AppConstants.Defaults.MaxImageWidth, 0), // 0 maintains aspect ratio
                    Mode = ResizeMode.Max
                }));
            }

            // Determine encoder based on extension
            var ext = Path.GetExtension(inputPath).ToLowerInvariant();
            var encoder = GetEncoder(ext, options.Quality);

            long optimizedSize = 0;

            if (options.Simulate)
            {
                // Process in memory to get accurate size estimate without writing to disk
                using var ms = new MemoryStream();
                await image.SaveAsync(ms, encoder, cancellationToken);
                optimizedSize = ms.Length;
            }
            else
            {
                // Ensure directory exists
                string? dir = Path.GetDirectoryName(outputPath);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                using var fs = new FileStream(outputPath, FileMode.Create);
                await image.SaveAsync(fs, encoder, cancellationToken);
                optimizedSize = fs.Length;
            }

            stopwatch.Stop();
            return new OptimizationResult(
                inputPath,
                relativePath,
                originalSize,
                optimizedSize,
                stopwatch.Elapsed,
                true
            );
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            return new OptimizationResult(
                inputPath,
                relativePath,
                originalSize,
                0,
                stopwatch.Elapsed,
                false,
                ex.Message
            );
        }
    }

    /// <summary>
    /// Selects the appropriate ImageSharp encoder based on file extension.
    /// Clamps quality between 1 and 100.
    /// </summary>
    private SixLabors.ImageSharp.Formats.IImageEncoder GetEncoder(string extension, int quality)
    {
        quality = Math.Clamp(quality, AppConstants.Defaults.MinQuality, AppConstants.Defaults.MaxQuality);

        return extension switch
        {
            var e when e == AppConstants.FileExtensions.Jpg || e == AppConstants.FileExtensions.Jpeg 
                => new JpegEncoder { Quality = quality },
            
            AppConstants.FileExtensions.Png 
                => new PngEncoder { CompressionLevel = PngCompressionLevel.BestCompression },
            
            AppConstants.FileExtensions.Webp 
                => new WebpEncoder { Quality = quality },
            
            _ => throw new NotSupportedException($"Format {extension} not supported")
        };
    }
}
