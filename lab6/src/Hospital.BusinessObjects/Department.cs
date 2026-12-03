namespace Hospital.BusinessObjects;

using Hospital.BusinessObjects.BusinessRules;

public sealed class Department : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;

    public Department()
    {
        AddRule(new RequiredRule(nameof(Name), "Название отделения обязательно."));
    }

    public Department(string name) : this()
    {
        Name = name;
    }
}
