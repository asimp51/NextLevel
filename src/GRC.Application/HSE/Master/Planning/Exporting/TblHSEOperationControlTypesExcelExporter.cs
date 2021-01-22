using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEOperationControlTypesExcelExporter : NpoiExcelExporterBase, ITblHSEOperationControlTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEOperationControlTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEOperationControlTypeForViewDto> tblHSEOperationControlTypes)
        {
            return CreateExcelPackage(
                "TblHSEOperationControlTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEOperationControlTypes"));

                    AddHeader(
                        sheet,
                        L("OperationControlTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEOperationControlTypes,
                        _ => _.TblHSEOperationControlType.OperationControlTypeName
                        );

					
					
                });
        }
    }
}
