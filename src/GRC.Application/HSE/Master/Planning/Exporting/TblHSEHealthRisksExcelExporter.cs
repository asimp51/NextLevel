using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEHealthRisksExcelExporter : NpoiExcelExporterBase, ITblHSEHealthRisksExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEHealthRisksExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEHealthRiskForViewDto> tblHSEHealthRisks)
        {
            return CreateExcelPackage(
                "TblHSEHealthRisks.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEHealthRisks"));

                    AddHeader(
                        sheet,
                        L("HealthRisk")
                        );

                    AddObjects(
                        sheet, 2, tblHSEHealthRisks,
                        _ => _.TblHSEHealthRisk.HealthRisk
                        );

					
					
                });
        }
    }
}
