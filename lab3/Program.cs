using lab3.Models;
using lab3.Services;

var parser = new TextParser();
string sampleFile = "sample.txt";

Console.WriteLine("=== ИСХОДНЫЙ ТЕКСТ ===");
Text text = parser.ParseFile(sampleFile);
Console.WriteLine(text);
Console.WriteLine();

// 1. Сортировка по количеству слов
Console.WriteLine("=== 1. ПРЕДЛОЖЕНИЯ ПО ВОЗРАСТАНИЮ КОЛИЧЕСТВА СЛОВ ===");
foreach (var s in text.GetSentencesByWordCount())
{
    Console.WriteLine($"[Слов: {s.WordCount}] {s}");
}
Console.WriteLine();

// 2. Сортировка по длине предложения
Console.WriteLine("=== 2. ПРЕДЛОЖЕНИЯ ПО ВОЗРАСТАНИЮ ДЛИНЫ ===");
foreach (var s in text.GetSentencesByLength())
{
    Console.WriteLine($"[Длина: {s.Length}] {s}");
}
Console.WriteLine();

// 3. Слова заданной длины в вопросительных предложениях
int targetQuestionWordLen = 4;
Console.WriteLine($"=== 3. УНИКАЛЬНЫЕ СЛОВА ДЛИНЫ {targetQuestionWordLen} В ВОПРОСИТЕЛЬНЫХ ПРЕДЛОЖЕНИЯХ ===");
var questionWords = text.GetUniqueWordsInQuestions(targetQuestionWordLen);
Console.WriteLine(string.Join(", ", questionWords));
Console.WriteLine();

// 4. Удаление слов заданной длины, начинающихся на согласную
int removeConsonantLen = 4;
Console.WriteLine($"=== 4. ТЕКСТ ПОСЛЕ УДАЛЕНИЯ СЛОВ ДЛИНЫ {removeConsonantLen}, НАЧИНАЮЩИХСЯ С СОГЛАСНОЙ ===");
Text textForConsonants = parser.ParseFile(sampleFile);
textForConsonants.RemoveWordsStartingWithConsonant(removeConsonantLen);
Console.WriteLine(textForConsonants);
Console.WriteLine();

// 5. Замена слов заданной длины в предложении на подстроку
int sentenceIdx = 0;
int replaceWordLen = 6;
string replacement = "БОЛЬШОЙ";
Console.WriteLine($"=== 5. ЗАМЕНА СЛОВ ДЛИНЫ {replaceWordLen} В ПРЕДЛОЖЕНИИ #{sentenceIdx + 1} НА \"{replacement}\" ===");
Text textForReplace = parser.ParseFile(sampleFile);
textForReplace.ReplaceWordsInSentence(sentenceIdx, replaceWordLen, replacement);
Console.WriteLine(textForReplace.Sentences[sentenceIdx]);
Console.WriteLine();

// 6. Удаление стоп-слов
Console.WriteLine("=== 6. ТЕКСТ ПОСЛЕ УДАЛЕНИЯ СТОП-СЛОВ (RU + EN) ===");
var stopWords = Text.LoadStopWords("stopwords_en.txt", "stopwords_ru.txt");
Text textWithoutStopWords = parser.ParseFile(sampleFile);
textWithoutStopWords.RemoveStopWords(stopWords);
Console.WriteLine(textWithoutStopWords);
Console.WriteLine();

// 7. Экспорт в XML
string xmlOutputPath = "output.xml";
Console.WriteLine($"=== 7. ЭКСПОРТ В XML ({xmlOutputPath}) ===");
text.ExportToXml(xmlOutputPath);
Console.WriteLine(File.ReadAllText(xmlOutputPath));