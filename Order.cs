namespace OrderAlgos;

/// <summary>One row of orders.csv.</summary>
public record Order(int OrderId, int CustomerId, decimal Amount, DateTime CreatedAt);
