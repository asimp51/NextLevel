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
                        L("ObjectiveLevelId"),
                        L("DepartmentId"),
                        L("ProcessId"),
                        L("Responsibility"),
                        L("Description"),
                        L("MonitoringId")
                        );

                    AddObjects(
                        sheet, 2, objectives,
                        _ => _.Objective.ObjectiveLevelId,
                        _ => _.Objective.OrganizationUnitId,
                        _ => _.Objective.ProcessId,
                        _ => _.Objective.UserId,
                        _ => _.Objective.Description,
                        _ => _.Objective.MonitoringFrequencyId
                        );

					
					
                });
        }
    }
}
