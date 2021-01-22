using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEHazardConditionsExcelExporter : NpoiExcelExporterBase, ITblHSEHazardConditionsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEHazardConditionsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEHazardConditionForViewDto> tblHSEHazardConditions)
        {
            return CreateExcelPackage(
                "TblHSEHazardConditions.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEHazardConditions"));

                    AddHeader(
                        sheet,
                        L("HazardConditionName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEHazardConditions,
                        _ => _.TblHSEHazardCondition.HazardConditionName
                        );

					
					
                });
        }
    }
}
