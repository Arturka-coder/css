namespace Hospital.Presentation;

using Hospital.DataObjects.Repositories;
using Hospital.Services;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var repository = new HospitalRepository("hospital_data.json");
        IHospitalService service = new HospitalService(repository);
        Application.Run(new MainForm(service));
    }
}
