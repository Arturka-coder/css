namespace Hospital.BusinessObjects;

using Hospital.BusinessObjects.BusinessRules;

public sealed class Patient : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;

    public Patient()
    {
        AddRule(new RequiredRule(nameof(FullName), "ФИО пациента обязательно."));
        AddRule(new RequiredRule(nameof(PolicyNumber), "Номер полиса/документа обязателен."));
    }
}
