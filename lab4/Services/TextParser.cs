using System.Text.RegularExpressions;
using lab4.Models;

namespace lab4.Services;

public class TextParser
{
    private static readonly Regex TokenRegex = new(@"[\p{L}\d]+(?:['-][\p{L}\d]+)*|[^\p{L}\d\s]+", RegexOptions.Compiled);
    private static readonly Regex WordCheckRegex = new(@"^[\p{L}\d]", RegexOptions.Compiled);

    public Text ParseFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"[ОШИБКА] Файл {filePath} не найден!");
            return new Text();
        }

        string content = File.ReadAllText(filePath);
        return Parse(content);
    }

    public Text Parse(string content)
    {
        var text = new Text();
        var currentSentence = new Sentence();

        string[] lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

        for (int i = 0; i < lines.Length; i++)
        {
            int lineNumber = i + 1;
            MatchCollection matches = TokenRegex.Matches(lines[i]);

            foreach (Match match in matches)
            {
                string val = match.Value;

                if (WordCheckRegex.IsMatch(val))
                {
                    currentSentence.AddToken(new Word(val, lineNumber));
                }
                else
                {
                    currentSentence.AddToken(new Punctuation(val));

                    if (val.Contains('.') || val.Contains('!') || val.Contains('?'))
                    {
                        text.AddSentence(currentSentence);
                        currentSentence = new Sentence();
                    }
                }
            }
        }

        if (currentSentence.Tokens.Count > 0)
        {
            text.AddSentence(currentSentence);
        }

        return text;
    }
}