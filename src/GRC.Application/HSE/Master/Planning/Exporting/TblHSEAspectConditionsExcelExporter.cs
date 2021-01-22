using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEAspectConditionsExcelExporter : NpoiExcelExporterBase, ITblHSEAspectConditionsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEAspectConditionsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEAspectConditionForViewDto> tblHSEAspectConditions)
        {
            return CreateExcelPackage(
                "TblHSEAspectConditions.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEAspectConditions"));

                    AddHeader(
                        sheet,
                        L("AspectConditionName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEAspectConditions,
                        _ => _.TblHSEAspectCondition.AspectConditionName
                        );

					
					
                });
        }
    }
}
