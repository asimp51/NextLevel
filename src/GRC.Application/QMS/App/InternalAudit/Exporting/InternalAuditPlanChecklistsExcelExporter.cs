using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.App.InternalAudit.Exporting
{
    public class InternalAuditPlanChecklistsExcelExporter : NpoiExcelExporterBase, IInternalAuditPlanChecklistsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalAuditPlanChecklistsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalAuditPlanChecklistForViewDto> internalAuditPlanChecklists)
        {
            return CreateExcelPackage(
                "InternalAuditPlanChecklists.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalAuditPlanChecklists"));

                    AddHeader(
                        sheet,
                        L("InternalAuditPlanId"),
                        L("ChecklistId")
                        );

                    AddObjects(
                        sheet, 2, internalAuditPlanChecklists,
                        _ => _.InternalAuditPlanChecklist.InternalAuditPlanId,
                        _ => _.InternalAuditPlanChecklist.ChecklistId
                        );

					
					
                });
        }
    }
}
