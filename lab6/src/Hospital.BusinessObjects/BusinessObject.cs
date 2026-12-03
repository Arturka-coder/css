namespace Hospital.BusinessObjects;

using Hospital.BusinessObjects.BusinessRules;

public abstract class BusinessObject
{
    private readonly List<BusinessRule> _rules = new();
    private readonly List<string> _errors = new();

    public IReadOnlyList<string> Errors => _errors;

    protected void AddRule(BusinessRule rule) => _rules.Add(rule);

    public bool IsValid()
    {
        _errors.Clear();
        foreach (var rule in _rules)
        {
            if (!rule.Validate(this))
            {
                _errors.Add(rule.Error);
            }
        }
        return _errors.Count == 0;
    }
}
