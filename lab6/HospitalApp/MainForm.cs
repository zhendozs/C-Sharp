using BusinessObjects;
using Services;
namespace HospitalApp;

public partial class MainForm : Form
{
    private readonly HospitalService service;
    private readonly ListBox patients = new() { Width = 640, Height = 220 };

    public MainForm(HospitalService service)
    {
        this.service = service;
        Text = "Больница — приёмное отделение";
        ClientSize = new Size(680, 560);

        var name = new TextBox { Width = 300 };
        var birth = new DateTimePicker { Format = DateTimePickerFormat.Short };
        var address = new TextBox { Width = 300 };
        var diagnosis = new TextBox { Width = 300 };
        var notes = new TextBox { Width = 500, Height = 60, Multiline = true };
        var department = Ui.Combo();
        var duty = Ui.Combo();
        Ui.Fill(department, service.Departments);
        Ui.Fill(duty, service.DutyDoctors());

        var admit = Ui.Button("Госпитализировать", () =>
        {
            var patient = new Patient { FullName = name.Text.Trim(), BirthDate = birth.Value.Date, Address = address.Text.Trim() };
            service.Admit(patient, diagnosis.Text.Trim(), notes.Text.Trim(),
                department.SelectedItem as Department, duty.SelectedItem as Doctor);
            name.Clear(); address.Clear(); diagnosis.Clear(); notes.Clear();
            RefreshPatients();
        });
        var open = Ui.Button("Открыть ЭМК", Open);
        patients.DoubleClick += (_, _) => Ui.Try(Open);

        var panel = new FlowLayoutPanel
        { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(10) };
        panel.Controls.AddRange(new Control[]
        {
            Ui.Row(Ui.Label("ФИО"), name),
            Ui.Row(Ui.Label("Дата рождения"), birth),
            Ui.Row(Ui.Label("Адрес"), address),
            Ui.Row(Ui.Label("Диагноз"), diagnosis),
            Ui.Label("Результаты первичного осмотра"), notes,
            Ui.Row(Ui.Label("Дежурный врач"), duty),
            Ui.Row(Ui.Label("Отделение"), department),
            admit, Ui.Label("Пациенты"), patients, open
        });
        Controls.Add(panel);
        RefreshPatients();
    }

    private void Open()
    {
        if (patients.SelectedItem is not Patient p) return;
        OpenRecord(p.Id);
        RefreshPatients();
    }

    // Реализуется вместе с формой ЭМК
    partial void OpenRecord(Guid patientId);

    private void RefreshPatients()
    {
        patients.Items.Clear();
        patients.Items.AddRange(service.Patients.ToArray<object>());
    }
}
