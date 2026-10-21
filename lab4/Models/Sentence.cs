using System.Text;
using System.Xml.Serialization;

namespace lab4.Models;

[XmlType("sentence")]
public class Sentence
{
    [XmlIgnore]
    public List<Token> Tokens { get; set; } = new();

    // Свойство специально для генерации XML точно по примеру из задания (только слова)
    [XmlElement("word")]
    public List<string> XmlWords
    {
        get => Tokens.OfType<Word>().Select(w => w.Value).ToList();
        set { } // Пустой сеттер нужен для работы XmlSerializer
    }

    public Sentence() { }

    public void AddToken(Token token) => Tokens.Add(token);

    public IEnumerable<Word> GetWords() => Tokens.OfType<Word>();

    [XmlIgnore]
    public int WordCount => GetWords().Count();

    [XmlIgnore]
    public int Length => ToString().Length;

    [XmlIgnore]
    public bool IsInterrogative =>
        Tokens.LastOrDefault() is Punctuation p && p.Value.Contains('?');

    public override string ToString()
    {
        var sb = new StringBuilder();
        for (int i = 0; i < Tokens.Count; i++)
        {
            if (i > 0)
            {
                // Не ставим пробел перед знаками препинания (кроме тире)
                if (Tokens[i] is Word || (Tokens[i] is Punctuation p && p.Value == "-"))
                {
                    sb.Append(' ');
                }
            }
            sb.Append(Tokens[i].Value);
        }
        return sb.ToString();
    }
}