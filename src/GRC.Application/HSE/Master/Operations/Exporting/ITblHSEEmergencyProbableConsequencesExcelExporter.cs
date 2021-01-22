using System.Collections.Generic;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;

namespace GRC.HSE.Master.Operations.Exporting
{
    public interface ITblHSEEmergencyProbableConsequencesExcelExporter
    {
        FileDto ExportToFile(List<GetTblHSEEmergencyProbableConsequenceForViewDto> tblHSEEmergencyProbableConsequences);
    }
}