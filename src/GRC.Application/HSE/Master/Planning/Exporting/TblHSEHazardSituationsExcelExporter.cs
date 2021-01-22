using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEHazardSituationsExcelExporter : NpoiExcelExporterBase, ITblHSEHazardSituationsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEHazardSituationsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEHazardSituationForViewDto> tblHSEHazardSituations)
        {
            return CreateExcelPackage(
                "TblHSEHazardSituations.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEHazardSituations"));

                    AddHeader(
                        sheet,
                        L("HazardSituationName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEHazardSituations,
                        _ => _.TblHSEHazardSituation.HazardSituationName
                        );

					
					
                });
        }
    }
}
