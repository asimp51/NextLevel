using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.CalibrationManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.CalibrationManagement.Exporting
{
    public class CalibrationsExcelExporter : NpoiExcelExporterBase, ICalibrationsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public CalibrationsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetCalibrationForViewDto> calibrations)
        {
            return CreateExcelPackage(
                "Calibrations.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Calibrations"));

                    AddHeader(
                        sheet,
                        L("Description"),
                        L("ModelNo"),
                        L("Manufacturer"),
                        L("ManufacturerSerial"),
                        L("DateReceived"),
                        L("CurrentLocation"),
                        L("UsageFrequency"),
                        L("CalibrationFrequency"),
                        L("CalibrationMethod"),
                        L("VerificationDate"),
                        L("VerificationDoneBy"),
                        L("Result"),
                        L("CurrentStatus"),
                        L("Comments"),
                        L("NextCalibrationDate")
                        );

                    AddObjects(
                        sheet, 2, calibrations,
                        _ => _.Calibration.Description,
                        _ => _.Calibration.ModelNo,
                        _ => _.Calibration.Manufacturer,
                        _ => _.Calibration.ManufacturerSerial,
                        _ => _timeZoneConverter.Convert(_.Calibration.DateReceived, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.Calibration.CurrentLocation,
                        _ => _.Calibration.UsageFrequency,
                        _ => _.Calibration.CalibrationFrequency,
                        _ => _.Calibration.CalibrationMethod,
                        _ => _timeZoneConverter.Convert(_.Calibration.VerificationDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.Calibration.VerificationDoneBy,
                        _ => _.Calibration.Result,
                        _ => _.Calibration.CurrentStatus,
                        _ => _.Calibration.Comments,
                        _ => _timeZoneConverter.Convert(_.Calibration.NextCalibrationDate, _abpSession.TenantId, _abpSession.GetUserId())
                        );

					
					for (var i = 1; i <= calibrations.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[5], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(5);for (var i = 1; i <= calibrations.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[10], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(10);for (var i = 1; i <= calibrations.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[15], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(15);
                });
        }
    }
}
