namespace Hospital.Presentation;

using System.IO;
using System.Text;
using System.Windows.Forms;

public sealed partial class RecordForm
{
    private void DischargeAndShowSummary()
    {
        var res = _service.DischargePatient(_patient.Id);
        if (!res.Ok || res.Summary is null)
        {
            MessageBox.Show(res.Message, "Ошибка выписки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        RefreshRecord();
        MessageBox.Show(res.Summary.FormatText(), "Выписной эпикриз", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void SaveDischargeSummaryToFile()
    {
        var rec = _service.GetMedicalRecordByPatient(_patient.Id);
        if (rec?.DischargeSummary is null)
        {
            MessageBox.Show("Сначала выпишите пациента, чтобы сформировался выписной эпикриз.", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Текстовый файл (*.txt)|*.txt",
            FileName = $"Epicrisis_{_patient.FullName.Replace(' ', '_')}.txt"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            File.WriteAllText(dialog.FileName, rec.DischargeSummary.FormatText(), Encoding.UTF8);
            MessageBox.Show("Выписной эпикриз сохранён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
