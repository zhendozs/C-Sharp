namespace lab5.Models.Sweets;

public abstract class Candy : Sweet
{
    public bool HasWrapper { get; }

    protected Candy(string name, double weight, double sugarContent, bool hasWrapper = true)
        : base(name, weight, sugarContent)
    {
        HasWrapper = hasWrapper;
    }
}