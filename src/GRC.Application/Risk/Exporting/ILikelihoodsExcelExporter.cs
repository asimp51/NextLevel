using System.Collections.Generic;
using GRC.Risk.Dtos;
using GRC.Dto;

namespace GRC.Risk.Exporting
{
    public interface ILikelihoodsExcelExporter
    {
        FileDto ExportToFile(List<GetLikelihoodForViewDto> likelihoods);
    }
}