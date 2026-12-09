using System.Diagnostics;

namespace OrderAlgos;

/// <summary>Array-backed LIFO stack with doubling growth. Push/Pop/Peek are amortised O(1).</summary>
public class MyStack<T>
{
    private T[] _items = new T[16];
    public int Count { get; private set; }
    public void Push(T x) { if (Count == _items.Length) Array.Resize(ref _items, Count * 2); _items[Count++] = x; }
    public T Pop()
    {
        if (Count == 0) throw new InvalidOperationException("Stack empty");
        T x = _items[--Count]; _items[Count] = default!; return x;
    }
    public T Peek() => Count == 0 ? throw new InvalidOperationException("Stack empty") : _items[Count - 1];
}

/// <summary>Circular-buffer FIFO queue. Enqueue/Dequeue are amortised O(1); no shifting of elements.</summary>
public class MyQueue<T>
{
    private T[] _items = new T[16];
    private int _head, _tail;
    public int Count { get; private set; }
    public void Enqueue(T x)
    {
        if (Count == _items.Length)
        {
            var n = new T[Count * 2];
            for (int i = 0; i < Count; i++) n[i] = _items[(_head + i) % _items.Length];
            _items = n; _head = 0; _tail = Count;
        }
        _items[_tail] = x; _tail = (_tail + 1) % _items.Length; Count++;
    }
    public T Dequeue()
    {
        if (Count == 0) throw new InvalidOperationException("Queue empty");
        T x = _items[_head]; _items[_head] = default!; _head = (_head + 1) % _items.Length; Count--; return x;
    }
    public T Peek() => Count == 0 ? throw new InvalidOperationException("Queue empty") : _items[_head];
}

/// <summary>An edit made to an order; the stack stores the PREVIOUS state so undo is just "pop and restore".</summary>
public record OrderEdit(int OrderId, decimal OldAmount, decimal NewAmount);

public static class Task4_StackQueue
{
    public static void Run(Order[] orders)
    {
        Console.WriteLine("=== TASK 4: Custom Stack (undo) and Queue (dispatch) vs built-ins ===");

        // --- Undo demo with custom stack
        var current = orders.Take(3).ToDictionary(o => o.OrderId, o => o.Amount);
        var undo = new MyStack<OrderEdit>();
        void Edit(int id, decimal newAmt) { undo.Push(new OrderEdit(id, current[id], newAmt)); current[id] = newAmt; Console.WriteLine($"  EDIT  order {id}: amount -> {newAmt}"); }
        void Undo() { var e = undo.Pop(); current[e.OrderId] = e.OldAmount; Console.WriteLine($"  UNDO  order {e.OrderId}: amount restored to {e.OldAmount}"); }

        int id1 = orders[0].OrderId, id2 = orders[1].OrderId;
        Console.WriteLine($"Original amounts: {id1}={current[id1]}, {id2}={current[id2]}");
        Edit(id1, 111.11m); Edit(id2, 222.22m); Edit(id1, 333.33m);
        Undo(); Undo();
        Console.WriteLine($"After 2 undos:    {id1}={current[id1]}, {id2}={current[id2]}  (undo stack size {undo.Count})");

        // --- Dispatch line demo with custom queue (FIFO)
        var line = new MyQueue<Order>();
        foreach (var o in orders.Take(5)) line.Enqueue(o);
        Console.Write("Dispatch order (FIFO): ");
        while (line.Count > 0) Console.Write("#" + line.Dequeue().OrderId + " ");
        Console.WriteLine();

        // --- Benchmark custom vs built-in
        const int N = 2_000_000;
        var sw = Stopwatch.StartNew();
        var ms = new MyStack<int>(); for (int i = 0; i < N; i++) ms.Push(i); long s1 = 0; while (ms.Count > 0) s1 += ms.Pop();
        double myStackMs = sw.Elapsed.TotalMilliseconds;
        sw.Restart();
        var bs = new Stack<int>(); for (int i = 0; i < N; i++) bs.Push(i); long s2 = 0; while (bs.Count > 0) s2 += bs.Pop();
        double bStackMs = sw.Elapsed.TotalMilliseconds;
        sw.Restart();
        var mq = new MyQueue<int>(); for (int i = 0; i < N; i++) mq.Enqueue(i); long s3 = 0; while (mq.Count > 0) s3 += mq.Dequeue();
        double myQueueMs = sw.Elapsed.TotalMilliseconds;
        sw.Restart();
        var bq = new Queue<int>(); for (int i = 0; i < N; i++) bq.Enqueue(i); long s4 = 0; while (bq.Count > 0) s4 += bq.Dequeue();
        double bQueueMs = sw.Elapsed.TotalMilliseconds;

        Console.WriteLine($"\nBenchmark: {N:N0} push/enqueue + {N:N0} pop/dequeue");
        Console.WriteLine($"  MyStack<int>  : {myStackMs,8:F2} ms   | Stack<int> (built-in) : {bStackMs,8:F2} ms   (checksums equal: {s1 == s2})");
        Console.WriteLine($"  MyQueue<int>  : {myQueueMs,8:F2} ms   | Queue<int> (built-in) : {bQueueMs,8:F2} ms   (checksums equal: {s3 == s4})");
        Console.WriteLine("Both are O(1) amortised per operation; performance is essentially the same. Built-ins add version checks,");
        Console.WriteLine("enumerators, TrimExcess, thread-safety docs etc. and are tested - prefer them in production.\n");
    }
}
