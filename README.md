# RegEx.Fluent

RegEx.Fluent provides a fluent API for building regular expressions in .NET without the need to manually craft cryptic pattern strings. The solution is split into three projects:

- `RegEx.Fluent.Builder.Components` – low-level building blocks that render discrete pieces of a regex.
- `RegEx.Fluent.Builder` – the fluent facade that composes components into full expressions and caches named `Regex` instances.
- `RegEx.Fluent` – a console sample that demonstrates how to assemble practical expressions with the builder.

## Getting started

```bash
# Restore packages and run the sample program
dotnet run --project RegEx.Fluent

# Execute the test suite
dotnet test
```

## Fluent builder highlights

The `RegexBuilder` class lets you chain together anchors, literals, quantifiers, lookarounds, and other constructs. Recent additions include helpers for common shorthand tokens and a flexible `Repeat` method for advanced quantifier scenarios.

```csharp
using RegEx.Fluent.Builder;

Regex passwordRegex = RegexBuilder.Create()
    .StartAnchor()
    .HasDigit()
    .HasLetter()
    .HasSpecialChar()
    .AnyCharacter().Repeat(8, 64)
    .EndAnchor()
    .ToRegex();

bool isSecure = passwordRegex.IsMatch("Sup3r$ecret");
```

Additional helpers such as `Digit()`, `Whitespace()`, `WordBoundary()`, and `Repeat(min, max, lazy)` keep the fluent chain expressive while still producing optimized regex strings.

## Sample scenarios

The console project contains three runnable examples:

1. **Password policy** – demonstrates layering positive lookaheads with a trailing length constraint.
2. **Structured log parsing** – captures timestamp, level, and message fields with named groups.
3. **Whole word search** – shows how word-boundary helpers simplify tokenized matching.

Run `dotnet run --project RegEx.Fluent` to see the formatted output for each scenario.

## Testing

The `RegEx.Fluent.Builder.Tests` project uses xUnit to validate pattern rendering, quantifier edge cases, repository caching, and guard clauses. Use `dotnet test` to run the suite locally or in CI.
