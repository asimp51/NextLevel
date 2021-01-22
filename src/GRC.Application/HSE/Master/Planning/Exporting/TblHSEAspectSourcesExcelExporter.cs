using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEAspectSourcesExcelExporter : NpoiExcelExporterBase, ITblHSEAspectSourcesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEAspectSourcesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEAspectSourceForViewDto> tblHSEAspectSources)
        {
            return CreateExcelPackage(
                "TblHSEAspectSources.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEAspectSources"));

                    AddHeader(
                        sheet,
                        L("AspectSourceName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEAspectSources,
                        _ => _.TblHSEAspectSource.AspectSourceName
                        );

					
					
                });
        }
    }
}
