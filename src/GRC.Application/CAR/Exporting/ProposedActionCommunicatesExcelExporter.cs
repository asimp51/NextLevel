using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.CAR.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.CAR.Exporting
{
    public class ProposedActionCommunicatesExcelExporter : NpoiExcelExporterBase, IProposedActionCommunicatesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProposedActionCommunicatesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProposedActionCommunicateForViewDto> proposedActionCommunicates)
        {
            return CreateExcelPackage(
                "ProposedActionCommunicates.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ProposedActionCommunicates"));

                    AddHeader(
                        sheet,
                        (L("CorrectiveAction")) + L("NCDescription"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, proposedActionCommunicates,
                        _ => _.CorrectiveActionNCDescription,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
