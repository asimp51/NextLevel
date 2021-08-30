using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.CAR.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.CAR.Exporting
{
    public class CorrectiveActionCommunicatesExcelExporter : NpoiExcelExporterBase, ICorrectiveActionCommunicatesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public CorrectiveActionCommunicatesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetCorrectiveActionCommunicateForViewDto> correctiveActionCommunicates)
        {
            return CreateExcelPackage(
                "CorrectiveActionCommunicates.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("CorrectiveActionCommunicates"));

                    AddHeader(
                        sheet,
                        (L("User")) + L("Name"),
                        (L("CorrectiveAction")) + L("NCDescription")
                        );

                    AddObjects(
                        sheet, 2, correctiveActionCommunicates,
                        _ => _.UserName,
                        _ => _.CorrectiveActionNCDescription
                        );

					
					
                });
        }
    }
}
