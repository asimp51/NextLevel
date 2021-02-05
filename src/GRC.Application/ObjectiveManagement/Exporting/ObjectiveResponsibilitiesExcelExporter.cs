using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class ObjectiveResponsibilitiesExcelExporter : NpoiExcelExporterBase, IObjectiveResponsibilitiesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ObjectiveResponsibilitiesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetObjectiveResponsibilityForViewDto> objectiveResponsibilities)
        {
            return CreateExcelPackage(
                "ObjectiveResponsibilities.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ObjectiveResponsibilities"));

                    AddHeader(
                        sheet,
                        (L("Objective")) + L("Description"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, objectiveResponsibilities,
                        _ => _.ObjectiveDescription,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
