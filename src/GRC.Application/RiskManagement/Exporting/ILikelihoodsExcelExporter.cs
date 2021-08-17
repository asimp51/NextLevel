using System.Collections.Generic;
using GRC.RiskManagement.Dtos;
using GRC.Dto;

namespace GRC.RiskManagement.Exporting
{
    public interface ILikelihoodsExcelExporter
    {
        FileDto ExportToFile(List<GetLikelihoodForViewDto> likelihoods);
    }
}