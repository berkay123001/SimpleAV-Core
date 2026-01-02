using System.Text;
using System.Security.Cryptography;

namespace AntivirusPoC.Core;

public class ScannerService
{
    private readonly List<MalwareSignature> _signatures;
    private readonly HashSet<string> _malwareHashes;
    private readonly HashSet<string> _whitelistedExtensions;
    private readonly HashSet<string> _scannableExtensions;
    private readonly HashSet<string> _whitelistedFolders;
    private const long MaxFileSizeBytes = 50 * 1024 * 1024; // 50 MB
    private const long MinFileSizeBytes = 1; // 1 byte

    public ScannerService()
    {
        _signatures = new List<MalwareSignature>
        {
            new MalwareSignature(
                "EICAR-Test-File", 
                "Standard Antivirus Test File", 
                "X5O!P%@AP[4\\PZX54(P^)7CC)7}$EICAR-STANDARD-ANTIVIRUS-TEST-FILE!$H+H*"
            ),
            new MalwareSignature(
                "Dummy-Trojan-A",
                "Simulated Trojan Horse",
                "DUMMY-VIRUS-SIGNATURE-882190"
            )
        };

        // Known malware hashes (SHA256)
        _malwareHashes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "275A021BBFB6489E54D471899F7DB9D1663FC695EC2FE2A2C4538AABF651FD0F", // EICAR hash
            "44D88612FEA8A8F36DE82E1278ABB02F" // Alternative EICAR MD5
        };

        // Whitelist - only skip pure config/metadata files (NOT source code!)
        // Source code CAN contain malicious code, so we scan it!
        _whitelistedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".csproj", ".sln", ".json", ".config",
            ".md", ".gitignore", ".yml", ".yaml",
            ".xml", ".props", ".targets"
        };

        // Only scan these potentially dangerous extensions
        _scannableExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            // Executables
            ".exe", ".dll", ".so", ".dylib", ".bin",
            // Scripts - CAN BE MALICIOUS!
            ".bat", ".cmd", ".sh", ".ps1", ".vbs", ".js",
            ".py", ".rb", ".pl", ".php", ".cs", ".cpp", ".c",
            // Archives
            ".jar", ".msi", ".scr", ".zip", ".rar", ".7z",
            // Documents
            ".txt", ".doc", ".docx", ".pdf", ".xls", ".xlsx",
            // Test files
            ".com" // EICAR test file
        };

        // Whitelist folders - skip these directories
        _whitelistedFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "bin", "obj", ".git", ".vs", "node_modules",
            "AntivirusPoC.Core", "AntivirusPoC.UI", "AntivirusPoC.Tests",
            "TestFileGenerator", "TestScanner"
        };
    }

    public async Task<ScanResult> ScanFileAsync(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new ScanResult(filePath, false, "File not found", null);
        }

        try
        {
            // Smart filtering: check extension first
            string extension = Path.GetExtension(filePath);
            
            // Skip whitelisted extensions (source code)
            if (_whitelistedExtensions.Contains(extension))
            {
                return new ScanResult(filePath, false, "Skipped (whitelisted extension)", null);
            }

            // Only scan known dangerous extensions
            if (!string.IsNullOrEmpty(extension) && !_scannableExtensions.Contains(extension))
            {
                return new ScanResult(filePath, false, "Skipped (safe extension)", null);
            }

            // Check file size
            var fileInfo = new FileInfo(filePath);
            if (fileInfo.Length < MinFileSizeBytes || fileInfo.Length > MaxFileSizeBytes)
            {
                return new ScanResult(filePath, false, "Skipped (file size out of range)", null);
            }

            // Hash-based detection (more reliable)
            string fileHash = await ComputeFileHashAsync(filePath);
            if (_malwareHashes.Contains(fileHash))
            {
                return new ScanResult(filePath, true, "Detected by hash signature", 
                    new MalwareSignature("Known-Malware", "Detected by hash", fileHash));
            }

            // Signature-based detection
            string content = await File.ReadAllTextAsync(filePath);

            foreach (var sig in _signatures)
            {
                if (content.Contains(sig.SignatureString))
                {
                    return new ScanResult(filePath, true, $"Detected {sig.Name}", sig);
                }
            }

            return new ScanResult(filePath, false, "Clean", null);
        }
        catch (Exception ex)
        {
            return new ScanResult(filePath, false, $"Error: {ex.Message}", null);
        }
    }

    private async Task<string> ComputeFileHashAsync(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        using var sha256 = SHA256.Create();
        byte[] hashBytes = await sha256.ComputeHashAsync(stream);
        return BitConverter.ToString(hashBytes).Replace("-", "");
    }

    public async Task<List<ScanResult>> ScanDirectoryAsync(string directoryPath, IProgress<int>? progress = null)
    {
        var results = new List<ScanResult>();
        if (!Directory.Exists(directoryPath))
            return results;

        try
        {
            // Use manual recursion or enumeration options to skip inaccessible directories?
            // Directory.GetFiles with AllDirectories throws if ANY directory is inaccessible.
            // A robust way is to use a stack-based traversal or a custom recursive function
            // that catches exceptions on individual directories.
            
            await Task.Run(() => ScanDirectoryRecursive(directoryPath, results, progress));
        }
        catch (Exception ex)
        {
             // Log or handle top-level error
             // For PoC, we might just add an error result
             results.Add(new ScanResult(directoryPath, false, $"Scan Error: {ex.Message}", null));
        }

        return results;
    }

    private void ScanDirectoryRecursive(string path, List<ScanResult> results, IProgress<int>? progress)
    {
        // Check if current directory is whitelisted
        string dirName = Path.GetFileName(path);
        if (_whitelistedFolders.Contains(dirName))
        {
            return; // Skip entire whitelisted folder
        }

        // 1. Scan files in current directory
        try
        {
            var files = Directory.GetFiles(path);
            foreach (var file in files)
            {
                var result = ScanFileAsync(file).Result; // Synchronous wait for this recursive structure implementation
                results.Add(result);
                // Note: accurate progress reporting is hard with recursion without knowing total file count beforehand
                // We could just report "pulsing" or estimated progress.
            }
        }
        catch (UnauthorizedAccessException) { /* Skip */ }
        catch (Exception) { /* Skip */ }

        // 2. Recurse into subdirectories
        try
        {
            var dirs = Directory.GetDirectories(path);
            foreach (var dir in dirs)
            {
                ScanDirectoryRecursive(dir, results, progress);
            }
        }
        catch (UnauthorizedAccessException) { /* Skip */ }
        catch (Exception) { /* Skip */ }
    }
}

public record ScanResult(string FilePath, bool IsInfected, string Message, MalwareSignature? DetectedThreat);
