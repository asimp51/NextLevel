using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class ManagementReviewParticipantsExcelExporter : NpoiExcelExporterBase, IManagementReviewParticipantsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ManagementReviewParticipantsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetManagementReviewParticipantForViewDto> managementReviewParticipants)
        {
            return CreateExcelPackage(
                "ManagementReviewParticipants.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ManagementReviewParticipants"));

                    AddHeader(
                        sheet,
                        L("ManagementReviewId"),
                        L("ParticipantId")
                        );

                    AddObjects(
                        sheet, 2, managementReviewParticipants,
                        _ => _.ManagementReviewParticipant.ManagementReviewId,
                        _ => _.ManagementReviewParticipant.ParticipantId
                        );

					
					
                });
        }
    }
}
