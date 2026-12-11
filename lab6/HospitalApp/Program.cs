using Services;
namespace HospitalApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var service = new HospitalService(Path.Combine(AppContext.BaseDirectory, "hospital.xml"));
        Application.Run(new MainForm(service));
    }
}
