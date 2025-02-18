namespace RegEx.Fluent.Builder.Components;

public class NamedGroupStartComponent : IRegexComponent
{
    private readonly string _groupName;

    public NamedGroupStartComponent(string groupName)
    {
        if (string.IsNullOrWhiteSpace(groupName))
            throw new ArgumentException("Group name cannot be null or whitespace.", nameof(groupName));
        // (Optional) Add further validation for valid group names.
        _groupName = groupName;
    }

    public string Render() => $"(?<{_groupName}>";
}