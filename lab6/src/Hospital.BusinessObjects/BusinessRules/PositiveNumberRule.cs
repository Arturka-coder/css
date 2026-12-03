namespace Hospital.BusinessObjects.BusinessRules;

public sealed class PositiveNumberRule : BusinessRule
{
    public PositiveNumberRule(string property, string error) : base(property, error) { }

    public override bool Validate(BusinessObject businessObject)
    {
        var value = GetPropertyValue(businessObject);
        return value switch
        {
            int i => i > 0,
            double d => d > 0,
            decimal dec => dec > 0,
            _ => false
        };
    }
}
