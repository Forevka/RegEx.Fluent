namespace RegEx.Fluent.Builder.Components;

public class AnchorComponent : IRegexComponent
{
    private readonly bool _isStart;
    public AnchorComponent(bool isStart) => _isStart = isStart;
    public string Render() => _isStart ? "^" : "$";
}