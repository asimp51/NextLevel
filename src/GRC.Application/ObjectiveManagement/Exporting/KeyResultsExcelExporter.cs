using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class KeyResultsExcelExporter : NpoiExcelExporterBase, IKeyResultsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public KeyResultsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetKeyResultForViewDto> keyResults)
        {
            return CreateExcelPackage(
                "KeyResults.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("KeyResults"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("ResultType"),
                        L("ResultTypeName"),
                        L("StartValue"),
                        L("TargetValue"),
                        (L("User")) + L("Name"),
                        (L("Objective")) + L("Description")
                        );

                    AddObjects(
                        sheet, 2, keyResults,
                        _ => _.KeyResult.Title,
                        _ => _.KeyResult.ResultType,
                        _ => _.KeyResult.ResultTypeName,
                        _ => _.KeyResult.StartValue,
                        _ => _.KeyResult.TargetValue,
                        _ => _.UserName,
                        _ => _.ObjectiveDescription
                        );

					
					
                });
        }
    }
}
