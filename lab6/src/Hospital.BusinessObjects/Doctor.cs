namespace Hospital.BusinessObjects;

using Hospital.BusinessObjects.BusinessRules;

public sealed class Doctor : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public bool IsOnDuty { get; set; }

    public Doctor()
    {
        AddRule(new RequiredRule(nameof(FullName), "ФИО врача обязательно."));
        AddRule(new RequiredRule(nameof(Specialization), "Специализация врача обязательна."));
    }
}
