namespace lab5.Models.Sweets;

public class Waffle : Sweet
{
    public int LayersCount { get; }

    public Waffle(string name, double weight, double sugarContent, int layersCount)
        : base(name, weight, sugarContent)
    {
        LayersCount = layersCount;
    }

    public override string GetDescription() => $"Хрустящие вафли ({LayersCount} слоёв)";
}