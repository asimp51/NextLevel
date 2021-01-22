using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEMSDSTypesExcelExporter : NpoiExcelExporterBase, ITblHSEMSDSTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEMSDSTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEMSDSTypeForViewDto> tblHSEMSDSTypes)
        {
            return CreateExcelPackage(
                "TblHSEMSDSTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEMSDSTypes"));

                    AddHeader(
                        sheet,
                        L("MSDSTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEMSDSTypes,
                        _ => _.TblHSEMSDSType.MSDSTypeName
                        );

					
					
                });
        }
    }
}
