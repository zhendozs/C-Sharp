using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace lab3.Models;

[XmlRoot("text")]
public class Text
{
    [XmlElement("sentence")]
    public List<Sentence> Sentences { get; set; } = new();

    private static readonly HashSet<char> Consonants = new(
        "bcdfghjklmnpqrstvwxzбвгджзйклмнпрстфхцчшщBCDFGHJKLMNPQRSTVWXZБВГДЖЗЙКЛМНПРСТФХЦЧШЩ"
    );

    public Text() { }

    public void AddSentence(Sentence sentence) //проверяет если ли токены и + 
    {
        if (sentence.Tokens.Count > 0)
            Sentences.Add(sentence);
    }

    public IEnumerable<Sentence> GetSentencesByWordCount()
    {
        return Sentences.OrderBy(s => s.WordCount); //сортирует по возрастанию числаа слов
    }

    public IEnumerable<Sentence> GetSentencesByLength()
    {
        return Sentences.OrderBy(s => s.Length); //сортирует по возрастанию числа символов
    }

    public IEnumerable<string> GetUniqueWordsInQuestions(int length)
    {
        return Sentences //находит ? предложения и выбирает уникальные слова 
            .Where(s => s.IsInterrogative)
            .SelectMany(s => s.GetWords())
            .Where(w => w.Length == length)
            .Select(w => w.Value.ToLowerInvariant())
            .Distinct();
    }

    public void RemoveWordsStartingWithConsonant(int length)
    {
        foreach (var sentence in Sentences) //удаляет слова где первая бууква согл
        {
            sentence.Tokens.RemoveAll(t =>
                t is Word w &&
                w.Length == length &&
                w.Value.Length > 0 &&
                Consonants.Contains(w.Value[0]));
        }
    }

    public void ReplaceWordsInSentence(int sentenceIndex, int wordLength, string replacement)
    {
        //находит слова и заменяет на строку 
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

    public void RemoveStopWords(HashSet<string> stopWords)
    {
        // удаляет слова входщие в стоп слова
        foreach (var sentence in Sentences)
        {
            sentence.Tokens.RemoveAll(t =>
                t is Word w && stopWords.Contains(w.Value.ToLowerInvariant()));
        }
    }

    public void ExportToXml(string filePath)
    {
        //переделывает в xml файл 
        var serializer = new XmlSerializer(typeof(Text));
        var namespaces = new XmlSerializerNamespaces();
        namespaces.Add(string.Empty, string.Empty);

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
        //считывает стоп слова из файлов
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

    public override string ToString() //все в одну строку делает 
    {
        return string.Join(Environment.NewLine, Sentences.Select(s => s.ToString()));
    }
}