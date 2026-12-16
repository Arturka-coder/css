namespace Airline.WinForms;

using System;
using System.IO;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowFatalError(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex) ShowFatalError(ex);
        };

        try
        {
            ApplicationConfiguration.Initialize();
            var dataFile = Path.Combine(AppContext.BaseDirectory, "aircrafts.txt");
            if (!File.Exists(dataFile) && File.Exists("aircrafts.txt"))
            {
                File.Copy("aircrafts.txt", dataFile, overwrite: true);
            }

            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            ShowFatalError(ex);
        }
    }

    private static void ShowFatalError(Exception ex)
    {
        var details = ex.ToString();
        Console.Error.WriteLine(details);
        MessageBox.Show(details, "Ошибка запуска Airline.WinForms", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
