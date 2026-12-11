using System;

class Program
{
    static void Main()
    {
        Gift gift = new();

        gift.Add(new Candy("Трюфель", 180, 540));
        gift.Add(new Candy("Алёнка", 220, 510));

        if (!gift.IsFruit())
        {
            gift.Add(new Fruit("Мандарин", 150, 38));
        }

        gift.Sort();

        if (gift.Weigth > 500)
        {
            gift.RemoveHeaviest();
        }

        Console.WriteLine("Состав новогоднего подарка:");
        Console.WriteLine(gift);
        Console.WriteLine($"Суммарный вес подарка: {gift.Weigth} г");
    }
}