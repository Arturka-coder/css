namespace Hospital.BusinessObjects.BusinessRules;

public abstract class BusinessRule
{
    public string Property { get; set; }
    public string Error { get; set; }

    protected BusinessRule(string property, string error)
    {
        Property = property;
        Error = error;
    }

    public abstract bool Validate(BusinessObject businessObject);

    protected object? GetPropertyValue(BusinessObject businessObject)
    {
        var prop = businessObject.GetType().GetProperty(Property);
        return prop?.GetValue(businessObject);
    }
}
