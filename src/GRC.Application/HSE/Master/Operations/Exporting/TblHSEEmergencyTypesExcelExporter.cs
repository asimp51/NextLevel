using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEEmergencyTypesExcelExporter : NpoiExcelExporterBase, ITblHSEEmergencyTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEEmergencyTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEEmergencyTypeForViewDto> tblHSEEmergencyTypes)
        {
            return CreateExcelPackage(
                "TblHSEEmergencyTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEEmergencyTypes"));

                    AddHeader(
                        sheet,
                        L("EmergencyTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEEmergencyTypes,
                        _ => _.TblHSEEmergencyType.EmergencyTypeName
                        );

					
					
                });
        }
    }
}
