using System.Collections.Generic;
using GRC.QMS.InternalAudit.Question.Dtos;
using GRC.Dto;

namespace GRC.QMS.InternalAudit.Question.Exporting
{
    public interface IAuditQuestionsExcelExporter
    {
        FileDto ExportToFile(List<GetAuditQuestionForViewDto> auditQuestions);
    }
}