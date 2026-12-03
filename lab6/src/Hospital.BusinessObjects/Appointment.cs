namespace Hospital.BusinessObjects;

using Hospital.BusinessObjects.BusinessRules;

public sealed class Appointment : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public AppointmentCategory Category { get; set; }
    public MedicationKind MedicationKind { get; set; } = MedicationKind.None;
    public string Title { get; set; } = string.Empty;

    // Для инъекций — количество
    public int? InjectionCount { get; set; }

    // Для таблеток — дозировка и количество дней приёма
    public string? Dosage { get; set; }
    public int? DaysCount { get; set; }

    public bool IsCompleted { get; set; }
    public string? ExecutedBy { get; set; }
    public DateTime? ExecutedAt { get; set; }

    public Appointment()
    {
        AddRule(new RequiredRule(nameof(Title), "Наименование назначения обязательно."));
    }

    public bool ValidateDetails(out string error)
    {
        error = string.Empty;
        if (!IsValid())
        {
            error = string.Join("; ", Errors);
            return false;
        }

        if (Category == AppointmentCategory.Medication)
        {
            if (MedicationKind == MedicationKind.Injection)
            {
                if (InjectionCount is null or <= 0)
                {
                    error = "Для инъекций необходимо указать положительное количество.";
                    return false;
                }
            }
            else if (MedicationKind == MedicationKind.Tablets)
            {
                if (string.IsNullOrWhiteSpace(Dosage) || DaysCount is null or <= 0)
                {
                    error = "Для таблеток необходимо указать дозировку и количество дней приёма.";
                    return false;
                }
            }
            else
            {
                error = "Для медикаментозного назначения выберите тип: инъекции или таблетки.";
                return false;
            }
        }

        return true;
    }

    public string Describe()
    {
        var baseInfo = Category switch
        {
            AppointmentCategory.Medication when MedicationKind == MedicationKind.Injection =>
                $"[Медикаментозное / Инъекции] {Title}, кол-во: {InjectionCount}",
            AppointmentCategory.Medication when MedicationKind == MedicationKind.Tablets =>
                $"[Медикаментозное / Таблетки] {Title}, дозировка: {Dosage}, дней: {DaysCount}",
            AppointmentCategory.Diagnostic =>
                $"[Диагностическое] {Title}",
            AppointmentCategory.Preventive =>
                $"[Профилактическое] {Title}",
            _ => Title
        };

        return IsCompleted
            ? $"{baseInfo} -> ВЫПОЛНЕНО ({ExecutedBy}, {ExecutedAt:yyyy-MM-dd HH:mm})"
            : $"{baseInfo} -> Ожидает выполнения";
    }
}
