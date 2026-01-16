namespace TestLibrary;

public abstract class Item {

    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Department { get; set; } // Implements, etc.
    public string? Description { get; set; }
    public string? DNumber { get; set; }
    public string? StockNumber { get; set; }
    public string? Alias { get; set; } // MA-D number
    public required string Supplier { get; set; } //  (Agrico 82, Agrico 88, Rhino Skaar, etc.)
    public float BufferQuantity { get; set; } // A BufferQuantity of 0.0f just means that we are not trying to keep a certain stock level of the item
    public float QuantityInStock { get; set; } // Quantity in stock in store
    public float QuantityNotInStock { get; set; } // Quantity that has been manufactured, but not yet brought into stock
    public float QuantityInProduction { get; set; } // Quantity currently being produced
}
