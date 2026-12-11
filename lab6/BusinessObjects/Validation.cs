namespace BusinessObjects;

// Правило валидации одного свойства
public abstract class BusinessRule
{
    public string Property { get; }
    public string Error { get; }
    protected BusinessRule(string property, string error) { Property = property; Error = error; }
    public abstract bool Validate(BusinessObject obj);
    protected object GetValue(BusinessObject obj) => obj.GetType().GetProperty(Property).GetValue(obj);
}

public class RequiredRule : BusinessRule
{
    public RequiredRule(string property, string error) : base(property, error) { }
    public override bool Validate(BusinessObject obj) => !string.IsNullOrWhiteSpace(GetValue(obj)?.ToString());
}

public class RangeRule : BusinessRule
{
    private readonly int min, max;
    public RangeRule(string property, int min, int max, string error) : base(property, error)
    { this.min = min; this.max = max; }
    public override bool Validate(BusinessObject obj)
    {
        int value = (int)GetValue(obj);
        return value >= min && value <= max;
    }
}

public class PastDateRule : BusinessRule
{
    public PastDateRule(string property, string error) : base(property, error) { }
    public override bool Validate(BusinessObject obj)
    {
        var date = (DateTime)GetValue(obj);
        return date <= DateTime.Today && date.Year >= 1900;
    }
}

// Базовый класс всех бизнес-сущностей
public abstract class BusinessObject
{
    private readonly List<BusinessRule> rules = new();
    public Guid Id { get; set; } = Guid.NewGuid();
    protected void AddRule(BusinessRule rule) => rules.Add(rule);
    public List<string> GetErrors() => rules.Where(r => !r.Validate(this)).Select(r => r.Error).ToList();

    public void EnsureValid()
    {
        var errors = GetErrors();
        if (errors.Count > 0) throw new InvalidOperationException(string.Join("\n", errors));
    }
}
