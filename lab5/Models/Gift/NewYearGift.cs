using lab5.Models.Sweets;

namespace lab5.Models.Gift;

public class NewYearGift
{
    public string Title { get; set; } = "Новогодний подарок";
    private readonly List<Sweet> _items = new();

    public IReadOnlyList<Sweet> Items => _items.AsReadOnly(); // позволяет коду читать элементы, но запрещает вызывать методы

    public void Add(Sweet item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }

    public double GetTotalWeight() => _items.Sum(s => s.Weight);

    public void SortByWeight()
    {
        _items.Sort((a, b) => a.Weight.CompareTo(b.Weight));
    }

    public void SortBySugar()
    {
        _items.Sort((a, b) => a.SugarContent.CompareTo(b.SugarContent));
    }

    public IEnumerable<Sweet> FindBySugarRange(double minSugar, double maxSugar)
    {
        return _items.Where(s => s.SugarContent >= minSugar && s.SugarContent <= maxSugar);
    }

    public void PrintDetails()
    {
        Console.WriteLine($" {Title} (Всего сладостей: {_items.Count}, Общий вес: {GetTotalWeight():F1} г)");
        for (int i = 0; i < _items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_items[i]}");
        }
    }
}