using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEEnvironmentalImpactsExcelExporter : NpoiExcelExporterBase, ITblHSEEnvironmentalImpactsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEEnvironmentalImpactsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEEnvironmentalImpactForViewDto> tblHSEEnvironmentalImpacts)
        {
            return CreateExcelPackage(
                "TblHSEEnvironmentalImpacts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEEnvironmentalImpacts"));

                    AddHeader(
                        sheet,
                        L("EnvironmentalImpactName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEEnvironmentalImpacts,
                        _ => _.TblHSEEnvironmentalImpact.EnvironmentalImpactName
                        );

					
					
                });
        }
    }
}
