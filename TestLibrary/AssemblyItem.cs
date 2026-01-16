namespace TestLibrary;


public class AssemblyItem : Item {
    public required List<PartQuantity> Parts { get; set; }
    public string? AssemblySketchDNumber { get; set; }
    public string? AssemblyTeam { get; set; } // Monteerders, Welders, etc.
    public string? JigDNumber { get; set; }
}
