using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class RequiredResousesExcelExporter : NpoiExcelExporterBase, IRequiredResousesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RequiredResousesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRequiredResouseForViewDto> requiredResouses)
        {
            return CreateExcelPackage(
                "RequiredResouses.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("RequiredResouses"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, requiredResouses,
                        _ => _.RequiredResouse.Title,
                        _ => _.RequiredResouse.Description
                        );

					
					
                });
        }
    }
}
