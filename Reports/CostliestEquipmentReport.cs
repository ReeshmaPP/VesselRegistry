
namespace VesselRegistry.Reports;

public record CostliestEquipmentReport(
    int Rank,
    int EquipmentId,
    string EquipmentName,
    string SerialNumber,
    int VesselId,
    string VesselName,
    DateTime InstallationDate,
    decimal PurchaseCost
);
