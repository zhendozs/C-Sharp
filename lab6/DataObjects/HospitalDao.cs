using System.Xml.Serialization;
using BusinessObjects;
namespace DataObjects;

public class HospitalData
{
    public List<Department> Departments { get; set; } = new();
    public List<Staff> Staff { get; set; } = new();
    public List<Patient> Patients { get; set; } = new();
}

// Паттерн DAO: остальные уровни не знают о формате хранения
public interface IHospitalDao
{
    HospitalData Load();
    void Save(HospitalData data);
}

public class XmlHospitalDao : IHospitalDao
{
    private readonly string path;
    private readonly XmlSerializer serializer = new(typeof(HospitalData));
    public XmlHospitalDao(string path) => this.path = path;

    public HospitalData Load()
    {
        if (!File.Exists(path)) return Seed();
        using var stream = File.OpenRead(path);
        return (HospitalData)serializer.Deserialize(stream);
    }

    public void Save(HospitalData data)
    {
        // Сначала временный файл, чтобы не повредить основной при сбое
        var temp = path + ".tmp";
        using (var stream = File.Create(temp)) serializer.Serialize(stream, data);
        File.Move(temp, path, true);
    }

    // Начальные данные при первом запуске
    private static HospitalData Seed()
    {
        var data = new HospitalData();
        data.Staff.Add(new Doctor { FullName = "Орлов А. П. (дежурный)", IsOnDuty = true });
        (string Dep, string Doc)[] seed =
        {
            ("Кардиологическое", "Иванова М. С."),
            ("Хирургическое", "Петров И. В."),
            ("Неврологическое", "Сидорова Е. Н.")
        };
        foreach (var (depName, docName) in seed)
        {
            var dep = new Department { Name = depName };
            data.Departments.Add(dep);
            data.Staff.Add(new Doctor { FullName = docName, DepartmentId = dep.Id });
        }
        data.Staff.Add(new Nurse { FullName = "Козлова О. Д." });
        data.Staff.Add(new Nurse { FullName = "Морозова Т. А." });
        return data;
    }
}
