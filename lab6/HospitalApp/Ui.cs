namespace HospitalApp;

// Вспомогательные методы построения форм
static class Ui
{
    public static FlowLayoutPanel Row(params Control[] controls)
    {
        var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        row.Controls.AddRange(controls);
        return row;
    }

    public static Label Label(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(3, 7, 3, 0) };

    public static Button Button(string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += (_, _) => Try(action);
        return button;
    }

    public static ComboBox Combo(int width = 220) => new() { Width = width, DropDownStyle = ComboBoxStyle.DropDownList };

    public static void Fill<T>(ComboBox combo, IEnumerable<T> items)
    {
        combo.Items.Clear();
        foreach (var item in items) combo.Items.Add(item);
        if (combo.Items.Count > 0) combo.SelectedIndex = 0;
    }

    public static void Try(Action action)
    {
        try { action(); }
        catch (Exception ex) when (ex is InvalidOperationException or IOException)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
