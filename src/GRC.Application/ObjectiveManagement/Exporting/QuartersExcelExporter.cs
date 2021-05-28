using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class QuartersExcelExporter : NpoiExcelExporterBase, IQuartersExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public QuartersExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetQuarterForViewDto> quarters)
        {
            return CreateExcelPackage(
                "Quarters.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Quarters"));

                    AddHeader(
                        sheet,
                        L("Name")
                        );

                    AddObjects(
                        sheet, 2, quarters,
                        _ => _.Quarter.Name
                        );

					
					
                });
        }
    }
}
