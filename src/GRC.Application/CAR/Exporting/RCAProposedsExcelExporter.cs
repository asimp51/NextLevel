using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.CAR.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.CAR.Exporting
{
    public class RCAProposedsExcelExporter : NpoiExcelExporterBase, IRCAProposedsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RCAProposedsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRCAProposedForViewDto> rcaProposeds)
        {
            return CreateExcelPackage(
                "RCAProposeds.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("RCAProposeds"));

                    AddHeader(
                        sheet,
                        (L("CorrectiveAction")) + L("NCDescription"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, rcaProposeds,
                        _ => _.CorrectiveActionNCDescription,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
