using lab5.Models.Sweets;

namespace lab5.Models.Gift;

public class NewYearGift
{
    public string Title { get; set; } = "Новогодний подарок";
    private readonly List<Sweet> _items = new();

    public IReadOnlyList<Sweet> Items => _items.AsReadOnly();

    public void Add(Sweet item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }

    // Определение общего веса подарка
    public double GetTotalWeight() => _items.Sum(s => s.Weight);

    // Сортировка конфет в подарке по весу (возрастание)
    public void SortByWeight()
    {
        _items.Sort((a, b) => a.Weight.CompareTo(b.Weight));
    }

    // Сортировка конфет в подарке по содержанию сахара (возрастание)
    public void SortBySugar()
    {
        _items.Sort((a, b) => a.SugarContent.CompareTo(b.SugarContent));
    }

    // Найти сладости в подарке, соответствующие заданному диапазону содержания сахара
    public IEnumerable<Sweet> FindBySugarRange(double minSugar, double maxSugar)
    {
        return _items.Where(s => s.SugarContent >= minSugar && s.SugarContent <= maxSugar);
    }

    public void PrintDetails()
    {
        Console.WriteLine($"--- {Title} (Всего сладостей: {_items.Count}, Общий вес: {GetTotalWeight():F1} г) ---");
        for (int i = 0; i < _items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_items[i]}");
        }
    }
}