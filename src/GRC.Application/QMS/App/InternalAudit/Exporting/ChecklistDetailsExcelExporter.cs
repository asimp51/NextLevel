using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.App.InternalAudit.Exporting
{
    public class ChecklistDetailsExcelExporter : NpoiExcelExporterBase, IChecklistDetailsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ChecklistDetailsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetChecklistDetailForViewDto> checklistDetails)
        {
            return CreateExcelPackage(
                "ChecklistDetails.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ChecklistDetails"));

                    AddHeader(
                        sheet,
                        L("ChecklistName"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, checklistDetails,
                        _ => _.ChecklistDetail.ChecklistName,
                        _ => _.ChecklistDetail.Description
                        );

					
					
                });
        }
    }
}
