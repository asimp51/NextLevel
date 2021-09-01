using System.Collections.Generic;
using GRC.CAR.Dtos;
using GRC.Dto;

namespace GRC.CAR.Exporting
{
    public interface IProposedActionCommunicatesExcelExporter
    {
        FileDto ExportToFile(List<GetProposedActionCommunicateForViewDto> proposedActionCommunicates);
    }
}