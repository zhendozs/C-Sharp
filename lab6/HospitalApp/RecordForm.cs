using BusinessObjects;
using Services;
namespace HospitalApp;

public partial class RecordForm : Form
{
    private readonly HospitalService service;
    private readonly Guid patientId;
    private readonly ListBox prescriptions = new() { Width = 700, Height = 120 };
    private readonly ComboBox performer = Ui.Combo();
    private readonly TextBox record = new()
    { Width = 700, Height = 220, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };

    public RecordForm(HospitalService service, Guid patientId)
    {
        this.service = service;
        this.patientId = patientId;
        var patient = service.GetPatient(patientId);
        Text = $"ЭМК — {patient.FullName}";
        ClientSize = new Size(740, 640);
        StartPosition = FormStartPosition.CenterParent;

        var doctor = Ui.Combo();
        Ui.Fill(doctor, service.DoctorsOf(patient.Record.DepartmentId));
        var assign = Ui.Button("Закрепить", () =>
        {
            service.AssignDoctor(patientId, doctor.SelectedItem as Doctor);
            Reload();
        });

        var type = Ui.Combo(140);
        Ui.Fill(type, new[] { "Инъекции", "Таблетки", "Диагностика", "Профилактика" });
        var name = new TextBox { Width = 200 };
        var number = new NumericUpDown { Minimum = 1, Maximum = 365, Width = 60 };
        var dosage = new TextBox { Width = 100 };
        void Toggle()
        {
            number.Enabled = type.SelectedIndex <= 1;
            dosage.Enabled = type.SelectedIndex == 1;
        }
        type.SelectedIndexChanged += (_, _) => Toggle();
        Toggle();

        var add = Ui.Button("Назначить", () =>
        {
            Prescription p = type.SelectedIndex switch
            {
                0 => new Injection { Count = (int)number.Value },
                1 => new Pills { Days = (int)number.Value, Dosage = dosage.Text.Trim() },
                2 => new Diagnostic(),
                _ => new Prophylactic()
            };
            p.Name = name.Text.Trim();
            service.Prescribe(patientId, p);
            name.Clear(); dosage.Clear();
            Reload();
        });

        var result = new TextBox { Width = 220 };
        prescriptions.SelectedIndexChanged += (_, _) =>
        {
            if (prescriptions.SelectedItem is Prescription p) Ui.Fill(performer, service.PerformersFor(p));
        };
        var execute = Ui.Button("Выполнить", () =>
        {
            service.Execute(patientId, prescriptions.SelectedItem as Prescription,
                performer.SelectedItem as Staff, result.Text.Trim());
            result.Clear();
            Reload();
        });

        var bar = new FlowLayoutPanel { AutoSize = true };
        AddDischarge(bar);

        var panel = new FlowLayoutPanel
        { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(10) };
        panel.Controls.AddRange(new Control[]
        {
            Ui.Row(Ui.Label("Лечащий врач"), doctor, assign),
            Ui.Row(type, Ui.Label("Название"), name),
            Ui.Row(Ui.Label("Кол-во / дней"), number, Ui.Label("Дозировка"), dosage, add),
            prescriptions,
            Ui.Row(Ui.Label("Исполнитель"), performer, Ui.Label("Результат"), result),
            execute, record, bar
        });
        Controls.Add(panel);
        Reload();
    }

    // Реализуется в части с выпиской
    partial void AddDischarge(FlowLayoutPanel bar);

    private void Reload()
    {
        prescriptions.Items.Clear();
        prescriptions.Items.AddRange(service.GetPatient(patientId).Record.Prescriptions.ToArray<object>());
        performer.Items.Clear();
        record.Text = service.RecordText(patientId);
    }
}

public partial class MainForm
{
    partial void OpenRecord(Guid patientId)
    {
        using var form = new RecordForm(service, patientId);
        form.ShowDialog(this);
    }
}
