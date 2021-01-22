using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEAspectSituationsExcelExporter : NpoiExcelExporterBase, ITblHSEAspectSituationsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEAspectSituationsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEAspectSituationForViewDto> tblHSEAspectSituations)
        {
            return CreateExcelPackage(
                "TblHSEAspectSituations.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEAspectSituations"));

                    AddHeader(
                        sheet,
                        L("AspectSituationName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEAspectSituations,
                        _ => _.TblHSEAspectSituation.AspectSituationName
                        );

					
					
                });
        }
    }
}
