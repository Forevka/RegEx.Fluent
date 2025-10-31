using RegEx.Fluent.Builder;
using System.Text.RegularExpressions;
using Xunit;

namespace RegEx.Fluent.Builder.Tests;

public class RegexBuilderTests
{
    [Fact]
    public void Build_WithWordBoundaryAndDigitRepeat_ReturnsExpectedPattern()
    {
        string pattern = RegexBuilder.Create()
            .StartAnchor()
            .WordBoundary()
            .Literal("id")
            .WordBoundary()
            .Literal(":")
            .Whitespace().ZeroOrMore()
            .Digit().Repeat(2, 4)
            .EndAnchor()
            .Build();

        Assert.Equal(@"^\bid\b:\s*\d{2,4}$", pattern);
    }

    [Fact]
    public void Repeat_WithLazyQuantifier_AppendsQuestionMark()
    {
        string pattern = RegexBuilder.Create()
            .Literal("a")
            .Repeat(1, 5, lazy: true)
            .Build();

        Assert.Equal("a{1,5}?", pattern);
    }

    [Fact]
    public void Repeat_WithInvalidRange_Throws()
    {
        var builder = RegexBuilder.Create().Literal("a");

        Assert.Throws<ArgumentOutOfRangeException>(() => builder.Repeat(3, 1));
    }

    [Fact]
    public void ToRegexOrGet_WithCompileOption_ReusesCompiledInstance()
    {
        var builder = RegexBuilder.Create().Literal("test");

        Regex compiled = builder.ToRegex("compiled", compile: true);
        Assert.True(compiled.Options.HasFlag(RegexOptions.Compiled));

        Regex cached = builder.ToRegexOrGet("compiled", compile: true);
        Assert.Same(compiled, cached);
    }

    [Fact]
    public void AppendRaw_WithNull_Throws()
    {
        var builder = RegexBuilder.Create();
        Assert.Throws<ArgumentNullException>(() => builder.AppendRaw(null!));
    }
}
