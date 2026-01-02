using AntivirusPoC.Core;

namespace AntivirusPoC.Tests;

public class ScannerTests
{
    [Fact]
    public async Task ScanFileAsync_DetectsDummyVirus()
    {
        // Arrange
        var scanner = new ScannerService();
        string fileName = "test_virus.txt";
        await File.WriteAllTextAsync(fileName, "Content with DUMMY-VIRUS-SIGNATURE-882190 inside.");

        try
        {
            // Act
            var result = await scanner.ScanFileAsync(fileName);

            // Assert
            Assert.True(result.IsInfected);
            Assert.Contains("Dummy-Trojan-A", result.Message);
        }
        finally
        {
            if (File.Exists(fileName)) File.Delete(fileName);
        }
    }

    [Fact]
    public async Task ScanFileAsync_ReturnsCleanForSafeFile()
    {
        // Arrange
        var scanner = new ScannerService();
        string fileName = "clean_file.txt";
        await File.WriteAllTextAsync(fileName, "This is a safe file.");

        try
        {
            // Act
            var result = await scanner.ScanFileAsync(fileName);

            // Assert
            Assert.False(result.IsInfected);
            Assert.Equal("Clean", result.Message);
        }
        finally
        {
            if (File.Exists(fileName)) File.Delete(fileName);
        }
    }
}
