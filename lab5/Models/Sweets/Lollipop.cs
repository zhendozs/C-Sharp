namespace lab5.Models.Sweets;

public class Lollipop : Candy
{
    public string Flavor { get; }

    public Lollipop(string name, double weight, double sugarContent, string flavor)
        : base(name, weight, sugarContent)
    {
        Flavor = flavor;
    }

    public override string GetDescription() => $"Леденец на палочке со вкусом \"{Flavor}\"";
}