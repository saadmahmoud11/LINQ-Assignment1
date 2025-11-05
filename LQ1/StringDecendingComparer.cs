
internal class StringDecendingComparer : IComparer<string>
{
    public int Compare(string? x, string? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return 1;
        if (y is null) return -1;

        return string.Compare(y, x, StringComparison.OrdinalIgnoreCase);
    }
}