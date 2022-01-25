using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentVehiclesExcelExporter : NpoiExcelExporterBase, IIncidentVehiclesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentVehiclesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentVehicleForViewDto> incidentVehicles)
        {
            return CreateExcelPackage(
                "IncidentVehicles.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentVehicles"));

                    AddHeader(
                        sheet,
                        L("VehicleMake"),
                        L("VehicleModel"),
                        L("VehicleRegistration"),
                        L("VehicleColor"),
                        L("VehicleVIN"),
                        L("DriverName"),
                        L("LicenseNo"),
                        (L("Incident")) + L("IncidentName")
                        );

                    AddObjects(
                        sheet, 2, incidentVehicles,
                        _ => _.IncidentVehicle.VehicleMake,
                        _ => _.IncidentVehicle.VehicleModel,
                        _ => _.IncidentVehicle.VehicleRegistration,
                        _ => _.IncidentVehicle.VehicleColor,
                        _ => _.IncidentVehicle.VehicleVIN,
                        _ => _.IncidentVehicle.DriverName,
                        _ => _.IncidentVehicle.LicenseNo,
                        _ => _.IncidentIncidentName
                        );

					
					
                });
        }
    }
}
