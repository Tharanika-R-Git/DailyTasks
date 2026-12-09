using System.Globalization;

namespace OrderAlgos;

public static class DataLoader
{
    /// <summary>Creates a reproducible orders.csv (50,000 rows) if it does not exist.
    /// Orders are written in ascending orderId (as a real DB export would be), which is
    /// the precondition for binary search. 100 duplicate pairs and 5 "near-miss" pairs are injected.</summary>
    public static void EnsureCsv(string path, int n = 50_000)
    {
        if (File.Exists(path)) return;
        var rng = new Random(42);
        var start = new DateTime(2026, 12, 8, 0, 0, 0);
        var rows = new Order[n];
        for (int i = 0; i < n; i++)
            rows[i] = new Order(100_001 + i, rng.Next(1000, 20000),
                                rng.Next(50, 50_000) + rng.Next(0, 100) / 100m,
                                start.AddSeconds(i * 86400.0 / n));

        // Inject 100 true duplicates: same customer + amount, same minute, new orderId
        for (int k = 1; k <= 100; k++)
        {
            int i = k * 450;
            var o = rows[i];
            var t = o.CreatedAt.AddSeconds(1);
            if (t.Minute != o.CreatedAt.Minute) t = o.CreatedAt.AddSeconds(-1);
            rows[i + 1] = rows[i + 1] with { CustomerId = o.CustomerId, Amount = o.Amount, CreatedAt = t };
        }
        // 5 near-misses: same customer + amount but 5 minutes later -> must NOT be flagged
        for (int k = 1; k <= 5; k++)
        {
            int i = 30_000 + k * 1000;
            var o = rows[i];
            rows[i + 1] = rows[i + 1] with { CustomerId = o.CustomerId, Amount = o.Amount, CreatedAt = o.CreatedAt.AddMinutes(5) };
        }

        using var w = new StreamWriter(path);
        w.WriteLine("orderId,customerId,amount,createdAt");
        foreach (var r in rows)
            w.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{r.OrderId},{r.CustomerId},{r.Amount:F2},{r.CreatedAt:yyyy-MM-dd HH:mm:ss}"));
    }

    public static Order[] Load(string path)
    {
        var list = new List<Order>(50_000);
        foreach (var line in File.ReadLines(path).Skip(1))
        {
            var p = line.Split(',');
            list.Add(new Order(int.Parse(p[0]), int.Parse(p[1]),
                decimal.Parse(p[2], CultureInfo.InvariantCulture),
                DateTime.ParseExact(p[3], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)));
        }
        return list.ToArray();
    }
}
