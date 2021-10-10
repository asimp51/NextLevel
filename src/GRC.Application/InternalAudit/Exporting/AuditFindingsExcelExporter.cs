using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class AuditFindingsExcelExporter : NpoiExcelExporterBase, IAuditFindingsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public AuditFindingsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetAuditFindingForViewDto> auditFindings)
        {
            return CreateExcelPackage(
                "AuditFindings.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("AuditFindings"));

                    AddHeader(
                        sheet,
                        L("Standard"),
                        L("Requirement"),
                        L("Finding"),
                        L("Evidence"),
                        L("FilePath"),
                        L("Classification"),
                        L("InternalAuditPlanId"),
                        (L("ChecklistQuestion")) + L("Question"),
                        (L("OrganizationProcess")) + L("OrganizationProcessName"),
                        (L("OrganizationUnit")) + L("DisplayName")
                        );

                    AddObjects(
                        sheet, 2, auditFindings,
                        _ => _.AuditFinding.Standard,
                        _ => _.AuditFinding.Requirement,
                        _ => _.AuditFinding.Finding,
                        _ => _.AuditFinding.Evidence,
                        _ => _.AuditFinding.FilePath,
                        _ => _.AuditFinding.Classification,
                        _ => _.AuditFinding.InternalAuditPlanId,
                        _ => _.ChecklistQuestionQuestion,
                        _ => _.OrganizationProcessOrganizationProcessName,
                        _ => _.OrganizationUnitDisplayName
                        );

					
					
                });
        }
    }
}
