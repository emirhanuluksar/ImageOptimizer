# ImageOptimizer 🚀

![License](https://img.shields.io/badge/license-MIT-blue.svg)
![Platform](https://img.shields.io/badge/platform-macOS%20|%20Linux%20|%20Windows-lightgrey.svg)
![.NET](https://img.shields.io/badge/.NET-9.0-purple.svg)

**ImageOptimizer** is a high-performance, cross-platform console application designed for bulk image compression and resizing. Built with **.NET 9** and **C# 13**, it leverages modern concurrency features to maximize throughput on multi-core processors (optimized for Apple Silicon M-series and high-end x64 CPUs).

This tool is engineered following **Clean Architecture** and **SOLID principles**, ensuring maintainability, testability, and scalability. It provides a professional CLI experience with real-time progress tracking and detailed statistics.

---

## ✨ Key Features

- **🚀 High-Performance Concurrency**: Utilizes `Parallel.ForEachAsync` to process images in parallel, saturating available CPU cores for maximum speed.
- **🖼️ Intelligent Compression**: Powered by `SixLabors.ImageSharp` for best-in-class lossy compression (JPG, PNG, WebP) and resizing.
- **✨ Modern CLI UX**: Interactive terminal interface with progress bars, spinners, and colored logs using `Spectre.Console`.
- **🛡️ Robust Error Handling**: Gracefully handles corrupted files without crashing the entire batch process.
- **📂 Smart Automation**: Automatically creates input/output directories and generates sample test data if needed.
- **📊 Detailed Reporting**: Provides a comprehensive summary of processed files, bytes saved, and execution time.

## 🛠️ Technology Stack

- **Framework**: .NET 9 (Latest Long Term Support)
- **Language**: C# 13
- **Image Processing**: [SixLabors.ImageSharp](https://github.com/SixLabors/ImageSharp)
- **UI/CLI**: [Spectre.Console](https://spectreconsole.net/)
- **DI Container**: Microsoft.Extensions.DependencyInjection

## 🏗️ Architecture

The solution follows a strictly coupled-loosely cohesive **Clean Architecture** approach:

```
ImageOptimizer/
├── Interfaces/        # Abstractions (IImageProcessor, IFileService, etc.)
├── Models/            # POCOs and DTOs (OptimizationResult, Options)
├── Services/          # Concrete implementations of business logic
│   ├── ImageProcessor.cs      # Core compression logic
│   ├── FileDiscoveryService.cs # Recursive file scanning
│   ├── StatisticsService.cs    # Thread-safe metrics collection
│   └── ConsoleService.cs       # UI interaction layer
├── ImageOptimizerApp.cs # Application Orchestrator
└── Program.cs          # Entry point & Dependency Injection setup
```

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed on your machine.

### Installation

Clone the repository and navigate to the project directory:

```bash
git clone https://github.com/emirhanuluksar/image-optimizer.git
cd image-optimizer/ImageOptimizer
```

### Usage

You can run the application in **Interactive Mode** or via **Command Line Arguments**.

#### 1. Interactive Mode (Recommended)

Simply run the app, and it will guide you through the configuration:

```bash
dotnet run
```

#### 2. CLI Arguments Mode

For automation or scripts, pass arguments directly:

```bash
# Syntax: dotnet run -- [InputPath] [OutputPath] [Quality] [Simulate]
dotnet run -- "./Input" "./Output" 75 false
```

#### 3. High-Performance Release Build

For maximum speed, especially on large datasets, run in Release mode:

```bash
dotnet run -c Release
```

## ⚙️ Configuration Options

| Option | Description | Default |
|Params|---|---|
| **Input Path** | Directory containing images to process (recursive). | Prompt |
| **Output Path** | Directory where optimized images will be saved. | Prompt |
| **Quality** | Compression quality level (1-100). | 75 |
| **Simulate** | Dry-run mode. Calculates savings without writing files. | `false` |

## 📊 Performance

_Benchmark on Apple M2 Pro (10-core)_

- **Input**: 100 High-Res Photos (Total: 500MB)
- **Processing Time**: ~3.2 seconds
- **Size Reduction**: ~70% (av. file size 1.5MB)

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the project.
2. Create feature branch (`git checkout -b feature/AmazingFeature`).
3. Commit changes (`git commit -m 'Add AmazingFeature'`).
4. Push to branch (`git push origin feature/AmazingFeature`).
5. Open a Pull Request.

## 📄 License

Distributed under the MIT License. See `LICENSE` for more information.
