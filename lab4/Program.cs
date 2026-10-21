using lab4.Models;
using lab4.Services;

var parser = new TextParser();
string sampleFile = "sample.txt";

Console.WriteLine("=== ИСХОДНЫЙ ТЕКСТ (ПОСТРОЧНО) ===");
if (File.Exists(sampleFile))
{
    string[] lines = File.ReadAllLines(sampleFile);
    for (int i = 0; i < lines.Length; i++)
    {
        Console.WriteLine($"[{i + 1}] {lines[i]}");
    }
}
Console.WriteLine();

Text text = parser.ParseFile(sampleFile);

Console.WriteLine("=== КОНКОРДАНС (CONCORDANCE) ===");
text.PrintConcordance();