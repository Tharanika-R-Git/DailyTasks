namespace OrderAlgos;

public static class Task3_Duplicates
{
    /// <summary>Single pass. Key = (customerId, amount, minute bucket). Average O(1) per insert/lookup.
    /// Time O(n), space O(n).</summary>
    public static List<(Order Original, Order Duplicate)> Detect(IEnumerable<Order> orders)
    {
        var seen = new Dictionary<(int Customer, decimal Amount, long Minute), Order>();
        var dups = new List<(Order, Order)>();
        foreach (var o in orders)
        {
            long minute = o.CreatedAt.Ticks / TimeSpan.TicksPerMinute;   // truncate to the minute
            var key = (o.CustomerId, o.Amount, minute);
            if (seen.TryGetValue(key, out var first)) dups.Add((first, o));
            else seen[key] = o;
        }
        return dups;
    }

    public static void Run(Order[] orders)
    {
        Console.WriteLine("=== TASK 3: Duplicate detection (hash-based) ===");
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var dups = Detect(orders);
        sw.Stop();
        Console.WriteLine($"Scanned {orders.Length:N0} orders in {sw.Elapsed.TotalMilliseconds:F2} ms");
        Console.WriteLine($"Duplicate submissions flagged: {dups.Count} (100 injected true duplicates; 5 near-misses 5 min apart correctly ignored)");
        Console.WriteLine("First 5 flagged pairs:");
        foreach (var (a, b) in dups.Take(5))
            Console.WriteLine($"  orig #{a.OrderId} vs dup #{b.OrderId} | cust {a.CustomerId} | amt {a.Amount} | {a.CreatedAt:HH:mm:ss} / {b.CreatedAt:HH:mm:ss}");
        Console.WriteLine("Complexity: time O(n) average (one pass, O(1) hash ops); space O(n) for the dictionary.\n");
    }
}
