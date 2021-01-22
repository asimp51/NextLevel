using System.Collections.Generic;
using GRC.QMS.Master.Audit.Dtos;
using GRC.Dto;

namespace GRC.QMS.Master.Audit.Exporting
{
    public interface ITblQMSAuditCriteriasExcelExporter
    {
        FileDto ExportToFile(List<GetTblQMSAuditCriteriaForViewDto> tblQMSAuditCriterias);
    }
}