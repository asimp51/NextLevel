using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class InternalAuditActivitiesExcelExporter : NpoiExcelExporterBase, IInternalAuditActivitiesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalAuditActivitiesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalAuditActivityForViewDto> internalAuditActivities)
        {
            return CreateExcelPackage(
                "InternalAuditActivities.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalAuditActivities"));

                    AddHeader(
                        sheet,
                        L("StartTime"),
                        L("EndTime"),
                        L("Description"),
                        L("InternalAuditPlanId")
                        );

                    AddObjects(
                        sheet, 2, internalAuditActivities,
                    //    _ => _timeZoneConverter.Convert(_.InternalAuditActivity.StartTime, _abpSession.TenantId, _abpSession.GetUserId()),
                      //  _ => _timeZoneConverter.Convert(_.InternalAuditActivity.EndTime, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.InternalAuditActivity.Description,
                        _ => _.InternalAuditActivity.InternalAuditPlanId
                        );

					
					for (var i = 1; i <= internalAuditActivities.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[1], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(1);for (var i = 1; i <= internalAuditActivities.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[2], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(2);
                });
        }
    }
}
