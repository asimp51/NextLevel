# CMMS Module - Entity Definitions for ASP.NET Zero Power Tools (UPDATED)

## Strategy: Enhance 4 Existing Tables + Create 15 New Entities

Instead of 18 new entities, we enhance 4 existing tables via EF migration and create 15 new entities via Power Tools. This avoids data duplication and keeps the shared layer clean.

---

## PART A: ENHANCE EXISTING TABLES (via EF Migration - NOT Power Tools)

These tables already exist in the database. We add new columns via a single migration. All new columns are **nullable** so existing data and modules are unaffected.

### Migration 1: Enhance `Locations` table

**Current entity:** `GRC.LookUps.Location` (Table: `Locations`)
**Current columns:** TenantId, Title, SectorId, Description, Address
**Used by:** MOC, Audit, Teams, KPI, CAR, Inspection, Calibration, OrgChart, Weekday, Designation

**Add these columns:**

| New Column | Type | Nullable | Default | Purpose |
|------------|------|----------|---------|---------|
| `LocationCode` | `nvarchar(50)` | Yes | NULL | Short code e.g., "HO", "BLDG-A-F2" |
| `LocationType` | `int` | Yes | NULL | 1=Site, 2=Building, 3=Floor, 4=Area, 5=Room |
| `TitleAr` | `nvarchar(256)` | Yes | NULL | Arabic name |
| `Latitude` | `nvarchar(50)` | Yes | NULL | GPS coordinate |
| `Longitude` | `nvarchar(50)` | Yes | NULL | GPS coordinate |
| `ParentId` | `int` | Yes | NULL | Self FK -> Locations.Id (hierarchy) |
| `IsActive` | `bit` | Yes | 1 | Soft-active flag |

**Entity changes to `Location.cs`:**
```csharp
// ADD these properties to existing GRC.LookUps.Location class:
public virtual string LocationCode { get; set; }
public virtual int? LocationType { get; set; }   // 1=Site,2=Building,3=Floor,4=Area,5=Room
public virtual string TitleAr { get; set; }
public virtual string Latitude { get; set; }
public virtual string Longitude { get; set; }
public virtual int? ParentId { get; set; }
public virtual bool IsActive { get; set; } = true;

[ForeignKey("ParentId")]
public Location ParentFk { get; set; }
```

**Migration SQL:**
```sql
ALTER TABLE Locations ADD LocationCode NVARCHAR(50) NULL;
ALTER TABLE Locations ADD LocationType INT NULL;
ALTER TABLE Locations ADD TitleAr NVARCHAR(256) NULL;
ALTER TABLE Locations ADD Latitude NVARCHAR(50) NULL;
ALTER TABLE Locations ADD Longitude NVARCHAR(50) NULL;
ALTER TABLE Locations ADD ParentId INT NULL;
ALTER TABLE Locations ADD IsActive BIT NOT NULL DEFAULT 1;

ALTER TABLE Locations ADD CONSTRAINT FK_Locations_ParentId
    FOREIGN KEY (ParentId) REFERENCES Locations(Id);

CREATE INDEX IX_Locations_ParentId ON Locations(ParentId);
CREATE INDEX IX_Locations_LocationType ON Locations(LocationType) WHERE LocationType IS NOT NULL;
```

---

### Migration 2: Enhance `Equipments` table

**Current entity:** `GRC.CalibrationManagement.Equipment` (Table: `Equipments`)
**Current columns:** TenantId, EquipmentName, ModelNo, ManufacturerName, Location (long!), ManufacturerSerial, PurchaseDate
**Used by:** Calibration module only

**Add these columns:**

