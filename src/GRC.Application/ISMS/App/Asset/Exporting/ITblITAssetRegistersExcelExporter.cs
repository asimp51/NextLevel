using System.Collections.Generic;
using GRC.ISMS.App.Asset.Dtos;
using GRC.Dto;

namespace GRC.ISMS.App.Asset.Exporting
{
    public interface ITblITAssetRegistersExcelExporter
    {
        FileDto ExportToFile(List<GetTblITAssetRegisterForViewDto> tblITAssetRegisters);
    }
}