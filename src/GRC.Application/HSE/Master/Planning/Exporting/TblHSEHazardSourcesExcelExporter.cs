using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEHazardSourcesExcelExporter : NpoiExcelExporterBase, ITblHSEHazardSourcesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEHazardSourcesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEHazardSourceForViewDto> tblHSEHazardSources)
        {
            return CreateExcelPackage(
                "TblHSEHazardSources.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEHazardSources"));

                    AddHeader(
                        sheet,
                        L("HazardSourceName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEHazardSources,
                        _ => _.TblHSEHazardSource.HazardSourceName
                        );

					
					
                });
        }
    }
}
