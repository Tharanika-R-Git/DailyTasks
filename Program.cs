using OrderAlgos;

string csv = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "orders.csv");
csv = File.Exists("orders.csv") ? "orders.csv" : (File.Exists(csv) ? csv : "orders.csv");
DataLoader.EnsureCsv(csv);
var orders = DataLoader.Load(csv);
Console.WriteLine($"Loaded {orders.Length:N0} orders from {Path.GetFileName(csv)}\n");

Task1_Search.Run(orders);
Task2_Sorting.Run(orders);
Task3_Duplicates.Run(orders);
Task4_StackQueue.Run(orders);
Task5_Refund.Run();
