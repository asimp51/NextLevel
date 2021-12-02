using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Exporting
{
    public class HSESubsExcelExporter : NpoiExcelExporterBase, IHSESubsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public HSESubsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetHSESubForViewDto> hseSubs)
        {
            return CreateExcelPackage(
                "HSESubs.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("HSESubs"));

                    AddHeader(
                        sheet,
                        L("HSEMainId"),
                        L("Unit"),
                        (L("HSECategory")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, hseSubs,
                        _ => _.HSESub.HSEMainId,
                        _ => _.HSESub.Unit,
                        _ => _.HSECategoryName
                        );

					
					
                });
        }
    }
}
