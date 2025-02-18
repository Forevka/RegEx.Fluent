namespace RegEx.Fluent.Builder.Components;

public class GroupStartComponent : IRegexComponent
{
    private readonly bool _capturing;
    public GroupStartComponent(bool capturing = true) => _capturing = capturing;
    public string Render() => _capturing ? "(" : "(?:";
}