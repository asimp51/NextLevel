using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEEmergencyProbableOccurrencesExcelExporter : NpoiExcelExporterBase, ITblHSEEmergencyProbableOccurrencesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEEmergencyProbableOccurrencesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEEmergencyProbableOccurrenceForViewDto> tblHSEEmergencyProbableOccurrences)
        {
            return CreateExcelPackage(
                "TblHSEEmergencyProbableOccurrences.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEEmergencyProbableOccurrences"));

                    AddHeader(
                        sheet,
                        L("EmergencyProbableOccurrenceName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEEmergencyProbableOccurrences,
                        _ => _.TblHSEEmergencyProbableOccurrence.EmergencyProbableOccurrenceName
                        );

					
					
                });
        }
    }
}
