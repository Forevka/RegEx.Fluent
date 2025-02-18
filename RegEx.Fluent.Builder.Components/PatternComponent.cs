namespace RegEx.Fluent.Builder.Components;

public class PatternComponent : IRegexComponent
{
    private readonly string _pattern;
    public PatternComponent(string pattern) => _pattern = pattern;
    public string Render() => _pattern;
}