namespace ImageOptimizer.Constants;

/// <summary>
/// Provides application-wide constants to avoid magic values and strings.
/// </summary>
public static class AppConstants
{
    public static class Defaults
    {
        public const int DefaultQuality = 75;
        public const int MinQuality = 1;
        public const int MaxQuality = 100;
        public const int MaxImageWidth = 1920; 
        public const int SampleImageCount = 3;
        public const string SampleFileNamePrefix = "sample_";
    }

    public static class FileExtensions
    {
        public const string Jpg = ".jpg";
        public const string Jpeg = ".jpeg";
        public const string Png = ".png";
        public const string Webp = ".webp";
        public static readonly string[] SupportedExtensions = { Jpg, Jpeg, Png, Webp };
    }

    public static class Messages
    {
        // Prompts
        public const string PromptInputDirectory = "Enter [green]Input Directory[/]:";
        public const string PromptOutputDirectory = "Enter [green]Output Directory[/]:";
        public const string PromptQuality = "Enter [green]Quality (1-100)[/]:";
        public const string PromptSimulate = "Simulate (Dry Run)?";
        public const string ConfirmCreateSamples = "Input folder is empty. Create sample images for testing?";
        public const string ConfirmInputEmpty = "Input folder is new and empty. Create sample images for testing?";
        public const string ConfirmNoImagesFound = "No images found in Input folder. Create sample images for testing?";

        // Info Logs
        public const string Welcome = "Welcome to ImageOptimizer";
        public const string Scanning = "Scanning for images...";
        public const string Optimizing = "Optimizing...";
        public const string FoundImages = "Found {0} images. Starting optimization...";
        public const string NoImagesFound = "No images found to process.";
        public const string StillNoImagesFound = "Still no images found. Exiting...";
        public const string InputDirCreated = "Created input directory: [green]{0}[/]";
        public const string OutputDirCreated = "Created output directory: [green]{0}[/]";
        public const string SamplesCreated = "Created {0} sample images in {1}";
        public const string AddImagesInstruction = "Please add images to input folder and run again.";
        public const string SimulationModeWarning = "! NOTE: functionality is in SIMULATION mode. No files will be saved.";
        public const string ErrorCreatingInput = "Failed to create input directory: {0}";
        
        // Report
        public const string ReportTitle = "Optimization Summary";
        public const string ReportProcessed = "Total Processed";
        public const string ReportSuccess = "[green]Success[/]";
        public const string ReportFailed = "[red]Failed[/]";
        public const string ReportSaved = "Bytes Saved";
        public const string ReportOutput = "Output Directory";
    }

    public static class Logs
    {
        public const string ErrorPrefix = "[red]Error:[/] ";
        public const string InfoPrefix = "[blue]Info:[/] ";
        public const string ConfigHeader = "[bold]Configuration:[/]";
        public const string ConfigInput = "Input:  {0}";
        public const string ConfigOutput = "Output: {0}";
        public const string ConfigQuality = "Quality: {0}";
        public const string ConfigMode = "Mode:    {0}";
        public const string ModeSimulation = "[yellow]SIMULATION (Dry Run)[/]";
        public const string ModeActive = "[green]ACTIVE (Writing to disk)[/]";
    }
}
