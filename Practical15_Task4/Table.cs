namespace Practical15_Task4;

// Нәтижелерді деректер қорының кестесі сияқты жиектермен шығару
public static class Table
{
    public static void Print(string title, string[] headers, IEnumerable<object[]> rows, string footer = null)
    {
        var data = rows.Select(r => r.Select(c => c?.ToString() ?? "").ToArray()).ToList();

        // Әр бағанның енін ең ұзын мәтін бойынша есептейміз — Max()
        int[] w = headers
            .Select((h, i) => Math.Max(h.Length, data.Count == 0 ? 0 : data.Max(r => r[i].Length)))
            .ToArray();

        // Сандар оңға, мәтін солға тураланады
        bool[] numeric = headers
            .Select((h, i) => data.Count > 0 && data.All(r => r[i].Length == 0 ||
                                  double.TryParse(r[i].TrimEnd('%'), out _)))
            .ToArray();

        string Line(char l, char m, char r) =>
            l + string.Join(m, w.Select(x => new string('─', x + 2))) + r;

        string Row(string[] cells, bool header = false) =>
            "│" + string.Join("│", cells.Select((c, i) =>
                " " + (numeric[i] && !header ? c.PadLeft(w[i]) : c.PadRight(w[i])) + " ")) + "│";

        if (title != null) Console.WriteLine(title);
        Console.WriteLine(Line('┌', '┬', '┐'));
        Console.WriteLine(Row(headers, true));
        Console.WriteLine(Line('├', '┼', '┤'));
        if (data.Count == 0)
        {
            int total = w.Sum() + 3 * w.Length - 1;
            Console.WriteLine("│" + " Жазба жоқ".PadRight(total) + "│");
        }
        foreach (var r in data) Console.WriteLine(Row(r));
        Console.WriteLine(Line('└', '┴', '┘'));
        if (footer != null) Console.WriteLine(footer);
    }
}
