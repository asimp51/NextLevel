using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.InternalAudit.Question.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.InternalAudit.Question.Exporting
{
    public class AuditQuestionsExcelExporter : NpoiExcelExporterBase, IAuditQuestionsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public AuditQuestionsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetAuditQuestionForViewDto> auditQuestions)
        {
            return CreateExcelPackage(
                "AuditQuestions.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("AuditQuestions"));

                    AddHeader(
                        sheet,
                        L("QuestionId"),
                        L("FindingId"),
                        L("Description"),
                        L("FilePath"),
                        L("ReportFinding")
                        );

                    AddObjects(
                        sheet, 2, auditQuestions,
                        _ => _.AuditQuestion.QuestionId,
                        _ => _.AuditQuestion.FindingId,
                        _ => _.AuditQuestion.Description,
                        _ => _.AuditQuestion.FilePath,
                        _ => _.AuditQuestion.ReportFinding
                        );

					
					
                });
        }
    }
}
