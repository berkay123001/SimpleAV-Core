# 🛡️ Antivirus Proof of Concept (Educational)

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Linux%20%7C%20Windows%20%7C%20macOS-lightgrey)](https://dotnet.microsoft.com/)

> ⚠️ **EDUCATIONAL PURPOSE ONLY** - This is a simplified antivirus proof of concept for learning cybersecurity concepts. NOT intended for production use!

## 📖 Overview

A lightweight, educational antivirus application built with .NET 8 and Avalonia UI. Demonstrates fundamental malware detection techniques including:

- **Signature-based detection** - Pattern matching for known threats
- **Hash-based detection** - SHA256 file fingerprinting
- **Smart file filtering** - Extension and size-based optimization
- **Directory whitelisting** - Skip trusted folders

## 🎯 Features

### Core Engine (`AntivirusPoC.Core`)
- ✅ Signature database with EICAR test file
- ✅ SHA256 hash matching
- ✅ Configurable file extension filtering
- ✅ Directory whitelist system
- ✅ Async scanning with progress reporting
- ✅ File size validation (1 byte - 50 MB)

### Desktop UI (`AntivirusPoC.UI`)
- ✅ Modern Avalonia cross-platform interface
- ✅ Real-time scan progress
- ✅ File and folder scanning
- ✅ Threat detection visualization
- ✅ Scan history with detailed results

### Testing (`AntivirusPoC.Tests`)
- ✅ xUnit test suite
- ✅ Mock malware detection tests
- ✅ Clean file validation

## 🚀 Quick Start

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Linux, macOS, or Windows

### Installation

```bash
# Clone repository
git clone https://github.com/YOUR_USERNAME/antivirus-poc.git
cd antivirus-poc

# Restore dependencies
dotnet restore

# Build solution
dotnet build
```

### Running the Application

**Desktop UI:**
```bash
cd AntivirusPoC.UI
dotnet run
```

**Command-Line Test:**
```bash
cd TestScanner
dotnet run              # Quick test
dotnet run folder       # Full directory scan
```

**Unit Tests:**
```bash
dotnet test
```

## 🧪 Test Files

The repository includes harmless test files for validation:

- **`eicar.com.txt`** - Standard [EICAR test file](https://www.eicar.org/download-anti-malware-testfile/) (universally recognized safe test pattern)
- **`dummy_virus.txt`** - Custom test signature for demonstration

⚠️ **These are NOT real malware** - Safe test patterns used globally for AV testing.

> **Note:** Actual signature strings are not displayed in this documentation to prevent false positives from web-based antivirus scanners. See source code for implementation details.

## 🏗️ Project Structure

```
AntivirusPoC/
├── AntivirusPoC.Core/          # Core scanning engine
│   ├── ScannerService.cs       # Main scanning logic
│   └── MalwareSignature.cs     # Signature definitions
├── AntivirusPoC.UI/            # Avalonia desktop application
│   ├── Views/                  # UI views
│   └── ViewModels/             # MVVM view models
├── AntivirusPoC.Tests/         # Unit tests
├── TestScanner/                # CLI testing tool
├── TestFileGenerator/          # Test file generator
├── eicar.com.txt               # EICAR test file
└── dummy_virus.txt             # Custom test file
```

## 🔍 How It Works

### 1. Signature-Based Detection
```csharp
// Searches for known malware patterns in file content
// Example: EICAR test signature (string omitted for safety)
"X5O!P%@AP[...TRUNCATED...]$EICAR-STANDARD-ANTIVIRUS-TEST-FILE!$H+H*"
```

### 2. Hash-Based Detection
```csharp
// Compares SHA256 file hash against known malware database
SHA256(file) == "275A021BBFB6489E54D471899F7DB9D1663FC695EC2FE2A2C4538AABF651FD0F"
```

### 3. Smart Filtering
- **Skip:** `.csproj`, `.sln`, `.json` (metadata files)
- **Scan:** `.exe`, `.dll`, `.bat`, `.sh`, `.cs`, `.py`, `.txt` (potential threats)
- **Whitelist:** `bin/`, `obj/`, `.git/` (build artifacts)

## 📊 Detection Methods

| Method | Description | Pros | Cons |
|--------|-------------|------|------|
| **Signature** | String pattern matching | Fast, accurate for known threats | Misses new/modified malware |
| **Hash** | SHA256 fingerprinting | Extremely accurate | Fails if file modified |
| **Heuristic** | Behavior analysis | Detects unknown threats | High false positive rate |

*This PoC implements Signature + Hash detection*

## ⚙️ Configuration

Edit `ScannerService.cs` to customize:

```csharp
// Add new malware signatures
new MalwareSignature("Trojan-X", "Description", "MALICIOUS_PATTERN")

// Add file hash to database
_malwareHashes.Add("SHA256_HASH_HERE");

// Modify whitelisted extensions
_whitelistedExtensions.Add(".myext");
```

## 🧑‍💻 Development

### Adding New Signatures
```csharp
_signatures.Add(new MalwareSignature(
    "MyThreat",
    "Description of threat",
    "MALICIOUS_PATTERN_TO_DETECT"
));
```

### Running Tests
```bash
dotnet test --logger "console;verbosity=detailed"
```

### Building Release
```bash
dotnet publish -c Release -r linux-x64 --self-contained
```

## 📚 Educational Goals

This project demonstrates:
- ✅ Basic antivirus detection techniques
- ✅ File I/O and cryptographic hashing
- ✅ Async/await patterns in C#
- ✅ MVVM architecture with Avalonia
- ✅ Unit testing with xUnit
- ✅ Cross-platform .NET development

## ⚠️ Limitations

**This is a PoC, NOT production-ready software:**
- ❌ No real-time protection
- ❌ No kernel-level integration
- ❌ Limited signature database
- ❌ No heuristic/behavioral analysis
- ❌ No automatic updates
- ❌ No network traffic monitoring

## 🤝 Contributing

Contributions welcome! Please:
1. Fork the repository
2. Create feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open Pull Request

## 📜 License

MIT License - See [LICENSE](LICENSE) for details

## 🔒 Security Notice

**DO NOT use this for actual malware detection!** This is an educational tool with limited capabilities. For real protection, use professional antivirus solutions like:
- Windows Defender
- ClamAV (open-source)
- Malwarebytes
- Kaspersky, Norton, etc.

## 📧 Contact

Created for educational purposes - Feel free to learn, modify, and experiment!

---

**⭐ Star this repo if you found it helpful for learning!**

## 🙏 Acknowledgments

- [EICAR](https://www.eicar.org/) - Standard antivirus test file
- [Avalonia UI](https://avaloniaui.net/) - Cross-platform UI framework
- [.NET Foundation](https://dotnetfoundation.org/)

---

*Last Updated: January 2026*
