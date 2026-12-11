namespace HospitalApp;

public partial class RecordForm
{
    partial void AddDischarge(FlowLayoutPanel bar)
    {
        bar.Controls.Add(Ui.Button("Выписать / сохранить эпикриз", () =>
        {
            if (service.GetPatient(patientId).Record.DischargedAt == null)
            {
                var answer = MessageBox.Show("Выписать пациента?", "Выписка", MessageBoxButtons.YesNo);
                if (answer != DialogResult.Yes) return;
                service.Discharge(patientId);
                Reload();
            }
            using var dialog = new SaveFileDialog { Filter = "Текстовый файл|*.txt", FileName = "epicrisis.txt" };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                File.WriteAllText(dialog.FileName, service.Epicrisis(patientId));
        }));
    }
}
