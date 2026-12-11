using System;

public class Candy : Item
{
    private int _calories;
    public int Calories
    {
        get => _calories;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Калорийность не может быть отрицательной.");
            _calories = value;
        }
    }

    public Candy(string name, int weigth, int calories) : base(name, weigth)
    {
        Calories = calories;
    }

    public override string ToString()
    {
        return $"Конфета: {base.ToString()}, калорийность: {Calories} ккал";
    }
}