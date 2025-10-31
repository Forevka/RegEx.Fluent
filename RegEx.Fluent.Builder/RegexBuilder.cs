using RegEx.Fluent.Builder.Components;
using System.Text;
using System.Text.RegularExpressions;

namespace RegEx.Fluent.Builder;

public class RegexBuilder
{
    private readonly List<IRegexComponent> _components = new();

    // Factory method for a new builder.
    public static RegexBuilder Create() => new RegexBuilder();

    private static readonly INamedRegexRepository _repository = new NamedRegexRepository();

    public RegexBuilder StartAnchor()
    {
        _components.Add(new AnchorComponent(true));
        return this;
    }

    public RegexBuilder EndAnchor()
    {
        _components.Add(new AnchorComponent(false));
        return this;
    }

    public RegexBuilder Literal(string literal)
    {
        _components.Add(new LiteralComponent(literal));
        return this;
    }

    public RegexBuilder AppendRaw(string pattern)
    {
        if (pattern is null)
            throw new ArgumentNullException(nameof(pattern));
        _components.Add(new PatternComponent(pattern));
        return this;
    }

    private RegexBuilder AppendToken(string pattern)
    {
        if (string.IsNullOrEmpty(pattern))
            throw new ArgumentException("Pattern token cannot be null or empty.", nameof(pattern));
        _components.Add(new PatternComponent(pattern));
        return this;
    }

    public RegexBuilder CharacterClass(string characters)
    {
        _components.Add(new CharacterClassComponent(characters));
        return this;
    }

    public RegexBuilder NotCharacterClass(string characters)
    {
        _components.Add(new CharacterClassComponent(characters, negate: true));
        return this;
    }

    public RegexBuilder AnyCharacter()
    {
        return AppendToken(".");
    }

    public RegexBuilder Digit()
    {
        return AppendToken("\\d");
    }

    public RegexBuilder NonDigit()
    {
        return AppendToken("\\D");
    }

    public RegexBuilder WordChar()
    {
        return AppendToken("\\w");
    }

    public RegexBuilder NonWordChar()
    {
        return AppendToken("\\W");
    }

    public RegexBuilder Whitespace()
    {
        return AppendToken("\\s");
    }

    public RegexBuilder NonWhitespace()
    {
        return AppendToken("\\S");
    }

    public RegexBuilder WordBoundary()
    {
        return AppendToken("\\b");
    }

    public RegexBuilder NonWordBoundary()
    {
        return AppendToken("\\B");
    }

    public RegexBuilder AtLeast(int min)
    {
        _components.Add(new QuantifierComponent("{" + min + ",}"));
        return this;
    }

    public RegexBuilder OneOrMore()
    {
        _components.Add(new QuantifierComponent("+"));
        return this;
    }

    public RegexBuilder ZeroOrMore()
    {
        _components.Add(new QuantifierComponent("*"));
        return this;
    }

    public RegexBuilder Optional()
    {
        _components.Add(new QuantifierComponent("?"));
        return this;
    }

    public RegexBuilder Exactly(int count)
    {
        _components.Add(new QuantifierComponent("{" + count + "}"));
        return this;
    }

    public RegexBuilder Between(int min, int max)
    {
        return Repeat(min, max);
    }

    public RegexBuilder Repeat(int min, int? max = null, bool lazy = false)
    {
        if (min < 0)
            throw new ArgumentOutOfRangeException(nameof(min), "Minimum repetitions must be zero or greater.");
        if (max.HasValue && max.Value < min)
            throw new ArgumentOutOfRangeException(nameof(max), "Maximum repetitions must be greater than or equal to minimum.");

        string quantifier;
        if (!max.HasValue)
        {
            quantifier = min switch
            {
                0 => "*",
                1 => "+",
                _ => $"{{{min},}}"
            };
        }
        else if (max.Value == min)
        {
            quantifier = $"{{{min}}}";
        }
        else if (min == 0 && max.Value == 1)
        {
            quantifier = "?";
        }
        else
        {
            quantifier = $"{{{min},{max.Value}}}";
        }

        if (lazy)
            quantifier += "?";

        _components.Add(new QuantifierComponent(quantifier));
        return this;
    }

    // Shorthand methods for common lookahead patterns.
    public RegexBuilder HasDigit()
    {
        // Lookahead for at least one digit: (?=.*\d)
        _components.Add(new LookaheadComponent(new PatternComponent(".*\\d")));
        return this;
    }

    public RegexBuilder HasLetter()
    {
        // Lookahead for at least one letter: (?=.*[a-zA-Z])
        _components.Add(new LookaheadComponent(new PatternComponent(".*[a-zA-Z]")));
        return this;
    }

    public RegexBuilder HasSpecialChar()
    {
        // Lookahead for at least one special character: (?=.*[!@#$%^&*])
        _components.Add(new LookaheadComponent(new PatternComponent(".*[!@#$%^&*]")));
        return this;
    }

