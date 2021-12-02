using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.CAR.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.CAR.Exporting
{
    public class FiveWhiesExcelExporter : NpoiExcelExporterBase, IFiveWhiesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public FiveWhiesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetFiveWhyForViewDto> fiveWhies)
        {
            return CreateExcelPackage(
                "FiveWhies.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("FiveWhies"));

                    AddHeader(
                        sheet,
                        L("Question"),
                        L("ParentId"),
                        L("Code"),
                        L("Color")
                        );

                    AddObjects(
                        sheet, 2, fiveWhies,
                        _ => _.FiveWhy.Question,
                        _ => _.FiveWhy.ParentId,
                        _ => _.FiveWhy.Code,
                        _ => _.FiveWhy.Color
                        );

					
					
                });
        }
    }
}
