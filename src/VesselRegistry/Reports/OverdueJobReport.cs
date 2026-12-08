
namespace VesselRegistry.Reports;

public record OverdueJobReport(
    int VesselId,
    string VesselName,
    int JobId,
    string JobDescription,
    DateTime ScheduledDate,
    string Status,
    int OverdueDays
);
