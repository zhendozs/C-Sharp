using System;
using System.Collections.Generic;
using System.Linq;

public class Gift
{
    private readonly List<Item> _items = new();
    public int Weigth => _items.Sum(item => item.Weigth);

    public void Add(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items.Add(item);
    }

    public bool IsFruit()
    {
        return _items.OfType<Fruit>().Any();
    }

    public void Sort()
    {
        _items.Sort();
    }

    public void RemoveHeaviest()
    {
        if (_items.Count == 0) return;

        Item heaviest = _items.Max()!;
        _items.Remove(heaviest);
    }

    public override string ToString()
    {
        if (_items.Count == 0)
            return "Подарок пуст.";

        return string.Join(Environment.NewLine, _items);
    }
}