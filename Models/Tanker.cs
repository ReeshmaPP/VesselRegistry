
namespace VesselRegistry.Models;

public class Tanker : Vessel
{
    public string CargoType { get; set; } = string.Empty;

    public double CargoCapacity { get; set; }
}