| New Column | Type | Nullable | Default | Purpose |
|------------|------|----------|---------|---------|
| `AssetCode` | `nvarchar(50)` | Yes | NULL | Unique code e.g., "CMP-012" |
| `EquipmentNameAr` | `nvarchar(256)` | Yes | NULL | Arabic name |
| `Description` | `nvarchar(1000)` | Yes | NULL | |
| `AssetTypeId` | `int` | Yes | NULL | FK -> AssetTypes.Id |
| `LocationId` | `int` | Yes | NULL | FK -> Locations.Id (proper FK!) |
| `ParentEquipmentId` | `int` | Yes | NULL | Self FK -> Equipments.Id (hierarchy) |
| `Status` | `int` | Yes | NULL | 1=Running, 2=Idle, 3=UnderMaint, 4=Decommissioned |
| `Criticality` | `int` | Yes | NULL | 1=Low, 2=Medium, 3=High, 4=Critical |
| `InstallDate` | `datetime2` | Yes | NULL | |
| `WarrantyExpiry` | `datetime2` | Yes | NULL | |
| `PurchaseCost` | `decimal(18,2)` | Yes | NULL | |
| `SalvageValue` | `decimal(18,2)` | Yes | NULL | |
| `ExpectedLifeYears` | `int` | Yes | NULL | |
| `QrCodeData` | `nvarchar(500)` | Yes | NULL | Stored QR string |
| `ImagePath` | `nvarchar(500)` | Yes | NULL | Asset photo path |
| `Notes` | `nvarchar(2000)` | Yes | NULL | |
| `OrganizationUnitId` | `bigint` | Yes | NULL | FK -> AbpOrganizationUnits.Id |
| `AssignedUserId` | `bigint` | Yes | NULL | FK -> AbpUsers.Id |
| `IsActive` | `bit` | Yes | 1 | |

**Entity changes to `Equipment.cs`:**
```csharp
// ADD these properties to existing GRC.CalibrationManagement.Equipment class:
public virtual string AssetCode { get; set; }
public virtual string EquipmentNameAr { get; set; }
public virtual string Description { get; set; }

public virtual int? AssetTypeId { get; set; }
[ForeignKey("AssetTypeId")]
public AssetType AssetTypeFk { get; set; }

public virtual int? LocationId { get; set; }
[ForeignKey("LocationId")]
public GRC.LookUps.Location LocationFk { get; set; }

public virtual int? ParentEquipmentId { get; set; }
[ForeignKey("ParentEquipmentId")]
public Equipment ParentEquipmentFk { get; set; }

public virtual int? Status { get; set; }        // 1=Running,2=Idle,3=UnderMaint,4=Decommissioned
public virtual int? Criticality { get; set; }    // 1=Low,2=Medium,3=High,4=Critical
public virtual DateTime? InstallDate { get; set; }
public virtual DateTime? WarrantyExpiry { get; set; }
public virtual decimal? PurchaseCost { get; set; }
public virtual decimal? SalvageValue { get; set; }
public virtual int? ExpectedLifeYears { get; set; }
public virtual string QrCodeData { get; set; }
public virtual string ImagePath { get; set; }
public virtual string Notes { get; set; }
public virtual long? OrganizationUnitId { get; set; }
public virtual long? AssignedUserId { get; set; }
public virtual bool IsActive { get; set; } = true;
```

**Migration SQL:**
```sql
ALTER TABLE Equipments ADD AssetCode NVARCHAR(50) NULL;
ALTER TABLE Equipments ADD EquipmentNameAr NVARCHAR(256) NULL;
ALTER TABLE Equipments ADD Description NVARCHAR(1000) NULL;
ALTER TABLE Equipments ADD AssetTypeId INT NULL;
ALTER TABLE Equipments ADD LocationId INT NULL;
ALTER TABLE Equipments ADD ParentEquipmentId INT NULL;
ALTER TABLE Equipments ADD Status INT NULL;
ALTER TABLE Equipments ADD Criticality INT NULL;
ALTER TABLE Equipments ADD InstallDate DATETIME2 NULL;
ALTER TABLE Equipments ADD WarrantyExpiry DATETIME2 NULL;
ALTER TABLE Equipments ADD PurchaseCost DECIMAL(18,2) NULL;
ALTER TABLE Equipments ADD SalvageValue DECIMAL(18,2) NULL;
ALTER TABLE Equipments ADD ExpectedLifeYears INT NULL;
ALTER TABLE Equipments ADD QrCodeData NVARCHAR(500) NULL;
ALTER TABLE Equipments ADD ImagePath NVARCHAR(500) NULL;
ALTER TABLE Equipments ADD Notes NVARCHAR(2000) NULL;
ALTER TABLE Equipments ADD OrganizationUnitId BIGINT NULL;
ALTER TABLE Equipments ADD AssignedUserId BIGINT NULL;
ALTER TABLE Equipments ADD IsActive BIT NOT NULL DEFAULT 1;

ALTER TABLE Equipments ADD CONSTRAINT FK_Equipments_AssetTypeId
    FOREIGN KEY (AssetTypeId) REFERENCES AssetTypes(Id);
ALTER TABLE Equipments ADD CONSTRAINT FK_Equipments_LocationId
    FOREIGN KEY (LocationId) REFERENCES Locations(Id);
ALTER TABLE Equipments ADD CONSTRAINT FK_Equipments_ParentEquipmentId
    FOREIGN KEY (ParentEquipmentId) REFERENCES Equipments(Id);

CREATE INDEX IX_Equipments_AssetTypeId ON Equipments(AssetTypeId) WHERE AssetTypeId IS NOT NULL;
CREATE INDEX IX_Equipments_LocationId ON Equipments(LocationId) WHERE LocationId IS NOT NULL;
CREATE INDEX IX_Equipments_ParentEquipmentId ON Equipments(ParentEquipmentId) WHERE ParentEquipmentId IS NOT NULL;
CREATE INDEX IX_Equipments_Status ON Equipments(Status) WHERE Status IS NOT NULL;
CREATE INDEX IX_Equipments_AssetCode ON Equipments(AssetCode) WHERE AssetCode IS NOT NULL;
```

