
namespace VesselRegistry.Reports;

public record MaintenanceCostReport(
    int VesselId,
    string VesselName,
    int Year,
    int Month,
    int JobCount,
    decimal TotalCost
);
