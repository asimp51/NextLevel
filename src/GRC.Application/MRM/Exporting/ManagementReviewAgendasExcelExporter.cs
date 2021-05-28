using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MRM.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MRM.Exporting
{
    public class ManagementReviewAgendasExcelExporter : NpoiExcelExporterBase, IManagementReviewAgendasExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ManagementReviewAgendasExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetManagementReviewAgendaForViewDto> managementReviewAgendas)
        {
            return CreateExcelPackage(
                "ManagementReviewAgendas.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ManagementReviewAgendas"));

                    AddHeader(
                        sheet,
                        L("ManagementReviewId"),
                        L("MeetingAgenda"),
                        L("Progress")
                        );

                    AddObjects(
                        sheet, 2, managementReviewAgendas,
                        _ => _.ManagementReviewAgenda.ManagementReviewId,
                        _ => _.ManagementReviewAgenda.MeetingAgenda,
                        _ => _.ManagementReviewAgenda.Progress
                        );

					
					
                });
        }
    }
}
