
namespace VesselRegistry.Reports;

public record DryDockReport(
    int VesselId,
    string VesselName,
    string ImoNumber,
    string VesselType,
    DateTime LastDryDockDate,
    DateTime DryDockDueDate,
    int OverdueDays
);
