using System.Xml.Serialization;
namespace BusinessObjects;

[XmlInclude(typeof(Injection)), XmlInclude(typeof(Pills)),
 XmlInclude(typeof(Diagnostic)), XmlInclude(typeof(Prophylactic))]
public abstract class Prescription : BusinessObject
{
    public string Name { get; set; }
    public int DoneCount { get; set; }
    protected Prescription() => AddRule(new RequiredRule(nameof(Name), "Укажите название назначения."));

    // Сколько раз назначение нужно выполнить
    public virtual int TotalCount() => 1;
    public bool IsCompleted() => DoneCount >= TotalCount();
    // По умолчанию назначения выполняют врачи
    public virtual bool CanBePerformedBy(Staff staff) => staff is Doctor;
    public abstract string Describe();
    public override string ToString() => $"{Describe()} [{DoneCount}/{TotalCount()}]";
}

public abstract class Medication : Prescription
{
    public override bool CanBePerformedBy(Staff staff) => staff is Nurse;
}

public class Injection : Medication
{
    public int Count { get; set; } = 1;
    public Injection() => AddRule(new RangeRule(nameof(Count), 1, 100, "Количество инъекций: 1–100."));
    public override int TotalCount() => Count;
    public override string Describe() => $"Инъекции: {Name}, кол-во {Count}";
}

public class Pills : Medication
{
    public string Dosage { get; set; }
    public int Days { get; set; } = 1;
    public Pills()
    {
        AddRule(new RequiredRule(nameof(Dosage), "Укажите дозировку."));
        AddRule(new RangeRule(nameof(Days), 1, 365, "Количество дней: 1–365."));
    }
    public override int TotalCount() => Days;
    public override string Describe() => $"Таблетки: {Name}, {Dosage}, дней: {Days}";
}

public class Diagnostic : Prescription
{
    public override string Describe() => $"Диагностика: {Name}";
}

public class Prophylactic : Prescription
{
    public override string Describe() => $"Профилактика: {Name}";
}
