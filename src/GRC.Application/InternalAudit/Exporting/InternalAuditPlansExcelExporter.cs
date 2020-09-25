using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class InternalAuditPlansExcelExporter : NpoiExcelExporterBase, IInternalAuditPlansExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalAuditPlansExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalAuditPlanForViewDto> internalAuditPlans)
        {
            return CreateExcelPackage(
                "InternalAuditPlans.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalAuditPlans"));

                    AddHeader(
                        sheet,
                        L("InternalAuditScheduleId"),
                        L("StartDate"),
                        L("EndDate")
                        );

                    AddObjects(
                        sheet, 2, internalAuditPlans,
                        _ => _.InternalAuditPlan.InternalAuditScheduleId,
                        _ => _timeZoneConverter.Convert(_.InternalAuditPlan.StartDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _timeZoneConverter.Convert(_.InternalAuditPlan.EndDate, _abpSession.TenantId, _abpSession.GetUserId())
                        );

					
					for (var i = 1; i <= internalAuditPlans.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[2], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(2);for (var i = 1; i <= internalAuditPlans.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[3], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(3);
                });
        }
    }
}
