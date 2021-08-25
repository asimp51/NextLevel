using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Test.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Test.Exporting
{
    public class TestersExcelExporter : NpoiExcelExporterBase, ITestersExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TestersExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTesterForViewDto> testers)
        {
            return CreateExcelPackage(
                "Testers.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Testers"));

                    AddHeader(
                        sheet,
                        L("Description"),
                        L("Color"),
                        L("Code"),
                        L("ParentId")
                        );

                    AddObjects(
                        sheet, 2, testers,
                        _ => _.Tester.Description,
                        _ => _.Tester.Color,
                        _ => _.Tester.Code,
                        _ => _.Tester.ParentId
                        );

					
					
                });
        }
    }
}