---

### Migration 3: Enhance `AssetTypes` table

**Current entity:** `GRC.CalibrationManagement.AssetType` (Table: `AssetTypes`)
**Current columns:** TenantId, AssetTypeName
**Used by:** Will be used by Equipment (after enhancement)

**Add these columns:**

| New Column | Type | Nullable | Default | Purpose |
|------------|------|----------|---------|---------|
| `AssetTypeNameAr` | `nvarchar(256)` | Yes | NULL | Arabic |
| `Description` | `nvarchar(500)` | Yes | NULL | |
| `Icon` | `nvarchar(100)` | Yes | NULL | CSS icon class |
| `ParentId` | `int` | Yes | NULL | Self FK for sub-categories |
| `IsActive` | `bit` | Yes | 1 | |

**Entity changes to `AssetType.cs`:**
```csharp
// ADD these properties to existing GRC.CalibrationManagement.AssetType class:
public virtual string AssetTypeNameAr { get; set; }
public virtual string Description { get; set; }
public virtual string Icon { get; set; }
public virtual int? ParentId { get; set; }
public virtual bool IsActive { get; set; } = true;

[ForeignKey("ParentId")]
public AssetType ParentFk { get; set; }
```

**Migration SQL:**
```sql
ALTER TABLE AssetTypes ADD AssetTypeNameAr NVARCHAR(256) NULL;
ALTER TABLE AssetTypes ADD Description NVARCHAR(500) NULL;
ALTER TABLE AssetTypes ADD Icon NVARCHAR(100) NULL;
ALTER TABLE AssetTypes ADD ParentId INT NULL;
ALTER TABLE AssetTypes ADD IsActive BIT NOT NULL DEFAULT 1;

ALTER TABLE AssetTypes ADD CONSTRAINT FK_AssetTypes_ParentId
    FOREIGN KEY (ParentId) REFERENCES AssetTypes(Id);
```

---

### Migration 4: Enhance `Vendors` table

**Current entity:** `GRC.BCM.Vendor` (Table: `Vendors`)
**Current columns:** SupplierName, Services, Location, IsCritical, contacts, TaxId, VendorType
**Used by:** BCM module, will be used by CMMS PurchaseOrders

**Add these columns:**

| New Column | Type | Nullable | Default | Purpose |
|------------|------|----------|---------|---------|
| `SupplierNameAr` | `nvarchar(256)` | Yes | NULL | Arabic |
| `Website` | `nvarchar(500)` | Yes | NULL | |
| `Rating` | `int` | Yes | NULL | 1-5 stars |
| `AvgDeliveryDays` | `int` | Yes | NULL | Performance tracking |
| `PaymentTerms` | `nvarchar(256)` | Yes | NULL | e.g., "Net 30" |
| `IsActive` | `bit` | Yes | 1 | |

**Entity changes to `Vendor.cs`:**
```csharp
// ADD these properties to existing GRC.BCM.Vendor class:
public virtual string SupplierNameAr { get; set; }
public virtual string Website { get; set; }
public virtual int? Rating { get; set; }
public virtual int? AvgDeliveryDays { get; set; }
public virtual string PaymentTerms { get; set; }
public virtual bool IsActive { get; set; } = true;
```

