namespace Hospital.BusinessObjects;

using Hospital.BusinessObjects.BusinessRules;

public sealed class Nurse : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;

    public Nurse()
    {
        AddRule(new RequiredRule(nameof(FullName), "ФИО медсестры обязательно."));
    }
}
