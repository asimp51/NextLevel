using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class ObjectiveLevelsExcelExporter : NpoiExcelExporterBase, IObjectiveLevelsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ObjectiveLevelsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetObjectiveLevelForViewDto> objectiveLevels)
        {
            return CreateExcelPackage(
                "ObjectiveLevels.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ObjectiveLevels"));

                    AddHeader(
                        sheet
                        );

                    AddObjects(
                        sheet, 2, objectiveLevels
                        );

					
					
                });
        }
    }
}
