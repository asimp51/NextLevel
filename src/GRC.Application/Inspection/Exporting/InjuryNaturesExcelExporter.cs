using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class InjuryNaturesExcelExporter : NpoiExcelExporterBase, IInjuryNaturesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InjuryNaturesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInjuryNatureForViewDto> injuryNatures)
        {
            return CreateExcelPackage(
                "InjuryNatures.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InjuryNatures"));

                    AddHeader(
                        sheet,
                        L("InjuryNature"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, injuryNatures,
                        _ => _.InjuryNature.InjuryNatureName,
                        _ => _.InjuryNature.Description
                        );

					
					
                });
        }
    }
}
