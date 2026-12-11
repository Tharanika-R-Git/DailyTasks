using System;
using System.Collections.Generic;
using System.Diagnostics;

class ChainedHashTable
{
    private readonly List<KeyValuePair<string, string>>?[] buckets;
    public ChainedHashTable(int capacity) => buckets = new List<KeyValuePair<string, string>>[capacity];

    private int GetIndex(string key) => (key.GetHashCode() & 0x7fffffff) % buckets.Length;

    public void Add(string key, string value)
    {
        int index = GetIndex(key);
        buckets[index] ??= new List<KeyValuePair<string, string>>();
        for (int i = 0; i < buckets[index]!.Count; i++)
        {
            if (buckets[index]![i].Key == key)
            {
                buckets[index]![i] = new KeyValuePair<string, string>(key, value);
                return;
            }
        }
        buckets[index]!.Add(new KeyValuePair<string, string>(key, value));
    }

    public bool TryGetValue(string key, out string? value)
    {
        int index = GetIndex(key);
        if (buckets[index] != null)
            foreach (var pair in buckets[index]!)
                if (pair.Key == key) { value = pair.Value; return true; }
        value = null;
        return false;
    }

    public int BucketIndex(string key) => GetIndex(key);
}

class Program
{
    static void Main()
    {
        var table = new ChainedHashTable(5);
        // Find two distinct sample keys that map to the same bucket.
        string first = "SKU-100", second = "SKU-101";
        while (table.BucketIndex(first) != table.BucketIndex(second))
            second += "X";

        table.Add(first, "Wireless Mouse");
        table.Add(second, "USB Keyboard");
        Console.WriteLine($"Collision demonstration: '{first}' and '{second}' share bucket {table.BucketIndex(first)}.");
        Console.WriteLine("Chaining stores both entries in the same bucket.");
        Console.WriteLine("Lookup first SKU: " + (table.TryGetValue(first, out var product) ? product : "Not found"));

        const int count = 100_000;
        var custom = new ChainedHashTable(200_003);
        var builtIn = new Dictionary<string, string>(count);
        for (int i = 0; i < count; i++)
        {
            string sku = "SKU-" + i;
            custom.Add(sku, "Product-" + i);
            builtIn[sku] = "Product-" + i;
        }

        string target = "SKU-99999";
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < 10_000; i++) custom.TryGetValue(target, out _);
        sw.Stop();
        long customTicks = sw.ElapsedTicks;

        sw.Restart();
        for (int i = 0; i < 10_000; i++) builtIn.TryGetValue(target, out _);
        sw.Stop();
        long dictionaryTicks = sw.ElapsedTicks;

        Console.WriteLine($"Custom chained table: {customTicks} stopwatch ticks for 10,000 lookups.");
        Console.WriteLine($"Built-in Dictionary: {dictionaryTicks} stopwatch ticks for 10,000 lookups.");
        Console.WriteLine("Timing is machine- and runtime-dependent; Dictionary is generally preferred for production.");
    }
}
