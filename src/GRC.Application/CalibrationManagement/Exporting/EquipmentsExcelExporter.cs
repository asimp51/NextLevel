using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.CalibrationManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.CalibrationManagement.Exporting
{
    public class EquipmentsExcelExporter : NpoiExcelExporterBase, IEquipmentsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public EquipmentsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetEquipmentForViewDto> equipments)
        {
            return CreateExcelPackage(
                "Equipments.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Equipments"));

                    AddHeader(
                        sheet,
                        L("EquipmentName"),
                        L("ModelNo"),
                        L("ManufacturerName"),
                        L("Location"),
                        L("ManufacturerSerial"),
                        L("PurchaseDate")
                        );

                    AddObjects(
                        sheet, 2, equipments,
                        _ => _.Equipment.EquipmentName,
                        _ => _.Equipment.ModelNo,
                        _ => _.Equipment.ManufacturerName,
                        _ => _.Equipment.Location,
                        _ => _.Equipment.ManufacturerSerial,
                        _ => _timeZoneConverter.Convert(_.Equipment.PurchaseDate, _abpSession.TenantId, _abpSession.GetUserId())
                        );

					
					for (var i = 1; i <= equipments.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[6], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(6);
                });
        }
    }
}
