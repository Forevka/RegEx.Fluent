using System.Text.RegularExpressions;

namespace RegEx.Fluent.Builder.Components;

public class LiteralComponent : IRegexComponent
{
    private readonly string _literal;
    public LiteralComponent(string literal)
    { 
        // Regex.Escape does not escape '-' by default, so we force it.
        _literal = Regex.Escape(literal).Replace("-", "\\-");
    }

    public string Render() => _literal;
}