using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentCommentsExcelExporter : NpoiExcelExporterBase, IIncidentCommentsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentCommentsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentCommentForViewDto> incidentComments)
        {
            return CreateExcelPackage(
                "IncidentComments.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentComments"));

                    AddHeader(
                        sheet,
                        L("Comments"),
                        (L("Incident")) + L("IncidentName")
                        );

                    AddObjects(
                        sheet, 2, incidentComments,
                        _ => _.IncidentComment.Comments,
                        _ => _.IncidentIncidentName
                        );

					
					
                });
        }
    }
}
