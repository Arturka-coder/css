namespace Hospital.BusinessObjects.BusinessRules;

public sealed class RequiredRule : BusinessRule
{
    public RequiredRule(string property, string error) : base(property, error) { }

    public override bool Validate(BusinessObject businessObject)
    {
        var value = GetPropertyValue(businessObject);
        return value is string s && !string.IsNullOrWhiteSpace(s);
    }
}
