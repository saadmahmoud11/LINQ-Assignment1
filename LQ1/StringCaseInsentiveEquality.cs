
using System.Diagnostics.CodeAnalysis;

public class StringCaseInsentiveEquality : IEqualityComparer<string>
{
    public bool Equals(string? x, string? y)
    {
        return string.Equals(x,y,StringComparison.OrdinalIgnoreCase);
    }

    public int GetHashCode([DisallowNull] string obj)
    {
        return String.GetHashCode(obj,StringComparison.OrdinalIgnoreCase);
    }
}