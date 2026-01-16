namespace TestLibrary;

public class SalesOrder {

    public Guid Id { get; set; }
    public string? CustomerId { get; set; }
    public required string Branch { get; set; }
    public required string OrderType { get; set; } // SO or IBTR
    public bool bCompleted { get; set; }
    public DateOnly OrderDate { get; set; }
    public List<PartQuantity>? Parts { get; set; }
}
