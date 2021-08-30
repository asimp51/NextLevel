using System.Collections.Generic;
using GRC.CAR.Dtos;
using GRC.Dto;

namespace GRC.CAR.Exporting
{
    public interface IRCAProposedsExcelExporter
    {
        FileDto ExportToFile(List<GetRCAProposedForViewDto> rcaProposeds);
    }
}