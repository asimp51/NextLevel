using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class ChecklistSubClausesExcelExporter : NpoiExcelExporterBase, IChecklistSubClausesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ChecklistSubClausesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetChecklistSubClauseForViewDto> checklistSubClauses)
        {
            return CreateExcelPackage(
                "ChecklistSubClauses.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ChecklistSubClauses"));

                    AddHeader(
                        sheet,
                        L("SubClause"),
                        L("ChecklistMasterId")
                        );

                    AddObjects(
                        sheet, 2, checklistSubClauses,
                        _ => _.ChecklistSubClause.SubClause,
                        _ => _.ChecklistSubClause.ChecklistMasterId
                        );

					
					
                });
        }
    }
}
