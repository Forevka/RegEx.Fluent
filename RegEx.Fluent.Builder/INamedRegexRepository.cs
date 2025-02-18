using System.Text.RegularExpressions;

namespace RegEx.Fluent.Builder;

public interface INamedRegexRepository
{
    /// <summary>
    /// Registers a new regex under the specified name.
    /// </summary>
    /// <param name="name">A unique name for the regex.</param>
    /// <param name="builder">The RegexBuilder to use to build the regex.</param>
    /// <param name="compile">
    /// If true, the regex is compiled using RegexOptions.Compiled.
    /// </param>
    void Register(string name, RegexBuilder builder, bool compile = false);

    /// <summary>
    /// Retrieves the regex registered under the specified name.
    /// Throws if the name does not exist.
    /// </summary>
    Regex Get(string name);

    /// <summary>
    /// Attempts to retrieve the regex with the given name.
    /// </summary>
    bool TryGet(string name, out Regex regex);
}