**Migration SQL:**
```sql
ALTER TABLE Vendors ADD SupplierNameAr NVARCHAR(256) NULL;
ALTER TABLE Vendors ADD Website NVARCHAR(500) NULL;
ALTER TABLE Vendors ADD Rating INT NULL;
ALTER TABLE Vendors ADD AvgDeliveryDays INT NULL;
ALTER TABLE Vendors ADD PaymentTerms NVARCHAR(256) NULL;
ALTER TABLE Vendors ADD IsActive BIT NOT NULL DEFAULT 1;
```

---

## PART B: NEW ENTITIES FOR POWER TOOLS (15 Entities)

All entities below use:
- **Base Class:** `FullAuditedEntity`
- **IMayHaveTenant:** Yes
- **Primary Key Type:** `int`
- **Namespace:** `GRC.CMMS`

FK references to existing tables:
- `Equipment` = `GRC.CalibrationManagement.Equipment` (Table: `Equipments`)
- `Location` = `GRC.LookUps.Location` (Table: `Locations`)
- `Vendor` = `GRC.BCM.Vendor` (Table: `Vendors`)
- `User` = ABP User entity
- `OrganizationUnit` = ABP OrganizationUnit entity
- `ChecklistDetail` = `GRC.QMS.App.InternalAudit.ChecklistDetail` (Table: `ChecklistDetails`)

---

### Entity 1: `CmmsWorkOrderType`
**Table:** `CmmsWorkOrderTypes`
**Purpose:** Lookup for WO types (Corrective, Preventive, Emergency, Inspection)

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `TypeName` | `string` | Yes | 256 | |
| `TypeNameAr` | `string` | No | 256 | Arabic |
| `Description` | `string` | No | 500 | |
| `IsActive` | `bool` | Yes | - | Default: true |

**Navigations:** None

---

### Entity 2: `CmmsSparePart`
**Table:** `CmmsSpareParts`
**Purpose:** Spare parts inventory

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `Sku` | `string` | Yes | 50 | Unique part code |
| `PartName` | `string` | Yes | 256 | |
| `PartNameAr` | `string` | No | 256 | Arabic |
| `Description` | `string` | No | 500 | |
| `Category` | `string` | No | 100 | Part category |
| `QuantityOnHand` | `int` | Yes | - | Current stock |
| `MinimumQuantity` | `int` | No | - | Reorder level |
| `UnitCost` | `decimal?` | No | - | |
| `Currency` | `string` | No | 10 | e.g., "BHD" |
| `BarcodeData` | `string` | No | 256 | |
| `StorageLocation` | `string` | No | 256 | Warehouse/shelf |
| `VendorId` | `int?` | No | - | **FK -> Vendor** (BCM) preferred supplier |
| `LeadTimeDays` | `int?` | No | - | |
| `IsActive` | `bool` | Yes | - | Default: true |

**Navigation:** `VendorFk` -> `Vendor`

---

### Entity 3: `CmmsTechCertification`
**Table:** `CmmsTechCertifications`
**Purpose:** Technician qualifications and certifications

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `UserId` | `long` | Yes | - | **FK -> User** (technician) |
| `CertificationName` | `string` | Yes | 256 | |
| `CertificationNameAr` | `string` | No | 256 | Arabic |
| `IssuingAuthority` | `string` | No | 256 | |
| `CertificationNumber` | `string` | No | 100 | |
| `IssueDate` | `DateTime?` | No | - | |
| `ExpiryDate` | `DateTime?` | No | - | |
| `Status` | `int` | Yes | - | 1=Valid, 2=Expiring, 3=Expired |
| `FilePath` | `string` | No | 500 | Certificate document |
| `Notes` | `string` | No | 500 | |

**Navigation:** `UserFk` -> `User`

---

### Entity 4: `CmmsAssetMeter`
**Table:** `CmmsAssetMeters`
**Purpose:** Meter definitions per asset (Run Hours, Cycles, Temperature)

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `EquipmentId` | `int` | Yes | - | **FK -> Equipment** |
| `MeterName` | `string` | Yes | 256 | e.g., "Run Hours" |
| `Unit` | `string` | No | 50 | e.g., "Hours", "Cycles", "Celsius" |
| `CurrentReading` | `decimal?` | No | - | Latest reading |
| `LastReadingDate` | `DateTime?` | No | - | |
| `IsActive` | `bool` | Yes | - | Default: true |

