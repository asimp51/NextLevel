using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class InternalAuditSchedulesExcelExporter : NpoiExcelExporterBase, IInternalAuditSchedulesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalAuditSchedulesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalAuditScheduleForViewDto> internalAuditSchedules)
        {
            return CreateExcelPackage(
                "InternalAuditSchedules.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalAuditSchedules"));

                    AddHeader(
                        sheet,
                        L("AuditTypeId"),
                        L("AuditLocation"),
                        L("AuditPurpose"),
                        L("CustomerId"),
                        L("Date"),
                        L("OrganizationName"),
                        L("SupplierId")
                        );

                    AddObjects(
                        sheet, 2, internalAuditSchedules,
                        _ => _.InternalAuditSchedule.AuditTypeId,
                        _ => _.InternalAuditSchedule.AuditLocation,
                        _ => _.InternalAuditSchedule.AuditPurpose,
                        _ => _.InternalAuditSchedule.CustomerId,
                        _ => _timeZoneConverter.Convert(_.InternalAuditSchedule.Date, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.InternalAuditSchedule.OrganizationName,
                        _ => _.InternalAuditSchedule.SupplierId
                        );

					
					for (var i = 1; i <= internalAuditSchedules.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[5], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(5);
                });
        }
    }
}
