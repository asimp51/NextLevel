using System.Collections.Generic;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;

namespace GRC.HSE.Master.WasteManagement.Exporting
{
    public interface ITblHSEWaterWasteAdditionalControlsExcelExporter
    {
        FileDto ExportToFile(List<GetTblHSEWaterWasteAdditionalControlForViewDto> tblHSEWaterWasteAdditionalControls);
    }
}