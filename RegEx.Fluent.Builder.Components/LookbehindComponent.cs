namespace RegEx.Fluent.Builder.Components;

public class LookbehindComponent : IRegexComponent
{
    private readonly IRegexComponent _inner;
    private readonly bool _isNegative;
    public LookbehindComponent(IRegexComponent inner, bool isNegative = false)
    {
        _inner = inner;
        _isNegative = isNegative;
    }
    public string Render() => _isNegative ? $"(?<!{_inner.Render()})" : $"(?<={_inner.Render()})";
}