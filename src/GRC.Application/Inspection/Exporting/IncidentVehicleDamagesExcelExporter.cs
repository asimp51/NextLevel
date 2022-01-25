using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentVehicleDamagesExcelExporter : NpoiExcelExporterBase, IIncidentVehicleDamagesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentVehicleDamagesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentVehicleDamageForViewDto> incidentVehicleDamages)
        {
            return CreateExcelPackage(
                "IncidentVehicleDamages.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentVehicleDamages"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("PartId"),
                        (L("IncidentVehicle")) + L("VehicleModel")
                        );

                    AddObjects(
                        sheet, 2, incidentVehicleDamages,
                        _ => _.IncidentVehicleDamage.Name,
                        _ => _.IncidentVehicleDamage.PartId,
                        _ => _.IncidentVehicleVehicleModel
                        );

					
					
                });
        }
    }
}
