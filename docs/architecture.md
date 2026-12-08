# Class diagram

```mermaid
classDiagram
    class IEntity {
        <<interface>>
        +int Id
    }
    class IRepository~T~ {
        <<interface>>
        +GetAllAsync()
        +GetByIdAsync(id)
        +AddAsync(entity)
        +UpdateAsync(entity)
        +DeleteAsync(id)
    }
    class Repository~T~
    class Vessel {
        +int Id
        +string Name
        +string ImoNumber
        +DateTime BuildDate
        +DateTime? LastDryDockDate
    }
    class Tanker
    class BulkVessel
    class Equipment {
        +int VesselId
        +decimal PurchaseCost
    }
    class MaintenanceJob {
        +int VesselId
        +int? EquipmentId
        +decimal Cost
        +string Status
    }
    class CsvImportService
    class CsvDataGenerator
    class ReportService
    class ReportExportService
    class OverdueJobReport
    class MaintenanceCostReport
    class CostliestEquipmentReport
    class DryDockReport
    IEntity <|.. Vessel
    IEntity <|.. Equipment
    IEntity <|.. MaintenanceJob
    Vessel <|-- Tanker
    Vessel <|-- BulkVessel
    Vessel "1" o-- "0..*" Equipment
    Vessel "1" o-- "0..*" MaintenanceJob
    Equipment "0..1" -- "0..*" MaintenanceJob
    IRepository~T~ <|.. Repository~T~
    CsvImportService --> IRepository~T~
    ReportService --> IRepository~T~
    ReportService ..> OverdueJobReport
    ReportService ..> MaintenanceCostReport
    ReportService ..> CostliestEquipmentReport
    ReportService ..> DryDockReport
    ReportExportService ..> OverdueJobReport
    ReportExportService ..> MaintenanceCostReport
    ReportExportService ..> CostliestEquipmentReport
    ReportExportService ..> DryDockReport
```

Data flow: synthetic CSV → import and validation → in-memory repositories → LINQ report records → console and JSON/CSV exports.
