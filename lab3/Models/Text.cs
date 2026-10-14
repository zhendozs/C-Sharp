using System.Xml.Serialization;

namespace lab3.Models;

[XmlRoot("text")]
public class Text
{
    [XmlElement("sentence")]
    public List<Sentence> Sentences { get; set; } = new();

    public Text() { }

    public void AddSentence(Sentence sentence)
    {
        if (sentence.Tokens.Count > 0)
            Sentences.Add(sentence);
    }

    public override string ToString()
    {
        return string.Join(Environment.NewLine, Sentences.Select(s => s.ToString()));
    }
}