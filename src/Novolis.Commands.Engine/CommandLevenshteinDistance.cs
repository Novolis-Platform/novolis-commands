namespace Novolis.Commands.Engine;

internal static class CommandLevenshteinDistance
{
    public static int Compute(string a, string b)
    {
        if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase))
            return 0;

        var m = a.Length;
        var n = b.Length;
        if (m == 0)
            return n;
        if (n == 0)
            return m;

        var d = new int[m + 1, n + 1];
        InitializeRows(d, m, n);
        FillMatrix(a, b, d, m, n);
        return d[m, n];
    }

    static void InitializeRows(int[,] d, int m, int n)
    {
        for (var i = 0; i <= m; i++)
            d[i, 0] = i;
        for (var j = 0; j <= n; j++)
            d[0, j] = j;
    }

    static void FillMatrix(string a, string b, int[,] d, int m, int n)
    {
        for (var i = 1; i <= m; i++)
        {
            for (var j = 1; j <= n; j++)
                UpdateCell(a, b, d, i, j);
        }
    }

    static void UpdateCell(string a, string b, int[,] d, int i, int j)
    {
        var cost = char.ToLowerInvariant(a[i - 1]) == char.ToLowerInvariant(b[j - 1]) ? 0 : 1;
        d[i, j] = Math.Min(
            Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
            d[i - 1, j - 1] + cost);
    }
}