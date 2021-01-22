using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEEmergencyControlTypesExcelExporter : NpoiExcelExporterBase, ITblHSEEmergencyControlTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEEmergencyControlTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEEmergencyControlTypeForViewDto> tblHSEEmergencyControlTypes)
        {
            return CreateExcelPackage(
                "TblHSEEmergencyControlTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEEmergencyControlTypes"));

                    AddHeader(
                        sheet,
                        L("EmergencyControlTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEEmergencyControlTypes,
                        _ => _.TblHSEEmergencyControlType.EmergencyControlTypeName
                        );

					
					
                });
        }
    }
}
