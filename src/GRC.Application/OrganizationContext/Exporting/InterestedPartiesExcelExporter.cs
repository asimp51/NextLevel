using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class InterestedPartiesExcelExporter : NpoiExcelExporterBase, IInterestedPartiesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InterestedPartiesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInterestedPartyForViewDto> interestedParties)
        {
            return CreateExcelPackage(
                "InterestedParties.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InterestedParties"));

                    AddHeader(
                        sheet,
                        L("InterestedPartyName")
                        );

                    AddObjects(
                        sheet, 2, interestedParties,
                        _ => _.InterestedParty.InterestedPartyName
                        );

					
					
                });
        }
    }
}
