using System;

public class Fruit : Item
{
    private int _vitaminC;

    public int VitaminC
    {
        get => _vitaminC;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Содержание витамина С не может быть отрицательным.");
            _vitaminC = value;
        }
    }

    public Fruit(string name, int weigth, int vitaminC) : base(name, weigth)
    {
        VitaminC = vitaminC;
    }

    public override string ToString()
    {
        return $"Фрукт: {base.ToString()}, витамин С: {VitaminC} мг";
    }
}