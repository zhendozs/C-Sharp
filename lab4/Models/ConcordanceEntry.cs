namespace lab4.Models;

public class ConcordanceEntry
{
    public string Word { get; }
    public int Count { get; private set; }
    public SortedSet<int> LineNumbers { get; } = new();

    public ConcordanceEntry(string word)
    {
        Word = word;
    }

    public void AddOccurrence(int lineNumber)
    {
        Count++;
        LineNumbers.Add(lineNumber);
    }

    public override string ToString()
    {
        // Форматирование с точками как в примере задания: "word..................4: 1 2 3"
        string dots = new string('.', Math.Max(2, 26 - Word.Length));
        string lines = string.Join(" ", LineNumbers);
        return $"{Word}{dots}{Count}: {lines}";
    }
}