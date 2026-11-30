
namespace VesselRegistry.Models;
using VesselRegistry.Interfaces;

public class Equipment : IEntity
{
    private decimal _purchaseCost;
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string SerialNumber { get; set; } = string.Empty;

    public DateTime InstallationDate { get; set; }

    public decimal PurchaseCost { 
        get
        {
            return _purchaseCost;
        }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Purchase cost cannot be negative.");
            }
            _purchaseCost = value;
        }
    }

    public int VesselId { get; set; }
}
