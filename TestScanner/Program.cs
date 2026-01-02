using AntivirusPoC.Core;

if (args.Length > 0 && args[0] == "folder")
{
    Console.WriteLine("🔍 Akıllı Antivirüs - Klasör Taraması");
    Console.WriteLine("====================================\n");

    var scanner = new ScannerService();

    Console.WriteLine("📁 Tüm Anti klasörünü tarıyorum...\n");

    var results = await scanner.ScanDirectoryAsync("/home/berkayhsrt/Anti");

    Console.WriteLine($"\n📊 TARAMA SONUÇLARI:");
    Console.WriteLine($"   Toplam dosya: {results.Count}");
    Console.WriteLine($"   Virüslü: {results.Count(r => r.IsInfected)}");
    Console.WriteLine($"   Temiz: {results.Count(r => !r.IsInfected && r.Message == "Clean")}");
    Console.WriteLine($"   Atlanan: {results.Count(r => r.Message.StartsWith("Skipped"))}");

    Console.WriteLine($"\n⚠️ VİRÜSLÜ DOSYALAR:");
    foreach (var result in results.Where(r => r.IsInfected))
    {
        Console.WriteLine($"   • {Path.GetFileName(result.FilePath)}: {result.Message}");
    }

    Console.WriteLine($"\n✅ TEMİZ DOSYALAR:");
    foreach (var result in results.Where(r => !r.IsInfected && r.Message == "Clean").Take(5))
    {
        Console.WriteLine($"   • {Path.GetFileName(result.FilePath)}");
    }

    Console.WriteLine($"\n🛡️ ATLANAN DOSYALAR (İlk 10):");
    foreach (var result in results.Where(r => r.Message.StartsWith("Skipped")).Take(10))
    {
        Console.WriteLine($"   • {Path.GetFileName(result.FilePath)}: {result.Message}");
    }

    if (results.Count(r => r.Message.StartsWith("Skipped")) > 10)
    {
        Console.WriteLine($"   ... ve {results.Count(r => r.Message.StartsWith("Skipped")) - 10} dosya daha");
    }
}
else
{
    Console.WriteLine("🔍 Antivirüs Test - Virüs Tespiti Kanıtı");
    Console.WriteLine("=========================================\n");

    var scanner = new ScannerService();

    // Test 1: EICAR dosyası
    Console.WriteLine("📄 Test 1: eicar.com.txt taranıyor...");
    var result1 = await scanner.ScanFileAsync("../eicar.com.txt");
    Console.WriteLine($"   Sonuç: {(result1.IsInfected ? "⚠️ VİRÜS TESPİT EDİLDİ" : "✅ Temiz")}");
    Console.WriteLine($"   Mesaj: {result1.Message}\n");

    // Test 2: Dummy virus
    Console.WriteLine("📄 Test 2: dummy_virus.txt taranıyor...");
    var result2 = await scanner.ScanFileAsync("../dummy_virus.txt");
    Console.WriteLine($"   Sonuç: {(result2.IsInfected ? "⚠️ VİRÜS TESPİT EDİLDİ" : "✅ Temiz")}");
    Console.WriteLine($"   Mesaj: {result2.Message}\n");

    // Test 3: Temiz dosya
    Console.WriteLine("📄 Test 3: Temiz dosya oluşturuluyor ve taranıyor...");
    await File.WriteAllTextAsync("clean_test.txt", "Bu dosya tamamen güvenli ve temizdir.");
    var result3 = await scanner.ScanFileAsync("clean_test.txt");
    Console.WriteLine($"   Sonuç: {(result3.IsInfected ? "⚠️ VİRÜS TESPİT EDİLDİ" : "✅ Temiz")}");
    Console.WriteLine($"   Mesaj: {result3.Message}\n");
    File.Delete("clean_test.txt");

    // Test 4: Kaynak kod dosyası (whitelist)
    Console.WriteLine("📄 Test 4: Program.cs taranıyor (kaynak kod)...");
    var result4 = await scanner.ScanFileAsync("Program.cs");
    Console.WriteLine($"   Sonuç: {result4.Message}");
    if (result4.Message.Contains("Skipped"))
    {
        Console.WriteLine($"   ⚠️ HATA: .cs dosyaları atlanmamalı!");
    }
    else
    {
        Console.WriteLine($"   ✅ .cs dosyaları artık taranıyor (güvenlik)");
    }

    Console.WriteLine("═══════════════════════════════════════");
    Console.WriteLine("✅ Tüm testler tamamlandı!");
    Console.WriteLine($"   Virüslü dosyalar: {(result1.IsInfected ? 1 : 0) + (result2.IsInfected ? 1 : 0)}");
    Console.WriteLine($"   Temiz dosyalar: {(result3.IsInfected ? 0 : 1)}");
    Console.WriteLine($"\n💡 Klasör taraması için: dotnet run folder");
}
