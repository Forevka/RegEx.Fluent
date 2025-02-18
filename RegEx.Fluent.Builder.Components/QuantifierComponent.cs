namespace RegEx.Fluent.Builder.Components;

public class QuantifierComponent : IRegexComponent
{
    private readonly string _quantifier;
    public QuantifierComponent(string quantifier) => _quantifier = quantifier;
    public string Render() => _quantifier;
}