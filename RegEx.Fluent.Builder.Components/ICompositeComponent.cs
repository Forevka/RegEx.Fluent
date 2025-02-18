namespace RegEx.Fluent.Builder.Components;

public interface ICompositeComponent : IRegexComponent
{
    /// <summary>
    /// Returns the net group balance (i.e. number of group-starts minus group-ends)
    /// for all nested components.
    /// </summary>
    int Balance();
}