**Navigation:** `EquipmentFk` -> `Equipment`

---

### Entity 5: `CmmsMaintenanceRequest`
**Table:** `CmmsMaintenanceRequests`
**Purpose:** Public portal work requests + Inspection NC bridge

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `RequestNumber` | `string` | No | 50 | Auto e.g., "REQ-001" |
| `RequesterName` | `string` | Yes | 256 | Public user name |
| `RequesterEmail` | `string` | No | 256 | |
| `RequesterPhone` | `string` | No | 50 | |
| `RequesterDepartment` | `string` | No | 256 | |
| `EquipmentId` | `int?` | No | - | **FK -> Equipment** (from QR scan) |
| `LocationId` | `int?` | No | - | **FK -> Location** |
| `ProblemType` | `int?` | No | - | 1=NotWorking, 2=Noise, 3=Leak, 4=SafetyHazard, 5=General, 6=Other |
| `Description` | `string` | Yes | 2000 | |
| `Urgency` | `int` | Yes | - | 1=Low, 2=Medium, 3=High, 4=Emergency |
| `Status` | `int` | Yes | - | 1=New, 2=Approved, 3=Rejected, 4=ConvertedToWO |
| `ImagePath` | `string` | No | 500 | Photo upload |
| `InspectionId` | `int?` | No | - | FK -> Inspection (if from NC) |
| `ReviewedByUserId` | `long?` | No | - | **FK -> User** |
| `ReviewedDate` | `DateTime?` | No | - | |
| `ReviewNotes` | `string` | No | 1000 | |
| `AccessToken` | `string` | No | 100 | For public status tracking |

**Navigations:**
- `EquipmentFk` -> `Equipment`
- `LocationFk` -> `Location`

**Note:** `CmmsWorkOrderId` FK will be added manually after CmmsWorkOrder entity is created.

---

### Entity 6: `CmmsPreventiveMaintenance`
**Table:** `CmmsPreventiveMaintenances`
**Purpose:** PM schedule definitions with nested PMs and meter triggers

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `PmName` | `string` | Yes | 256 | |
| `Description` | `string` | No | 1000 | |
| `EquipmentId` | `int?` | No | - | **FK -> Equipment** |
| `LocationId` | `int?` | No | - | **FK -> Location** |
| `AssignedToUserId` | `long?` | No | - | **FK -> User** |
| `OrganizationUnitId` | `long?` | No | - | FK -> OrganizationUnit |
| `TriggerType` | `int` | Yes | - | 1=TimeBased, 2=MeterBased, 3=Both |
| `FrequencyValue` | `int?` | No | - | e.g., 1, 3, 6 |
| `FrequencyUnit` | `int?` | No | - | 1=Day, 2=Week, 3=Month, 4=Quarter, 5=Year |
| `MeterTriggerId` | `int?` | No | - | FK -> CmmsAssetMeter (add manually after) |
| `MeterInterval` | `decimal?` | No | - | e.g., every 500 hours |
| `StartDate` | `DateTime?` | No | - | |
| `EndDate` | `DateTime?` | No | - | Null = no end |
| `NextDueDate` | `DateTime?` | No | - | Calculated |
| `LastCompletedDate` | `DateTime?` | No | - | |
| `ComplianceRate` | `decimal?` | No | - | Percentage |
| `Priority` | `int?` | No | - | 1=Low, 2=Medium, 3=High |
| `IsActive` | `bool` | Yes | - | Default: true |
| `ParentPmId` | `int?` | No | - | **Self-ref FK** (add manually - Fiix nested PMs) |
| `NestFrequencyMultiplier` | `int?` | No | - | e.g., 3 = every 3rd parent PM |
| `ChecklistId` | `int?` | No | - | FK -> ChecklistDetail (add manually) |

**Navigations:**
- `EquipmentFk` -> `Equipment`
- `LocationFk` -> `Location`

**Note:** Self-ref `ParentPmId` and `MeterTriggerId` FK added manually after generation.

---

