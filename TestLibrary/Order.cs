namespace TestLibrary;

public class Order {

    public Guid Id { get; set; }
    public string? SAN { get; set; }
    public string? CustomerId { get; set; }
    public required string Description { get; set; }
    public required string Factory { get; set; }
    public required string Branch { get; set; }
    public required string OrderType { get; set; }
    public int PlaceInQueu { get; set; }
    public bool bCompleted { get; set; }
    public DateOnly ConstructionStartDate { get; set; }
    public DateOnly RequiredByDate { get; set; }
    public int ConstructionTimeDays { get; set; } // number of work days to complete
    public AssemblyItem? Implement { get; set; }
}
