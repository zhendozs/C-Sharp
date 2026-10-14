using System.Xml.Serialization;

namespace lab3.Models;

[XmlType("word")]
public class Word : Token
{
    public Word() { }
    public Word(string value) : base(value) { }

    [XmlIgnore]
    public int Length => Value.Length;
}