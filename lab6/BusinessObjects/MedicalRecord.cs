namespace BusinessObjects;

// Электронная медицинская карта
public class MedicalRecord : BusinessObject
{
    public string Diagnosis { get; set; }
    public string ExamNotes { get; set; }
    public DateTime AdmittedAt { get; set; }
    public DateTime? DischargedAt { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid DutyDoctorId { get; set; }
    public Guid? AttendingDoctorId { get; set; }
    public List<Prescription> Prescriptions { get; set; } = new();
    public List<Execution> Executions { get; set; } = new();

    public MedicalRecord() => AddRule(new RequiredRule(nameof(Diagnosis), "Укажите диагноз."));
}

// Запись о выполненном назначении
public class Execution
{
    public DateTime Date { get; set; }
    public string Prescription { get; set; }
    public string Performer { get; set; }
    public string Result { get; set; }
    public override string ToString() =>
        $"{Date:dd.MM.yyyy HH:mm} — {Prescription}; выполнил(а): {Performer}" +
        (string.IsNullOrWhiteSpace(Result) ? "" : $"; результат: {Result}");
}
