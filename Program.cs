using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Dictionary<string, List<string>> graph = new();

    static void AddService(string name) { if (!graph.ContainsKey(name)) graph[name] = new List<string>(); }
    static void AddDependency(string before, string after)
    {
        AddService(before); AddService(after);
        graph[before].Add(after); // before must deploy before after
    }

    static List<string> KahnOrder()
    {
        var indegree = graph.Keys.ToDictionary(x => x, _ => 0);
        foreach (var edges in graph.Values) foreach (var next in edges) indegree[next]++;
        var queue = new Queue<string>(indegree.Where(p => p.Value == 0).Select(p => p.Key));
        var order = new List<string>();
        while (queue.Count > 0)
        {
            string current = queue.Dequeue();
            order.Add(current);
            foreach (string next in graph[current])
                if (--indegree[next] == 0) queue.Enqueue(next);
        }
        return order;
    }

    static bool HasCycleDfs()
    {
        var state = graph.Keys.ToDictionary(x => x, _ => 0); // 0=new, 1=active, 2=done
        bool Visit(string node)
        {
            state[node] = 1;
            foreach (string next in graph[node])
            {
                if (state[next] == 1) return true;
                if (state[next] == 0 && Visit(next)) return true;
            }
            state[node] = 2;
            return false;
        }
        foreach (string node in graph.Keys) if (state[node] == 0 && Visit(node)) return true;
        return false;
    }

    static void DfsPrint(string node, HashSet<string> visited)
    {
        if (!visited.Add(node)) return;
        Console.Write(node + " ");
        foreach (string next in graph[node]) DfsPrint(next, visited);
    }

    static void Main()
    {
        AddDependency("Cart", "Pricing");
        AddDependency("Pricing", "Inventory");
        AddDependency("Inventory", "Payment");
        AddDependency("Payment", "Notification");
        AddDependency("Cart", "User");

        Console.WriteLine("Adjacency list:");
        foreach (var item in graph) Console.WriteLine($"{item.Key} -> {string.Join(", ", item.Value)}");

        var order = KahnOrder();
        Console.WriteLine("\nBFS/Kahn deployment order: " + string.Join(" -> ", order));
        Console.Write("DFS reachable from Cart: "); DfsPrint("Cart", new HashSet<string>()); Console.WriteLine();
        Console.WriteLine("Cycle exists? " + HasCycleDfs());

        // Add a dependency back to Cart to demonstrate a circular dependency.
        AddDependency("Notification", "Cart");
        Console.WriteLine("\nAfter adding Notification -> Cart:");
        Console.WriteLine("Cycle exists? " + HasCycleDfs());
        Console.WriteLine("Topological order complete? " + (KahnOrder().Count == graph.Count));
    }
}
