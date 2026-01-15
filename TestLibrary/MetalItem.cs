namespace TestLibrary;

public abstract class MetalItem : Item {
    public required string MetalType { get; set; } // Roundbar, Angle Iron, Plate, Pipe, Square Tubing, etc.
    public required string MetalHardness { get; set; }
}