    // Lookaround methods accepting a nested builder via an Action.
    public RegexBuilder PositiveLookahead(Action<RegexBuilder> buildAction)
    {
        var nestedPattern = BuildNested(buildAction);
        _components.Add(new LookaheadComponent(new PatternComponent(nestedPattern), isNegative: false));
        return this;
    }

    public RegexBuilder NegativeLookahead(Action<RegexBuilder> buildAction)
    {
        var nestedPattern = BuildNested(buildAction);
        _components.Add(new LookaheadComponent(new PatternComponent(nestedPattern), isNegative: true));
        return this;
    }

    public RegexBuilder PositiveLookbehind(Action<RegexBuilder> buildAction)
    {
        var nestedPattern = BuildNested(buildAction);
        _components.Add(new LookbehindComponent(new PatternComponent(nestedPattern), isNegative: false));
        return this;
    }

    public RegexBuilder NegativeLookbehind(Action<RegexBuilder> buildAction)
    {
        var nestedPattern = BuildNested(buildAction);
        _components.Add(new LookbehindComponent(new PatternComponent(nestedPattern), isNegative: true));
        return this;
    }

    // Grouping support.
    public RegexBuilder BeginGroup(bool capturing = true)
    {
        _components.Add(new GroupStartComponent(capturing));
        return this;
    }

    public RegexBuilder EndGroup()
    {
        _components.Add(new GroupEndComponent());
        return this;
    }

    public RegexBuilder Or()
    {
        _components.Add(new AlternationComponent());
        return this;
    }

    // Build nested patterns for lookarounds.
    private string BuildNested(Action<RegexBuilder> buildAction)
    {
        var nestedBuilder = new RegexBuilder();
        buildAction(nestedBuilder);
        return nestedBuilder.Build();
    }


    private RegexOptions _options = RegexOptions.None;

    // Named capturing group:
    public RegexBuilder BeginNamedGroup(string groupName) { _components.Add(new NamedGroupStartComponent(groupName)); return this; }

    // Composite patterns – compose a set of components as a single unit:
    public RegexBuilder Compose(Action<RegexBuilder> compositeAction)
    {
        var subBuilder = new RegexBuilder();
        compositeAction(subBuilder);
        // Add the composite as a single component.
        _components.Add(new CompositeComponent(subBuilder._components));
        return this;
    }


    public RegexBuilder WithOptions(RegexOptions options) { _options = options; return this; }

    public RegexBuilder IgnoreCase() { _options |= RegexOptions.IgnoreCase; return this; }

    public RegexBuilder Multiline() { _options |= RegexOptions.Multiline; return this; }

    // (Additional option methods can be added similarly.)

    public RegexOptions Options => _options;


    /// <summary>
    /// Validates the regex components. For example, checks that groups are balanced.
    /// </summary>
    private void Validate()
    {
        int balance = 0;
        foreach (var comp in _components)
        {
            if (comp is ICompositeComponent composite)
            {
                balance += composite.Balance();
            }
            else if (comp is GroupStartComponent || comp is NamedGroupStartComponent)
            {
                balance++;
            }
            else if (comp is GroupEndComponent)
            {
                balance--;
            }
            if (balance < 0)
                throw new InvalidOperationException("Extra closing group detected in regex.");
        }
        if (balance != 0)
            throw new InvalidOperationException("Unbalanced groups detected in regex.");
    }

    /// <summary>
    /// Builds and returns the regex pattern as a string after validation.
    /// </summary>
    public string Build()
    {
        Validate();
        var sb = new StringBuilder();
        foreach (var comp in _components)
            sb.Append(comp.Render());
        return sb.ToString();
    }

    /// <summary>
    /// Returns a Regex instance built from the pattern and using the configured options.
    /// </summary>
    public Regex ToRegex() => new Regex(Build(), _options);

    /// <summary>
    /// Builds the regex, registers it under the given name, and returns the pattern.
    /// Throws if the name is already used.
    /// </summary>
    public string Build(string name)
    {
        string pattern = Build();
        _repository.Register(name, this);
        return pattern;
    }

    /// <summary>
    /// Returns the pattern for a named regex if it exists;
    /// otherwise, builds, registers, and returns the new pattern.
    /// </summary>
    public string BuildOrGet(string name)
    {
        if (_repository.TryGet(name, out Regex cached))
            return cached.ToString();
        try { _repository.Register(name, this); } catch (InvalidOperationException) { }
        return _repository.Get(name).ToString();
    }

    /// <summary>
    /// Builds the regex, registers it under the given name, and returns a Regex instance.
    /// Throws if the name is already used.
    /// </summary>
    public Regex ToRegex(string name, bool compile = false)
    {
        string pattern = Build();
        _repository.Register(name, this, compile);
        return _repository.Get(name);
    }

    /// <summary>
    /// Returns a cached Regex if it exists under the given name;
    /// otherwise, builds, registers, and returns the new Regex.
    /// </summary>
    public Regex ToRegexOrGet(string name, bool compile = false)
    {
        if (_repository.TryGet(name, out Regex cached))
            return cached;
        try { _repository.Register(name, this, compile); } catch (InvalidOperationException) { }
        return _repository.Get(name);
    }
}