### Entity 7: `CmmsWorkOrder`
**Table:** `CmmsWorkOrders`
**Purpose:** Main work order entity

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `WorkOrderNumber` | `string` | No | 50 | Auto e.g., "WO-2026-001" |
| `Title` | `string` | Yes | 500 | |
| `Description` | `string` | No | 2000 | |
| `CmmsWorkOrderTypeId` | `int?` | No | - | **FK -> CmmsWorkOrderType** |
| `EquipmentId` | `int?` | No | - | **FK -> Equipment** (primary asset) |
| `LocationId` | `int?` | No | - | **FK -> Location** |
| `Priority` | `int` | Yes | - | 1=Low, 2=Medium, 3=High, 4=Emergency |
| `Status` | `int` | Yes | - | 1=Open, 2=InProgress, 3=OnHold, 4=Completed, 5=Cancelled |
| `AssignedToUserId` | `long?` | No | - | **FK -> User** (technician) |
| `RequestedByUserId` | `long?` | No | - | FK -> User |
| `OrganizationUnitId` | `long?` | No | - | FK -> OrganizationUnit |
| `DueDate` | `DateTime?` | No | - | |
| `StartDate` | `DateTime?` | No | - | Actual start |
| `CompletionDate` | `DateTime?` | No | - | Actual completion |
| `EstimatedHours` | `decimal?` | No | - | |
| `ActualHours` | `decimal?` | No | - | |
| `EstimatedCost` | `decimal?` | No | - | |
| `ActualCost` | `decimal?` | No | - | |
| `FailureCode` | `string` | No | 100 | Standardized failure code |
| `CauseCode` | `string` | No | 100 | Root cause code |
| `RemedyCode` | `string` | No | 100 | Fix code |
| `CompletionNotes` | `string` | No | 2000 | |
| `CmmsPreventiveMaintenanceId` | `int?` | No | - | FK -> CmmsPreventiveMaintenance (add manually) |
| `CmmsMaintenanceRequestId` | `int?` | No | - | FK -> CmmsMaintenanceRequest (add manually) |
| `InspectionId` | `int?` | No | - | FK -> Inspection (add manually) |
| `ChecklistId` | `int?` | No | - | FK -> ChecklistDetail (add manually) |

**Navigations (in Power Tools):**
- `CmmsWorkOrderTypeFk` -> `CmmsWorkOrderType`
- `EquipmentFk` -> `Equipment`
- `LocationFk` -> `Location`

**Note:** PM, Request, Inspection, Checklist FKs added manually after generation.

---

### Entity 8: `CmmsAssetDowntime`
**Table:** `CmmsAssetDowntimes`
**Purpose:** Downtime tracking per asset

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `EquipmentId` | `int` | Yes | - | **FK -> Equipment** |
| `StartTime` | `DateTime` | Yes | - | |
| `EndTime` | `DateTime?` | No | - | Null = still down |
| `DurationMinutes` | `decimal?` | No | - | Calculated |
| `Reason` | `string` | No | 500 | |
| `CmmsWorkOrderId` | `int?` | No | - | FK -> CmmsWorkOrder (add manually) |
| `ReportedByUserId` | `long?` | No | - | **FK -> User** |

**Navigation:** `EquipmentFk` -> `Equipment`

**Note:** `CmmsWorkOrderId` FK added manually after CmmsWorkOrder exists.

---

### Entity 9: `CmmsAssetMeterReading`
**Table:** `CmmsAssetMeterReadings`
**Purpose:** Historical meter reading log

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `CmmsAssetMeterId` | `int` | Yes | - | **FK -> CmmsAssetMeter** |
| `Reading` | `decimal` | Yes | - | |
| `ReadingDate` | `DateTime` | Yes | - | |
| `RecordedByUserId` | `long?` | No | - | **FK -> User** |
| `Notes` | `string` | No | 500 | |

**Navigation:** `CmmsAssetMeterFk` -> `CmmsAssetMeter`

---

### Entity 10: `CmmsPmTask`
**Table:** `CmmsPmTasks`
**Purpose:** Task checklist items within a PM

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `CmmsPreventiveMaintenanceId` | `int` | Yes | - | **FK -> CmmsPreventiveMaintenance** |
| `TaskDescription` | `string` | Yes | 500 | |
| `SortOrder` | `int` | Yes | - | |
| `FrequencyGroup` | `string` | No | 100 | e.g., "Monthly", "Quarterly", "Annual" |
| `IsActive` | `bool` | Yes | - | Default: true |

