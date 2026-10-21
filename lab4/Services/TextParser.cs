using System.Text.RegularExpressions;
using lab4.Models;

namespace lab4.Services;

public class TextParser
{
    // Ищем слова (включая дефисы и апострофы внутри) или знаки препинания
    private static readonly Regex TokenRegex = new(@"[\p{L}\d]+(?:['-][\p{L}\d]+)*|[^\p{L}\d\s]+", RegexOptions.Compiled);
    private static readonly Regex WordCheckRegex = new(@"^[\p{L}\d]", RegexOptions.Compiled);

    public Text ParseFile(string filePath)
    {
        string content = File.ReadAllText(filePath);
        return Parse(content);
    }

    public Text Parse(string content)
    {
        var text = new Text();
        var currentSentence = new Sentence();

        MatchCollection matches = TokenRegex.Matches(content);

        foreach (Match match in matches)
        {
            string val = match.Value;

            if (WordCheckRegex.IsMatch(val))
            {
                currentSentence.AddToken(new Word(val));
            }
            else
            {
                currentSentence.AddToken(new Punctuation(val));

                // Если токен содержит знак окончания предложения (. ! ?), завершаем предложение
                if (val.Contains('.') || val.Contains('!') || val.Contains('?'))
                {
                    text.AddSentence(currentSentence);
                    currentSentence = new Sentence();
                }
            }
        }

        // Если в конце текста не было точки, добавляем оставшиеся токены как последнее предложение
        if (currentSentence.Tokens.Count > 0)
        {
            text.AddSentence(currentSentence);
        }

        return text;
    }
}