using System.Collections.Generic;
using GRC.CalibrationManagement.Dtos;
using GRC.Dto;

namespace GRC.CalibrationManagement.Exporting
{
    public interface IEquipmentsExcelExporter
    {
        FileDto ExportToFile(List<GetEquipmentForViewDto> equipments);
    }
}