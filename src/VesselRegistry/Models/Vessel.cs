
namespace VesselRegistry.Models;
using VesselRegistry.Interfaces;

public class Vessel : IEntity       
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ImoNumber { get; set; } = string.Empty;

    public DateTime BuildDate { get; set; }

    public DateTime? LastDryDockDate { get; set; }

    public List<Equipment> Equipments { get; set; } = new();

    public List<MaintenanceJob> MaintenanceJobs { get; set; } = new();
}