**Navigation:** `CmmsPreventiveMaintenanceFk` -> `CmmsPreventiveMaintenance`

---

### Entity 11: `CmmsWorkOrderTask`
**Table:** `CmmsWorkOrderTasks`
**Purpose:** Checklist tasks within a work order

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `CmmsWorkOrderId` | `int` | Yes | - | **FK -> CmmsWorkOrder** |
| `TaskDescription` | `string` | Yes | 500 | |
| `SortOrder` | `int` | Yes | - | Display order |
| `IsCompleted` | `bool` | Yes | - | Default: false |
| `CompletedByUserId` | `long?` | No | - | FK -> User |
| `CompletedDate` | `DateTime?` | No | - | |
| `Notes` | `string` | No | 500 | |

**Navigation:** `CmmsWorkOrderFk` -> `CmmsWorkOrder`

---

### Entity 12: `CmmsWorkOrderPart`
**Table:** `CmmsWorkOrderParts`
**Purpose:** Parts used/reserved for a work order

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `CmmsWorkOrderId` | `int` | Yes | - | **FK -> CmmsWorkOrder** |
| `CmmsSparePartId` | `int` | Yes | - | **FK -> CmmsSparePart** |
| `QuantityUsed` | `int` | Yes | - | |
| `UnitCost` | `decimal?` | No | - | Cost at time of use |
| `TotalCost` | `decimal?` | No | - | QuantityUsed * UnitCost |

**Navigations:**
- `CmmsWorkOrderFk` -> `CmmsWorkOrder`
- `CmmsSparePartFk` -> `CmmsSparePart`

---

### Entity 13: `CmmsWorkOrderAsset`
**Table:** `CmmsWorkOrderAssets`
**Purpose:** Multi-asset work orders (junction table)

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `CmmsWorkOrderId` | `int` | Yes | - | **FK -> CmmsWorkOrder** |
| `EquipmentId` | `int` | Yes | - | **FK -> Equipment** |

**Navigations:**
- `CmmsWorkOrderFk` -> `CmmsWorkOrder`
- `EquipmentFk` -> `Equipment`

---

### Entity 14: `CmmsPurchaseOrder`
**Table:** `CmmsPurchaseOrders`
**Purpose:** Purchase orders for parts

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `PoNumber` | `string` | No | 50 | Auto e.g., "PO-2026-001" |
| `VendorId` | `int?` | No | - | **FK -> Vendor** (BCM) |
| `Status` | `int` | Yes | - | 1=Draft, 2=PendingApproval, 3=Approved, 4=Ordered, 5=PartialReceived, 6=Received, 7=Cancelled |
| `OrderDate` | `DateTime?` | No | - | |
| `ExpectedDate` | `DateTime?` | No | - | Expected delivery |
| `ReceivedDate` | `DateTime?` | No | - | Actual received |
| `SubTotal` | `decimal?` | No | - | |
| `TaxAmount` | `decimal?` | No | - | |
| `TotalAmount` | `decimal?` | No | - | |
| `Notes` | `string` | No | 1000 | |
| `RequestedByUserId` | `long?` | No | - | **FK -> User** |
| `ApprovedByUserId` | `long?` | No | - | FK -> User |
| `ApprovedDate` | `DateTime?` | No | - | |

**Navigation:** `VendorFk` -> `Vendor`

---

### Entity 15: `CmmsPurchaseOrderItem`
**Table:** `CmmsPurchaseOrderItems`
**Purpose:** Line items in a purchase order

| Property | Type | Required | MaxLength | Notes |
|----------|------|----------|-----------|-------|
| `TenantId` | `int?` | No | - | IMayHaveTenant |
| `CmmsPurchaseOrderId` | `int` | Yes | - | **FK -> CmmsPurchaseOrder** |
| `CmmsSparePartId` | `int?` | No | - | **FK -> CmmsSparePart** |
| `ItemDescription` | `string` | Yes | 256 | |
| `Quantity` | `int` | Yes | - | |
| `UnitPrice` | `decimal?` | No | - | |
| `TotalPrice` | `decimal?` | No | - | |
| `ReceivedQuantity` | `int?` | No | - | |
| `CmmsWorkOrderId` | `int?` | No | - | FK -> CmmsWorkOrder (add manually) |

