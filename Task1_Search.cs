using System.Diagnostics;

namespace OrderAlgos;

public static class Task1_Search
{
    public static int LinearSearch(Order[] a, int id, out int comparisons)
    {
        comparisons = 0;
        for (int i = 0; i < a.Length; i++)
        {
            comparisons++;
            if (a[i].OrderId == id) return i;
        }
        return -1;
    }

    // Precondition: array sorted ascending by OrderId
    public static int BinarySearch(Order[] a, int id, out int comparisons)
    {
        comparisons = 0;
        int lo = 0, hi = a.Length - 1;
        while (lo <= hi)
        {
            int mid = lo + (hi - lo) / 2;
            comparisons++;
            if (a[mid].OrderId == id) return mid;
            if (a[mid].OrderId < id) lo = mid + 1; else hi = mid - 1;
        }
        return -1;
    }

    public static void Run(Order[] orders)
    {
        Console.WriteLine("=== TASK 1: Linear vs Binary search (n = " + orders.Length + ") ===");
        var rng = new Random(7);
        const int lookups = 2000;
        var keys = new int[lookups];
        for (int i = 0; i < lookups; i++) keys[i] = orders[rng.Next(orders.Length)].OrderId;

        int sample = orders[31_415].OrderId;
        int li = LinearSearch(orders, sample, out int lc);
        int bi = BinarySearch(orders, sample, out int bc);
        Console.WriteLine($"Sample lookup orderId {sample}: linear idx={li} ({lc:N0} comparisons), binary idx={bi} ({bc} comparisons)");
        Console.WriteLine($"Found: {orders[bi]}");

        // warm-up
        foreach (var k in keys.Take(50)) { LinearSearch(orders, k, out _); BinarySearch(orders, k, out _); }

        long totalLin = 0, totalBin = 0;
        var sw = Stopwatch.StartNew();
        foreach (var k in keys) { LinearSearch(orders, k, out int c); totalLin += c; }
        sw.Stop(); double linMs = sw.Elapsed.TotalMilliseconds;

        sw.Restart();
        foreach (var k in keys) { BinarySearch(orders, k, out int c); totalBin += c; }
        sw.Stop(); double binMs = sw.Elapsed.TotalMilliseconds;

        LinearSearch(orders, -1, out int worstLin);
        BinarySearch(orders, -1, out int worstBin);

        Console.WriteLine($"\n{lookups:N0} random successful lookups:");
        Console.WriteLine($"  Linear : total {linMs,9:F3} ms | {linMs * 1000 / lookups,9:F3} us/lookup | avg comparisons {totalLin / (double)lookups,10:F1}");
        Console.WriteLine($"  Binary : total {binMs,9:F3} ms | {binMs * 1000 / lookups,9:F3} us/lookup | avg comparisons {totalBin / (double)lookups,10:F1}");
        Console.WriteLine($"  Worst case (id not present): linear {worstLin:N0} comparisons, binary {worstBin} comparisons");
        Console.WriteLine($"  Speed-up: ~{linMs / Math.Max(binMs, 0.0001):F0}x");
        Console.WriteLine("Explanation: linear is O(n) (~n/2 = 25,000 comparisons on average); binary halves the range each step, O(log2 n) ~ 16 comparisons.");
        Console.WriteLine("Binary search needs sorted data - orders.csv is already ordered by orderId.\n");
    }
}
