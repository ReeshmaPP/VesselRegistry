
namespace VesselRegistry.Models;
using VesselRegistry.Interfaces;

public class MaintenanceJob : IEntity
{
    private decimal _cost;
    public int Id { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateTime ScheduledDate { get; set; }

    public DateTime? CompletedDate { get; set; }

    public decimal Cost
    {
        get
        {
            return _cost;
        }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Cost cannot be negative.");
            }
            _cost = value;
        }
    }

    public string Status { get; set; } = "Pending";

    public int VesselId { get; set; }

    public int? EquipmentId { get; set; }
}
