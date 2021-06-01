using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class ObjectivesExcelExporter : NpoiExcelExporterBase, IObjectivesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ObjectivesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetObjectiveForViewDto> objectives)
        {
            return CreateExcelPackage(
                "Objectives.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Objectives"));

                    AddHeader(
                        sheet,
                        L("Description"),
                        L("IsArchieve"),
                        L("Score"),
                        L("ObjectivePeriod"),
                        (L("ObjectiveLevel")) + L("LevelName"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("User")) + L("Name"),
                        (L("LTMonitoringFrequency")) + L("FrequencyName"),
                        (L("LTProcess")) + L("ProcessName")
                        );

                    AddObjects(
                        sheet, 2, objectives,
                        _ => _.Objective.Description,
                        _ => _.Objective.IsArchieve,
                        _ => _.Objective.Score,
                        _ => _.Objective.ObjectivePeriod,
                        _ => _.ObjectiveLevelLevelName,
                        _ => _.OrganizationUnitDisplayName,
                        _ => _.UserName,
                        _ => _.LTMonitoringFrequencyFrequencyName,
                        _ => _.LTProcessProcessName
                        );

					
					
                });
        }
    }
}
