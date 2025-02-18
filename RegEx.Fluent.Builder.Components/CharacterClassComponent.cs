namespace RegEx.Fluent.Builder.Components;

public class CharacterClassComponent : IRegexComponent
{
    private readonly string _characters;
    private readonly bool _negate;
    public CharacterClassComponent(string characters, bool negate = false)
    {
        _characters = characters;
        _negate = negate;
    }
    public string Render() => _negate ? $"[^{_characters}]" : $"[{_characters}]";
}