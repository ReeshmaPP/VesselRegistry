
using VesselRegistry.Interfaces;
using VesselRegistry.Models;
using VesselRegistry.Reports;

namespace VesselRegistry.Services;

public class ReportService
{
    private readonly IRepository<Vessel> _vesselRepository;

    private readonly IRepository<Equipment> _equipmentRepository;

    private readonly IRepository<MaintenanceJob>
        _maintenanceJobRepository;
    private const int DryDockIntervalMonths = 30;

    public ReportService(
        IRepository<Vessel> vesselRepository,
        IRepository<Equipment> equipmentRepository,
        IRepository<MaintenanceJob> maintenanceJobRepository)
    {
        _vesselRepository = vesselRepository;
        _equipmentRepository = equipmentRepository;
        _maintenanceJobRepository = maintenanceJobRepository;
    }


public async Task<List<OverdueJobReport>> GetOverdueJobsAsync()
{
    DateTime today = DateTime.Today;

    var vessels =
        await _vesselRepository.GetAllAsync();

    var overdueJobs = vessels
        .SelectMany(vessel => vessel.MaintenanceJobs
            .Where(job =>
                job.ScheduledDate.Date < today &&
                job.Status != "Completed")
            .Select(job => new OverdueJobReport(
                vessel.Id,
                vessel.Name,
                job.Id,
                job.Description,
                job.ScheduledDate,
                job.Status,
                (today - job.ScheduledDate.Date).Days
            )))
        .OrderBy(report => report.VesselName)
        .ThenByDescending(report => report.OverdueDays)
        .ToList();

    return overdueJobs;
}

public async Task<List<MaintenanceCostReport>>
    GetMaintenanceCostByMonthAsync()
{
    var vessels =
        await _vesselRepository.GetAllAsync();

    var reports = vessels
        .SelectMany(vessel => vessel.MaintenanceJobs
            .GroupBy(job => new
            {
                Year = job.ScheduledDate.Year,
                Month = job.ScheduledDate.Month
            })
            .Select(group => new MaintenanceCostReport(
                vessel.Id,
                vessel.Name,
                group.Key.Year,
                group.Key.Month,
                group.Count(),
                group.Sum(job => job.Cost)
            )))
        .OrderBy(report => report.VesselName)
        .ThenBy(report => report.Year)
        .ThenBy(report => report.Month)
        .ToList();

    return reports;
}


public async Task<List<CostliestEquipmentReport>>
    GetTopCostliestEquipmentAsync()
{
    var equipment =
        await _equipmentRepository.GetAllAsync();

    var vessels =
        await _vesselRepository.GetAllAsync();

    var reports = equipment
        .Join(
            vessels,
            e => e.VesselId,
            v => v.Id,
            (e, v) => new
            {
                Equipment = e,
                Vessel = v
            })
        .OrderByDescending(x => x.Equipment.PurchaseCost)
        .ThenBy(x => x.Equipment.Id)
        .Take(5)
        .Select((x, index) => new CostliestEquipmentReport(
            index + 1,
            x.Equipment.Id,
            x.Equipment.Name,
            x.Equipment.SerialNumber,
            x.Vessel.Id,
            x.Vessel.Name,
            x.Equipment.InstallationDate,
            x.Equipment.PurchaseCost
        ))
        .ToList();

    return reports;
}


public async Task<List<DryDockReport>>
    GetDryDockDueVesselsAsync(
        DateTime? referenceDate = null)
{
    DateTime today =
        (referenceDate ?? DateTime.Today).Date;

    var vessels =
        await _vesselRepository.GetAllAsync();

    var reports = vessels
        .Select(vessel =>
        {
            if (vessel.LastDryDockDate
                is not DateTime lastDryDockDate)
            {
                return null;
            }

            lastDryDockDate = lastDryDockDate.Date;

            if (lastDryDockDate > today)
            {
                return null;
            }

            DateTime dueDate =
                lastDryDockDate.AddMonths(
                    DryDockIntervalMonths);

            if (dueDate >= today)
            {
                return null;
            }

            string vesselType = vessel switch
            {
                Tanker => "Tanker",
                BulkVessel => "Bulk Vessel",
                _ => "Other"
            };

            return new DryDockReport(
                vessel.Id,
                vessel.Name,
                vessel.ImoNumber,
                vesselType,
                lastDryDockDate,
                dueDate,
                (today - dueDate).Days
            );
        })
        .OfType<DryDockReport>()
        .OrderByDescending(report => report.OverdueDays)
        .ThenBy(report => report.VesselId)
        .ToList();

    return reports;
}




}
