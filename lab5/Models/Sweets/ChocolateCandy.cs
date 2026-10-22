namespace lab5.Models.Sweets;

public class ChocolateCandy : Candy
{
    public string ChocolateType { get; } // "Темный", "Молочный", "Белый"
    public double CocoaPercentage { get; }

    public ChocolateCandy(string name, double weight, double sugarContent, string chocolateType, double cocoaPercentage)
        : base(name, weight, sugarContent)
    {
        ChocolateType = chocolateType;
        CocoaPercentage = cocoaPercentage;
    }

    public override string GetDescription() =>
        $"Шоколадная конфета ({ChocolateType}, какао: {CocoaPercentage}%)";
}