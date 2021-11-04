using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class DocumentActivitiesExcelExporter : NpoiExcelExporterBase, IDocumentActivitiesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public DocumentActivitiesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetDocumentActivityForViewDto> documentActivities)
        {
            return CreateExcelPackage(
                "DocumentActivities.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("DocumentActivities"));

                    AddHeader(
                        sheet,
                        L("Activity"),
                        L("ResponsibilityName"),
                        L("Records"),
                        L("Controls"),
                        L("FilePath"),
                        L("SubSectionNo"),
                        (L("DocumentProcess")) + L("ProcessName"),
                        (L("LTDesignation")) + L("DesignationTitle")
                        );

                    AddObjects(
                        sheet, 2, documentActivities,
                        _ => _.DocumentActivity.Activity,
                        _ => _.DocumentActivity.ResponsibilityName,
                        _ => _.DocumentActivity.Records,
                        _ => _.DocumentActivity.Controls,
                        _ => _.DocumentActivity.FilePath,
                        _ => _.DocumentActivity.SubSectionNo,
                        _ => _.DocumentProcessProcessName,
                        _ => _.LTDesignationDesignationTitle
                        );

					
					
                });
        }
    }
}
