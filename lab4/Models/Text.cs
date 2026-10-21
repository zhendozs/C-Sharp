using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace lab4.Models;

[XmlRoot("text")]
public class Text
{
    [XmlElement("sentence")]
    public List<Sentence> Sentences { get; set; } = new();

    private static readonly HashSet<char> Consonants = new(
        "bcdfghjklmnpqrstvwxzбвгджзйклмнпрстфхцчшщBCDFGHJKLMNPQRSTVWXZБВГДЖЗЙКЛМНПРСТФХЦЧШЩ"
    );

    public Text() { }

    public void AddSentence(Sentence sentence)
    {
        if (sentence.Tokens.Count > 0)
            Sentences.Add(sentence);
    }

    // 1. Предложения в порядке возрастания количества слов
    public IEnumerable<Sentence> GetSentencesByWordCount()
    {
        return Sentences.OrderBy(s => s.WordCount);
    }

    // 2. Предложения в порядке возрастания длины предложения
    public IEnumerable<Sentence> GetSentencesByLength()
    {
        return Sentences.OrderBy(s => s.Length);
    }

    // 3. Во всех вопросительных предложениях найти слова заданной длины (без повторов)
    public IEnumerable<string> GetUniqueWordsInQuestions(int length)
    {
        return Sentences
            .Where(s => s.IsInterrogative)
            .SelectMany(s => s.GetWords())
            .Where(w => w.Length == length)
            .Select(w => w.Value.ToLowerInvariant())
            .Distinct();
    }

    // 4. Удалить из текста все слова заданной длины, начинающиеся с согласной буквы
    public void RemoveWordsStartingWithConsonant(int length)
    {
        foreach (var sentence in Sentences)
        {
            sentence.Tokens.RemoveAll(t =>
                t is Word w &&
                w.Length == length &&
                w.Value.Length > 0 &&
                Consonants.Contains(w.Value[0]));
        }
    }

    // 5. В некотором предложении заменить слова заданной длины на указанную подстроку
    public void ReplaceWordsInSentence(int sentenceIndex, int wordLength, string replacement)
    {
        if (sentenceIndex < 0 || sentenceIndex >= Sentences.Count)
            throw new ArgumentOutOfRangeException(nameof(sentenceIndex), "Индекс предложения вне диапазона.");

        var tokens = Sentences[sentenceIndex].Tokens;
        for (int i = 0; i < tokens.Count; i++)
        {
            if (tokens[i] is Word w && w.Length == wordLength)
            {
                tokens[i] = new Word(replacement);
            }
        }
    }

    // 6. Удалить стоп-слова из текста
    public void RemoveStopWords(HashSet<string> stopWords)
    {
        foreach (var sentence in Sentences)
        {
            sentence.Tokens.RemoveAll(t =>
                t is Word w && stopWords.Contains(w.Value.ToLowerInvariant()));
        }
    }

    // 7. Экспортировать текстовый объект в XML-документ
    public void ExportToXml(string filePath)
    {
        var serializer = new XmlSerializer(typeof(Text));
        var namespaces = new XmlSerializerNamespaces();
        namespaces.Add(string.Empty, string.Empty); // Убираем лишние xmlns-атрибуты как на скриншоте

        var settings = new XmlWriterSettings
        {
            Indent = true,
            IndentChars = "    ",
            Encoding = new UTF8Encoding(false)
        };

        using var writer = XmlWriter.Create(filePath, settings);
        writer.WriteProcessingInstruction("xml", "version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"");
        serializer.Serialize(writer, this, namespaces);
    }

    public static HashSet<string> LoadStopWords(params string[] filePaths)
    {
        var stopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var path in filePaths)
        {
            if (File.Exists(path))
            {
                foreach (var line in File.ReadAllLines(path))
                {
                    var trimmed = line.Trim();
                    if (!string.IsNullOrEmpty(trimmed))
                    {
                        stopWords.Add(trimmed);
                    }
                }
            }
        }
        return stopWords;
    }

    // Построение конкорданса с использованием Dictionary и SortedSet
    public IDictionary<string, ConcordanceEntry> BuildConcordance()
    {
        var dictionary = new Dictionary<string, ConcordanceEntry>(StringComparer.OrdinalIgnoreCase);

        foreach (var sentence in Sentences)
        {
            foreach (var word in sentence.GetWords())
            {
                string key = word.Value.ToLowerInvariant();

                if (!dictionary.TryGetValue(key, out var entry))
                {
                    entry = new ConcordanceEntry(key);
                    dictionary[key] = entry;
                }

                entry.AddOccurrence(word.LineNumber);
            }
        }

        // Возвращаем слова отсортированными по алфавиту
        return dictionary
            .OrderBy(kvp => kvp.Key)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
    }

    public void PrintConcordance()
    {
        var concordance = BuildConcordance();
        foreach (var entry in concordance.Values)
        {
            Console.WriteLine(entry);
        }
    }
    public override string ToString()
    {
        return string.Join(Environment.NewLine, Sentences.Select(s => s.ToString()));
    }
}