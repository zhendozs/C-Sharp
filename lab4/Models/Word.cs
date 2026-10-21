using System.Xml.Serialization;

namespace lab4.Models;

[XmlType("word")]
public class Word : Token
{
    [XmlIgnore]
    public int LineNumber { get; set; }

    public Word() { }

    public Word(string value, int lineNumber = 1) : base(value)
    {
        LineNumber = lineNumber;
    }

    [XmlIgnore]
    public int Length => Value.Length;
}