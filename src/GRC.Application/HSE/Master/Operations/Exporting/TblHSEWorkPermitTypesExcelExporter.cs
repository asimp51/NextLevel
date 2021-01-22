using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEWorkPermitTypesExcelExporter : NpoiExcelExporterBase, ITblHSEWorkPermitTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEWorkPermitTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEWorkPermitTypeForViewDto> tblHSEWorkPermitTypes)
        {
            return CreateExcelPackage(
                "TblHSEWorkPermitTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEWorkPermitTypes"));

                    AddHeader(
                        sheet,
                        L("WorkPermitTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEWorkPermitTypes,
                        _ => _.TblHSEWorkPermitType.WorkPermitTypeName
                        );

					
					
                });
        }
    }
}
