namespace lab5.Models.Sweets;

public abstract class Sweet
{
    public string Name { get; }
    public double Weight { get; }        // в граммах
    public double SugarContent { get; }  // в процентах (0 - 100%)

    protected Sweet(string name, double weight, double sugarContent)
    {
        if (weight <= 0)
            throw new ArgumentException("Вес должен быть больше 0", nameof(weight));
        if (sugarContent is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(sugarContent), "Сахар должен быть от 0% до 100%");

        Name = name;
        Weight = weight;
        SugarContent = sugarContent;
    }

    public abstract string GetDescription();

    public override string ToString()
    {
        return $"{Name} | Вес: {Weight:F1}г | Сахар: {SugarContent:F1}% | {GetDescription()}";
    }
}