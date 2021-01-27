using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class ChecklistMastersExcelExporter : NpoiExcelExporterBase, IChecklistMastersExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ChecklistMastersExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetChecklistMasterForViewDto> checklistMasters)
        {
            return CreateExcelPackage(
                "ChecklistMasters.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ChecklistMasters"));

                    AddHeader(
                        sheet,
                        L("MainClauseTitle"),
                        L("ManagementSystemTypeId"),
                        L("ChecklistDetailId")
                        );

                    AddObjects(
                        sheet, 2, checklistMasters,
                        _ => _.ChecklistMaster.MainClauseTitle,
                        _ => _.ChecklistMaster.ManagementSystemTypeId,
                        _ => _.ChecklistMaster.ChecklistDetailId
                        );

					
					
                });
        }
    }
}
