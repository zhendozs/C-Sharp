namespace lab5.Models.Sweets;

public class CaramelCandy : Candy
{
    public string Filling { get; }

    public CaramelCandy(string name, double weight, double sugarContent, string filling)
        : base(name, weight, sugarContent)
    {
        Filling = filling;
    }

    public override string GetDescription() => $"Карамель с начинкой \"{Filling}\"";
}