using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace RegEx.Fluent.Builder;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class NamedRegexRepository : INamedRegexRepository
{
    private readonly ConcurrentDictionary<string, Regex> _regexes = new ConcurrentDictionary<string, Regex>();

    public void Register(string name, RegexBuilder builder, bool compile = false)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or whitespace", nameof(name));

        // Build the regex pattern and get the options from the builder.
        var pattern = builder.Build();
        var options = builder.Options;
        if (compile) options |= RegexOptions.Compiled;

        var regex = new Regex(pattern, options);
        if (!_regexes.TryAdd(name, regex))
            throw new InvalidOperationException($"A regex with the name '{name}' is already registered.");
    }

    public Regex Get(string name)
    {
        if (_regexes.TryGetValue(name, out var regex))
            return regex;
        throw new KeyNotFoundException($"No regex registered with the name '{name}'.");
    }

    public bool TryGet(string name, out Regex regex)
    {
        return _regexes.TryGetValue(name, out regex);
    }
}
