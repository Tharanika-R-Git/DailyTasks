using System.Diagnostics;

namespace OrderAlgos;

public static class Task2_Sorting
{
    // O(n^2): Bubble sort, descending by Amount, with early-exit. Stable.
    public static (long compares, long swaps) BubbleSortDesc(Order[] a, bool trace = false)
    {
        long cmp = 0, swp = 0;
        for (int pass = 1; pass < a.Length; pass++)
        {
            bool swapped = false;
            for (int j = 0; j < a.Length - pass; j++)
            {
                cmp++;
                if (a[j].Amount < a[j + 1].Amount)
                {
                    (a[j], a[j + 1]) = (a[j + 1], a[j]);
                    swp++; swapped = true;
                }
            }
            if (trace && pass <= 3)
                Console.WriteLine($"  after pass {pass}: [{string.Join(", ", a.Select(o => o.Amount))}]");
            if (!swapped) break;
        }
        return (cmp, swp);
    }

    // O(n log n): Merge sort, descending by Amount. Stable, O(n) extra space.
    public static long MergeSortDesc(Order[] a)
    {
        long cmp = 0;
        var tmp = new Order[a.Length];
        Sort(a, tmp, 0, a.Length - 1, ref cmp);
        return cmp;
    }

    private static void Sort(Order[] a, Order[] tmp, int lo, int hi, ref long cmp)
    {
        if (lo >= hi) return;
        int mid = lo + (hi - lo) / 2;
        Sort(a, tmp, lo, mid, ref cmp);
        Sort(a, tmp, mid + 1, hi, ref cmp);
        int i = lo, j = mid + 1, k = lo;
        while (i <= mid && j <= hi)
        {
            cmp++;
            tmp[k++] = a[i].Amount >= a[j].Amount ? a[i++] : a[j++];   // >= keeps stability
        }
        while (i <= mid) tmp[k++] = a[i++];
        while (j <= hi) tmp[k++] = a[j++];
        Array.Copy(tmp, lo, a, lo, hi - lo + 1);
    }

    public static void Run(Order[] all)
    {
        Console.WriteLine("=== TASK 2: Ranking orders by amount (descending) ===");

        // --- Trace of the first 3 bubble-sort passes on a small sample (matches the paper trace in the note)
        var sampleAmounts = new decimal[] { 450, 120, 980, 300, 760, 90 };
        var sample = sampleAmounts.Select((x, i) => new Order(i + 1, 1, x, DateTime.Today)).ToArray();
        Console.WriteLine("Bubble sort trace on sample amounts: [" + string.Join(", ", sampleAmounts) + "]");
        BubbleSortDesc(sample, trace: true);

        // --- Benchmark on 10,000 records
        const int n = 10_000;
        var data = all.Take(n).ToArray();

        var b = (Order[])data.Clone();
        var sw = Stopwatch.StartNew();
        var (bc, bs) = BubbleSortDesc(b); sw.Stop();
        double bubbleMs = sw.Elapsed.TotalMilliseconds;

        var m = (Order[])data.Clone();
        sw.Restart(); long mc = MergeSortDesc(m); sw.Stop();
        double mergeMs = sw.Elapsed.TotalMilliseconds;

        var s = (Order[])data.Clone();
        sw.Restart(); Array.Sort(s, (x, y) => y.Amount.CompareTo(x.Amount)); sw.Stop();
        double builtMs = sw.Elapsed.TotalMilliseconds;

        bool ok = IsDesc(b) && IsDesc(m) && IsDesc(s);
        Console.WriteLine($"\nBenchmark on {n:N0} records:");
        Console.WriteLine($"  Bubble sort  O(n^2)     : {bubbleMs,9:F2} ms | {bc:N0} comparisons, {bs:N0} swaps");
        Console.WriteLine($"  Merge sort   O(n log n) : {mergeMs,9:F2} ms | {mc:N0} comparisons");
        Console.WriteLine($"  Array.Sort   (introsort): {builtMs,9:F2} ms");
        Console.WriteLine($"  All three correctly sorted descending: {ok}");
        Console.WriteLine("Top 5 orders for dispatch ranking:");
        foreach (var o in m.Take(5)) Console.WriteLine("  " + o);
        Console.WriteLine();
    }

    static bool IsDesc(Order[] a) { for (int i = 1; i < a.Length; i++) if (a[i - 1].Amount < a[i].Amount) return false; return true; }
}
