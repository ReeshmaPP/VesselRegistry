
namespace VesselRegistry.Models;

public class BulkVessel : Vessel
{
    public string CargoType { get; set; } = string.Empty;

    public double DeadweightTonnage { get; set; }
}
