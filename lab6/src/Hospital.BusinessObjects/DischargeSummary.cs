namespace Hospital.BusinessObjects;

public sealed class DischargeSummary
{
    public Guid PatientId { get; set; }
    public string PatientFullName { get; set; } = string.Empty;
    public DateTime AdmissionDate { get; set; }
    public DateTime DischargeDate { get; set; }
    public string AdmissionDiagnosis { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string AttendingDoctorName { get; set; } = string.Empty;
    public List<string> CompletedAppointments { get; set; } = new();

    public string FormatText()
    {
        var lines = new List<string>
        {
            "=== ВЫПИСНОЙ ЭПИКРИЗ ===",
            $"Пациент: {PatientFullName}",
            $"Отделение: {DepartmentName} | Лечащий врач: {AttendingDoctorName}",
            $"Период пребывания: {AdmissionDate:yyyy-MM-dd} — {DischargeDate:yyyy-MM-dd}",
            $"Диагноз при поступлении: {AdmissionDiagnosis}",
            "Выполненные назначения:"
        };

        if (CompletedAppointments.Count == 0)
        {
            lines.Add("  - Нет выполненных назначений");
        }
        else
        {
            foreach (var item in CompletedAppointments)
            {
                lines.Add($"  - {item}");
            }
        }

        return string.Join(Environment.NewLine, lines);
    }
}
