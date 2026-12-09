namespace OrderAlgos;

public static class Task5_Refund
{
    /// <summary>Greedy: always take the largest denomination that fits. O(d) after sorting (d = #denominations).
    /// Optimal only for "canonical" coin systems (e.g. INR, USD).</summary>
    public static Dictionary<int, int> Greedy(int amount, int[] denoms)
    {
        var result = new Dictionary<int, int>();
        foreach (var d in denoms.OrderByDescending(x => x))
        {
            if (amount >= d) { result[d] = amount / d; amount %= d; }
        }
        if (amount != 0) result.Clear();   // could not make exact change
        return result;
    }

    /// <summary>Bottom-up DP: dp[a] = min coins to make a. Time O(amount * d), space O(amount).
    /// Always optimal. Returns null if impossible.</summary>
    public static Dictionary<int, int>? DP(int amount, int[] denoms)
    {
        const int INF = int.MaxValue / 2;
        var dp = new int[amount + 1];
        var from = new int[amount + 1];
        Array.Fill(dp, INF); dp[0] = 0;
        for (int a = 1; a <= amount; a++)
            foreach (var d in denoms)
                if (d <= a && dp[a - d] + 1 < dp[a]) { dp[a] = dp[a - d] + 1; from[a] = d; }
        if (dp[amount] >= INF) return null;
        var res = new Dictionary<int, int>();
        for (int a = amount; a > 0; a -= from[a]) res[from[a]] = res.GetValueOrDefault(from[a]) + 1;
        return res;
    }

    static string Fmt(Dictionary<int, int>? r) =>
        r == null || r.Count == 0 ? "impossible" :
        $"{r.Values.Sum()} coins/notes  ->  " + string.Join(" + ", r.OrderByDescending(k => k.Key).Select(k => $"{k.Value} x {k.Key}"));

    public static void Run()
    {
        Console.WriteLine("=== TASK 5: Minimum notes/coins for a refund ===");
        int[] inr = { 2000, 500, 200, 100, 50, 20, 10, 5, 2, 1 };
        foreach (var amt in new[] { 3847, 999, 12345 })
        {
            Console.WriteLine($"Refund Rs {amt} with INR denominations:");
            Console.WriteLine("  Greedy: " + Fmt(Greedy(amt, inr)));
            Console.WriteLine("  DP    : " + Fmt(DP(amt, inr)) + "   (same count -> greedy is optimal here)");
        }

        Console.WriteLine("\nGreedy FAILS on a non-canonical set:");
        foreach (var (set, amt) in new[] { (new[] { 1, 3, 4 }, 6), (new[] { 1, 5, 6, 9 }, 11) })
        {
            Console.WriteLine($"Denominations {{{string.Join(", ", set)}}}, refund {amt}:");
            Console.WriteLine("  Greedy: " + Fmt(Greedy(amt, set)));
            Console.WriteLine("  DP    : " + Fmt(DP(amt, set)));
        }
        Console.WriteLine("Complexity: greedy O(d); DP O(amount x d) time, O(amount) space.\n");
    }
}
