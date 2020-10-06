using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class ChecklistQuestionOrganizationProcessesExcelExporter : NpoiExcelExporterBase, IChecklistQuestionOrganizationProcessesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ChecklistQuestionOrganizationProcessesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetChecklistQuestionOrganizationProcessForViewDto> checklistQuestionOrganizationProcesses)
        {
            return CreateExcelPackage(
                "ChecklistQuestionOrganizationProcesses.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ChecklistQuestionOrganizationProcesses"));

                    AddHeader(
                        sheet,
                        L("ChecklistQuestionId"),
                        L("OrganizationProcessId")
                        );

                    AddObjects(
                        sheet, 2, checklistQuestionOrganizationProcesses,
                        _ => _.ChecklistQuestionOrganizationProcess.ChecklistQuestionId,
                        _ => _.ChecklistQuestionOrganizationProcess.OrganizationProcessId
                        );

					
					
                });
        }
    }
}
