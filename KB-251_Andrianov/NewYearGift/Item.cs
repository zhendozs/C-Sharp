using System;

public abstract class Item : IComparable<Item>
{
    private string _name = string.Empty;
    private int _weigth;

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название компонента  не может быть пустым.", nameof(value));
            _name = value;
        }
    }
    public int Weigth
    {
        get => _weigth;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Вес должен быть больше 0 г.");
            _weigth = value;
        }
    }

    protected Item(string name, int weigth)
    {
        Name = name;
        Weigth = weigth;
    }

    public int CompareTo(Item? other)
    {
        if (other is null) return 1;
        return Weigth.CompareTo(other.Weigth);
    }

    public override string ToString()
    {
        return $"{Name} (вес: {Weigth} г)";
    }
}