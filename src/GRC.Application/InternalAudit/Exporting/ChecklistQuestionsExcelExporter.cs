using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class ChecklistQuestionsExcelExporter : NpoiExcelExporterBase, IChecklistQuestionsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ChecklistQuestionsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetChecklistQuestionForViewDto> checklistQuestions)
        {
            return CreateExcelPackage(
                "ChecklistQuestions.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ChecklistQuestions"));

                    AddHeader(
                        sheet,
                        L("ChecklistMasterId"),
                        L("Question"),
                        L("ClauseNo")
                        );

                    AddObjects(
                        sheet, 2, checklistQuestions,
                        _ => _.ChecklistQuestion.ChecklistMasterId,
                        _ => _.ChecklistQuestion.Question,
                        _ => _.ChecklistQuestion.ClauseNo
                        );

					
					
                });
        }
    }
}
