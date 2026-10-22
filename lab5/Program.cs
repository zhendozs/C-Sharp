using lab5.Models.Gift;
using lab5.Models.Sweets;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. Конструирование детского подарка с помощью Builder
var builder = new NewYearGiftBuilder();

NewYearGift gift = builder
    .SetTitle("Праздничный набор «Сладкая сказка»")
    .AddChocolates("Мишка на севере", weight: 15.5, sugar: 48.0, type: "Молочный", cocoa: 35.0, count: 2)
    .AddChocolates("Трюфель Классик", weight: 18.0, sugar: 35.5, type: "Темный", cocoa: 65.0, count: 2)
    .AddLollipops("Чупа-Чупс", weight: 12.0, sugar: 78.0, flavor: "Клубника", count: 2)
    .AddSweet(new CaramelCandy("Барбарис", weight: 8.5, sugarContent: 65.0, filling: "Ягодное повидло"))
    .AddSweet(new CaramelCandy("Дюшес", weight: 8.5, sugarContent: 64.0, filling: "Грушевый сироп"))
    .AddSweet(new Waffle("Артек", weight: 45.0, sugarContent: 42.0, layersCount: 5))
    .Build();

// 2. Вывод состава и общего веса собранного подарка
gift.PrintDetails();
Console.WriteLine($"\n ИТОГОВЫЙ ВЕС ПОДАРКА: {gift.GetTotalWeight():F1} грамм\n");

// 3. Сортировка сладостей в подарке по весу
Console.WriteLine("СЛАДОСТИ ПОСЛЕ СОРТИРОВКИ ПО ВЕСУ (по возрастанию)");
gift.SortByWeight();
gift.PrintDetails();
Console.WriteLine();

// 4. Поиск сладостей по заданному диапазону содержания сахара
double minSugar = 40.0;
double maxSugar = 60.0;

Console.WriteLine($"ПОИСК СЛАДОСТЕЙ С САХАРОМ ОТ {minSugar}% ДО {maxSugar}%");
var foundSweets = gift.FindBySugarRange(minSugar, maxSugar).ToList();

if (foundSweets.Count > 0)
{
    foreach (var sweet in foundSweets)
    {
        Console.WriteLine($"[НАЙДЕНО] {sweet.Name} -> {sweet.SugarContent}% сахара ({sweet.GetDescription()})");
    }
}
else
{
    Console.WriteLine("Сладости в указанном диапазоне не найдены.");
}