using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEEnvironmentalAspectsExcelExporter : NpoiExcelExporterBase, ITblHSEEnvironmentalAspectsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEEnvironmentalAspectsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEEnvironmentalAspectForViewDto> tblHSEEnvironmentalAspects)
        {
            return CreateExcelPackage(
                "TblHSEEnvironmentalAspects.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEEnvironmentalAspects"));

                    AddHeader(
                        sheet,
                        L("EnvironmentalAspectName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEEnvironmentalAspects,
                        _ => _.TblHSEEnvironmentalAspect.EnvironmentalAspectName
                        );

					
					
                });
        }
    }
}
