namespace TestLibrary;

public abstract class Item {

    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? DNumber { get; set; }
    public string? StockNumber { get; set; }
}