**Navigations:**
- `CmmsPurchaseOrderFk` -> `CmmsPurchaseOrder`
- `CmmsSparePartFk` -> `CmmsSparePart`

---

## PART C: POWER TOOLS CREATION ORDER

### Step 1: Run EF Migrations (Part A)
```
dotnet ef migrations add EnhanceLocationsForCMMS
dotnet ef migrations add EnhanceEquipmentsForCMMS
dotnet ef migrations add EnhanceAssetTypesForCMMS
dotnet ef migrations add EnhanceVendorsForCMMS
```

### Step 2: Power Tools Round 1 (No CMMS FK dependencies)
```
1. CmmsWorkOrderType          (standalone lookup)
2. CmmsSparePart               (FK -> Vendor only)
3. CmmsTechCertification       (FK -> User only)
```

### Step 3: Power Tools Round 2 (FK to existing + Round 1)
```
4. CmmsAssetMeter              (FK -> Equipment)
5. CmmsMaintenanceRequest      (FK -> Equipment, Location)
6. CmmsPreventiveMaintenance   (FK -> Equipment, Location)
7. CmmsWorkOrder               (FK -> Equipment, Location, CmmsWorkOrderType)
8. CmmsAssetDowntime           (FK -> Equipment)
```

### Step 4: Power Tools Round 3 (FK to Round 2)
```
9.  CmmsAssetMeterReading      (FK -> CmmsAssetMeter)
10. CmmsPmTask                 (FK -> CmmsPreventiveMaintenance)
11. CmmsWorkOrderTask          (FK -> CmmsWorkOrder)
12. CmmsWorkOrderPart          (FK -> CmmsWorkOrder, CmmsSparePart)
13. CmmsWorkOrderAsset         (FK -> CmmsWorkOrder, Equipment)
14. CmmsPurchaseOrder           (FK -> Vendor)
```

### Step 5: Power Tools Round 4
```
15. CmmsPurchaseOrderItem       (FK -> CmmsPurchaseOrder, CmmsSparePart)
```

### Step 6: Manual FK Additions (after all Power Tools done)
Add these cross-entity FKs manually via migration:
```
- CmmsMaintenanceRequest.CmmsWorkOrderId -> CmmsWorkOrders.Id
- CmmsWorkOrder.CmmsPreventiveMaintenanceId -> CmmsPreventiveMaintenances.Id
- CmmsWorkOrder.CmmsMaintenanceRequestId -> CmmsMaintenanceRequests.Id
- CmmsWorkOrder.InspectionId -> Inspections.Id
- CmmsWorkOrder.ChecklistId -> ChecklistDetails.Id
- CmmsPreventiveMaintenance.ParentPmId -> CmmsPreventiveMaintenances.Id (self-ref)
- CmmsPreventiveMaintenance.MeterTriggerId -> CmmsAssetMeters.Id
- CmmsPreventiveMaintenance.ChecklistId -> ChecklistDetails.Id
- CmmsAssetDowntime.CmmsWorkOrderId -> CmmsWorkOrders.Id
- CmmsPurchaseOrderItem.CmmsWorkOrderId -> CmmsWorkOrders.Id
```

---

## PART D: AFTER POWER TOOLS - What I'll Customize

Once you generate the scaffolding, I'll handle:
1. **Location tree UI** (jsTree/Treeview) for hierarchical location management
2. **Asset profile page** with tabs (General, Meters, History, Documents, Downtime, AI)
3. **QR code generation** (qrcode.js library) + print batch
4. **Work Order Kanban board** (drag-drop between status columns)
5. **PM scheduling engine** (auto-create WOs when PM is due)
6. **CMMS Dashboard** with ApexCharts (WO stats, PM compliance, MTBF/MTTR)
7. **Inspection NC -> WO bridge** (create WO from non-conformity)
8. **Public work request portal** (no-login QR scan form)
9. **AI integration** (smart WO creation, parts suggestion, failure prediction)
10. **Arabic/RTL support** across all CMMS views
11. **Enhanced Equipment/Location index pages** (replace Power Tools basic views with tree + table layout)
12. **Meter reading inline edit** and PM trigger logic
