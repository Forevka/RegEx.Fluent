using RegEx.Fluent.Builder;
using System.Text.RegularExpressions;

namespace RegEx.Fluent;

internal class Program
{
    private static void Main(string[] args)
    {
        ShowPasswordPolicyExample();
        Console.WriteLine();
        ShowStructuredLogExample();
        Console.WriteLine();
        ShowWholeWordSearchExample();
    }

    private static void ShowPasswordPolicyExample()
    {
        var passwordBuilder = RegexBuilder.Create()
            .StartAnchor()
            .HasDigit()
            .HasLetter()
            .HasSpecialChar()
            .AnyCharacter().Repeat(8, 64)
            .EndAnchor();

        Regex passwordRegex = passwordBuilder.ToRegex("password-policy");
        var samples = new[] { "Password1!", "letmein", "Pass123", "Sup3r$ecret" };

        Console.WriteLine("Password policy (8-64 chars, digits, letters & specials):");
        foreach (var sample in samples)
        {
            Console.WriteLine($"  {sample,-15} => {(passwordRegex.IsMatch(sample) ? "valid" : "invalid")}");
        }
    }

    private static void ShowStructuredLogExample()
    {
        var logBuilder = RegexBuilder.Create()
            .StartAnchor()
            .Literal("[")
            .BeginNamedGroup("timestamp")
            .Digit().Repeat(4, 4).Literal("-")
            .Digit().Repeat(2, 2).Literal("-")
            .Digit().Repeat(2, 2).Literal(" ")
            .Digit().Repeat(2, 2).Literal(":")
            .Digit().Repeat(2, 2).Literal(":")
            .Digit().Repeat(2, 2)
            .EndGroup()
            .Literal("] ")
            .BeginNamedGroup("level")
            .WordChar().OneOrMore()
            .EndGroup()
            .Literal(": ")
            .BeginNamedGroup("message")
            .AnyCharacter().ZeroOrMore()
            .EndGroup()
            .EndAnchor();

        Regex logRegex = logBuilder.ToRegex("structured-log");
        var logLine = "[2024-04-01 09:27:30] INFO: User login succeeded";

        Console.WriteLine("Structured log parsing:");
        var match = logRegex.Match(logLine);
        if (match.Success)
        {
            Console.WriteLine($"  Timestamp : {match.Groups["timestamp"].Value}");
            Console.WriteLine($"  Level     : {match.Groups["level"].Value}");
            Console.WriteLine($"  Message   : {match.Groups["message"].Value}");
        }
    }

    private static void ShowWholeWordSearchExample()
    {
        var wholeWordBuilder = RegexBuilder.Create()
            .StartAnchor()
            .WordBoundary()
            .Literal("fluent")
            .WordBoundary()
            .EndAnchor();

        const string text = "Fluent interfaces make regex construction fluent and readable.";
        Regex regex = wholeWordBuilder.IgnoreCase().ToRegex();

        Console.WriteLine("Whole word search for 'fluent':");
        foreach (Match match in regex.Matches(text))
        {
            Console.WriteLine($"  Found '{match.Value}' at index {match.Index}");
        }
    }
}
