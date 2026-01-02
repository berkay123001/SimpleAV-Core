namespace TestFileGenerator;

class Program
{
    static void Main(string[] args)
    {
        string signature = "DUMMY-VIRUS-SIGNATURE-882190";
        string fileName = "dummy_virus.txt";
        
        // Write the dummy virus file
        File.WriteAllText(fileName, $"This is a harmless test file.\nIt contains the signature: {signature}");
        
        Console.WriteLine($"Generated {fileName} with virus signature.");
        
        // Also generate EICAR just in case
        string eicar = "X5O!P%@AP[4\\PZX54(P^)7CC)7}$EICAR-STANDARD-ANTIVIRUS-TEST-FILE!$H+H*";
        File.WriteAllText("eicar.com.txt", eicar);
        Console.WriteLine("Generated eicar.com.txt");
    }
}
