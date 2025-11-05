namespace LQ1;

public static class ListExtensions
{
    private static readonly Random _random = new();
    public static List<T> Shuffle<T>(this List<T> list)
    {
        if (list == null)
            return [];
        for (int i = list.Count -1; i >= 0; i--)
        {
            int j = _random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }
}
