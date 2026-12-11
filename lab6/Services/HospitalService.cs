using System.Text;
using BusinessObjects;
using DataObjects;
namespace Services;

// Паттерн Facade: единственная точка входа для GUI
public class HospitalService
{
    private readonly IHospitalDao dao;
    private readonly HospitalData data;

    public HospitalService(string path) : this(new XmlHospitalDao(path)) { }
    public HospitalService(IHospitalDao dao)
    {
        this.dao = dao;
        data = dao.Load();
        dao.Save(data);
    }

    public List<Department> Departments => data.Departments;
    public List<Patient> Patients => data.Patients;
    public List<Doctor> DutyDoctors() => data.Staff.OfType<Doctor>().Where(d => d.IsOnDuty).ToList();
    public List<Doctor> DoctorsOf(Guid departmentId) =>
        data.Staff.OfType<Doctor>().Where(d => d.DepartmentId == departmentId).ToList();
    public List<Staff> PerformersFor(Prescription p) => data.Staff.Where(p.CanBePerformedBy).ToList();
    public Patient GetPatient(Guid id) => data.Patients.First(p => p.Id == id);
    private string StaffName(Guid? id) => data.Staff.FirstOrDefault(s => s.Id == id)?.FullName ?? "не назначен";
    private string DepartmentName(Guid id) => data.Departments.First(d => d.Id == id).Name;

    // Первичный осмотр: создание ЭМК и направление в отделение
    public void Admit(Patient patient, string diagnosis, string notes, Department department, Doctor duty)
    {
        Check(department != null, "Выберите отделение.");
        Check(duty is { IsOnDuty: true }, "Осмотр проводит дежурный врач.");
        var record = new MedicalRecord
        {
            Diagnosis = diagnosis, ExamNotes = notes, AdmittedAt = DateTime.Now,
            DepartmentId = department.Id, DutyDoctorId = duty.Id
        };
        var errors = patient.GetErrors().Concat(record.GetErrors()).ToList();
        Check(errors.Count == 0, string.Join("\n", errors));
        patient.Record = record;
        data.Patients.Add(patient);
        dao.Save(data);
    }

    public void AssignDoctor(Guid patientId, Doctor doctor)
    {
        var record = ActiveRecord(patientId);
        Check(doctor != null && doctor.DepartmentId == record.DepartmentId, "Выберите врача этого отделения.");
        record.AttendingDoctorId = doctor.Id;
        dao.Save(data);
    }

    public void Prescribe(Guid patientId, Prescription prescription)
    {
        var record = ActiveRecord(patientId);
        Check(record.AttendingDoctorId != null, "Сначала закрепите лечащего врача.");
        prescription.EnsureValid();
        record.Prescriptions.Add(prescription);
        dao.Save(data);
    }

    public void Execute(Guid patientId, Prescription prescription, Staff performer, string result)
    {
        var record = ActiveRecord(patientId);
        Check(prescription != null, "Выберите назначение.");
        Check(!prescription.IsCompleted(), "Назначение уже выполнено полностью.");
        Check(performer != null && prescription.CanBePerformedBy(performer),
            "Медикаменты выполняет медсестра, остальное — врач.");
        prescription.DoneCount++;
        record.Executions.Add(new Execution
        {
            Date = DateTime.Now, Prescription = prescription.Describe(),
            Performer = performer.FullName, Result = result
        });
        dao.Save(data);
    }

    public void Discharge(Guid patientId)
    {
        var record = ActiveRecord(patientId);
        Check(record.AttendingDoctorId != null, "Лечащий врач не закреплён.");
        Check(record.Prescriptions.All(p => p.IsCompleted()), "Есть невыполненные назначения.");
        record.DischargedAt = DateTime.Now;
        dao.Save(data);
    }

    public string RecordText(Guid patientId)
    {
        var r = GetPatient(patientId).Record;
        var text = new StringBuilder()
            .AppendLine($"Отделение: {DepartmentName(r.DepartmentId)}")
            .AppendLine($"Дежурный врач: {StaffName(r.DutyDoctorId)}")
            .AppendLine($"Лечащий врач: {StaffName(r.AttendingDoctorId)}")
            .AppendLine($"Диагноз при поступлении: {r.Diagnosis}")
            .AppendLine($"Первичный осмотр: {r.ExamNotes}")
            .AppendLine("Выполненные назначения:");
        foreach (var e in r.Executions) text.AppendLine("  " + e);
        return text.ToString();
    }

    public string Epicrisis(Guid patientId)
    {
        var p = GetPatient(patientId);
        var r = p.Record;
        Check(r.DischargedAt != null, "Пациент ещё не выписан.");
        return "ВЫПИСНОЙ ЭПИКРИЗ" + Environment.NewLine +
               $"Пациент: {p.FullName}, дата рождения {p.BirthDate:dd.MM.yyyy}" + Environment.NewLine +
               $"Адрес: {p.Address}" + Environment.NewLine +
               $"Период пребывания: {r.AdmittedAt:dd.MM.yyyy} – {r.DischargedAt:dd.MM.yyyy}" +
               Environment.NewLine + RecordText(patientId);
    }

    private MedicalRecord ActiveRecord(Guid patientId)
    {
        var record = GetPatient(patientId).Record;
        Check(record.DischargedAt == null, "Пациент уже выписан.");
        return record;
    }

    private static void Check(bool condition, string error)
    {
        if (!condition) throw new InvalidOperationException(error);
    }
}
