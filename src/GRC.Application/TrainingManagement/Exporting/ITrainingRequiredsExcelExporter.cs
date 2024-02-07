using System.Collections.Generic;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;

namespace GRC.TrainingManagement.Exporting
{
    public interface ITrainingRequiredsExcelExporter
    {
        FileDto ExportToFile(List<GetTrainingRequiredForViewDto> trainingRequireds);
    }
}