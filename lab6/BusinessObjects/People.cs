using System.Xml.Serialization;
namespace BusinessObjects;

public abstract class Person : BusinessObject
{
    public string FullName { get; set; }
    protected Person() => AddRule(new RequiredRule(nameof(FullName), "Укажите ФИО."));
    public override string ToString() => FullName;
}

[XmlInclude(typeof(Doctor)), XmlInclude(typeof(Nurse))]
public abstract class Staff : Person { }

public class Doctor : Staff
{
    public Guid? DepartmentId { get; set; }
    public bool IsOnDuty { get; set; }
}

public class Nurse : Staff { }

public class Patient : Person
{
    public DateTime BirthDate { get; set; } = DateTime.Today;
    public string Address { get; set; }
    public MedicalRecord Record { get; set; }

    public Patient()
    {
        AddRule(new PastDateRule(nameof(BirthDate), "Некорректная дата рождения."));
        AddRule(new RequiredRule(nameof(Address), "Укажите адрес."));
    }

    public override string ToString() =>
        $"{FullName}, {BirthDate:dd.MM.yyyy}" + (Record?.DischargedAt != null ? " (выписан)" : "");
}

public class Department : BusinessObject
{
    public string Name { get; set; }
    public override string ToString() => Name;
}
