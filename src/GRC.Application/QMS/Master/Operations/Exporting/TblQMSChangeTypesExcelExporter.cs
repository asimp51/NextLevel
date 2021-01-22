using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.Operations.Exporting
{
    public class TblQMSChangeTypesExcelExporter : NpoiExcelExporterBase, ITblQMSChangeTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSChangeTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSChangeTypeForViewDto> tblQMSChangeTypes)
        {
            return CreateExcelPackage(
                "TblQMSChangeTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSChangeTypes"));

                    AddHeader(
                        sheet,
                        L("ChangeTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSChangeTypes,
                        _ => _.TblQMSChangeType.ChangeTypeName
                        );

					
					
                });
        }
    }
}
