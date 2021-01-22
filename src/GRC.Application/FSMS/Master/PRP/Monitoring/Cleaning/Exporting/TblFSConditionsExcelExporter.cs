using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning.Exporting
{
    public class TblFSConditionsExcelExporter : NpoiExcelExporterBase, ITblFSConditionsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblFSConditionsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblFSConditionForViewDto> tblFSConditions)
        {
            return CreateExcelPackage(
                "TblFSConditions.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblFSConditions"));

                    AddHeader(
                        sheet,
                        L("Condition")
                        );

                    AddObjects(
                        sheet, 2, tblFSConditions,
                        _ => _.TblFSCondition.Condition
                        );

					
					
                });
        }
    }
}
