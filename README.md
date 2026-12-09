# Order Processing – Algorithms & Data Structures (C# / .NET 8)

Online retailer, ~50,000 orders/day: support needs instant lookup, the warehouse needs dispatch ranking, finance needs duplicate detection before payment capture.

## Run
```bash
dotnet run -c Release      # generates orders.csv (50,000 rows, seed 42) if missing, then runs Tasks 1-5
```
Full console output of a run is in [`output.txt`](output.txt). Timings vary by machine; counts do not.

## Files
| File | Task |
|---|---|
| `DataLoader.cs`, `Order.cs` | Load / generate `orders.csv` (orderId, customerId, amount, createdAt) |
| `Task1_Search.cs` | Linear & binary search |
| `Task2_Sorting.cs` | Bubble sort (O(n²)), Merge sort (O(n log n)), vs `Array.Sort` |
| `Task3_Duplicates.cs` | Hash-based duplicate detection |
| `Task4_StackQueue.cs` | Custom Stack / Queue vs built-ins |
| `Task5_Refund.cs` | Greedy vs DP coin change |

---

# One-page Note: Complexity & Data-Structure Rationale

| # | Task | Structure / algorithm | Time | Space | Why this choice |
|---|---|---|---|---|---|
| 1 | Find order by ID | Array + **linear** search | O(n) | O(1) | Works on unsorted data; simple |
| 1 | | Array + **binary** search | O(log n) | O(1) | Data is sorted by orderId, so each step discards half the range |
| 2 | Rank by amount ↓ | **Bubble sort** | O(n²) (best O(n) with early exit) | O(1) | Teaches the quadratic baseline; stable, in-place |
| 2 | | **Merge sort** | O(n log n) all cases | O(n) | Predictable, stable (ties keep original order – important for fair dispatch) |
| 3 | Duplicate orders | `Dictionary<(customerId, amount, minute), Order>` | O(n) average | O(n) | One pass; O(1) average key lookup; key = customer + amount + minute bucket |
| 4 | Undo edit | **Stack** (array, LIFO) | push/pop O(1) amortised | O(k) for k edits | Last edit must be undone first |
| 4 | Dispatch line | **Queue** (circular array, FIFO) | enqueue/dequeue O(1) amortised | O(m) | First order in, first order out; circular buffer avoids shifting |
| 5 | Minimum refund notes | **Greedy** | O(d) | O(d) | Optimal for canonical systems such as INR (d = number of denominations) |
| 5 | | **Dynamic programming** | O(amount × d) | O(amount) | Always optimal; needed for non-canonical sets |

## Observed results (50,000 orders, this run)
**Task 1.** 2,000 random lookups: linear averaged **24,455 comparisons (~107 µs)**; binary averaged **14.6 comparisons (~0.5 µs)** – about **200× faster**. Reason: linear scans ~n/2 items on average, binary needs ≤ ⌈log₂ 50,000⌉ = 16. Cost of binary search: data must be kept sorted (inserts are costlier). For a live system, a `Dictionary<int,Order>` gives O(1) lookup and is the better production answer.

**Task 2.** On 10,000 records: bubble sort **~729 ms** (≈50 M comparisons, ≈25 M swaps); merge sort **~8.6 ms** (≈120 K comparisons); built-in `Array.Sort` **~4.4 ms**. n²=10⁸ vs n·log₂n≈1.3×10⁵ explains the gap. The built-in (introsort, highly tuned, in-place) is fastest but **not stable**; merge sort is stable.

**Task 3.** 100 injected duplicates found, 5 same-customer/same-amount orders 5 minutes apart correctly ignored. Limitation: a fixed minute bucket can miss two orders at 10:00:59 and 10:01:01; production fix is to also check the neighbouring bucket, or keep a sliding 60-second window.

**Task 4.** 2 M operations: custom stack 30 ms vs built-in 18 ms; custom queue 47 ms vs built-in 43 ms. Same complexity and near-identical speed – built-ins are preferred in production (tested, maintained); custom versions are for understanding the mechanics.

**Task 5.** INR (2000, 500, 200, 100, 50, 20, 10, 5, 2, 1): greedy = DP (e.g. Rs 3847 → 10 notes/coins). Counter-example **{1, 3, 4}, refund 6**: greedy → 4+1+1 = **3 coins**; DP → 3+3 = **2 coins**. Also {1, 5, 6, 9}, refund 11: greedy 3 vs DP 2 (6+5).

---

# Paper trace – first three bubble-sort passes (descending)
Sample amounts: `[450, 120, 980, 300, 760, 90]`. Rule: compare neighbours, swap if left < right; each pass pushes the smallest remaining item to the end.

| Pass | Comparisons / swaps | Array after pass |
|---|---|---|
| 1 | 450·120 ok; 120<980 swap; 120<300 swap; 120<760 swap; 120·90 ok | `[450, 980, 300, 760, 120, 90]` |
| 2 | 450<980 swap; 450·300 ok; 300<760 swap; 300·120 ok | `[980, 450, 760, 300, 120, 90]` |
| 3 | 980·450 ok; 450<760 swap; 450·300 ok | `[980, 760, 450, 300, 120, 90]` |

(The program prints the same three lines, so the hand trace can be checked.)

### Merge sort in one line
Split in halves until size 1 → merge two sorted halves by repeatedly taking the larger front element → log₂n levels × n work per level = O(n log n).

### DP recurrence (Task 5)
`dp[0] = 0; dp[a] = 1 + min(dp[a − d]) for every denomination d ≤ a`; answer `dp[amount]`; a `from[]` array reconstructs which coins were used.
