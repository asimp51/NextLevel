using System.Collections.Generic;
using GRC.CalibrationManagement.Dtos;
using GRC.Dto;

namespace GRC.CalibrationManagement.Exporting
{
    public interface IAssetTypesExcelExporter
    {
        FileDto ExportToFile(List<GetAssetTypeForViewDto> assetTypes);
    }
}