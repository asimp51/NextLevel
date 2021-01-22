using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.DocumentControl.Exporting
{
    public class TblQMSDisposalMethodsExcelExporter : NpoiExcelExporterBase, ITblQMSDisposalMethodsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSDisposalMethodsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSDisposalMethodForViewDto> tblQMSDisposalMethods)
        {
            return CreateExcelPackage(
                "TblQMSDisposalMethods.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSDisposalMethods"));

                    AddHeader(
                        sheet,
                        L("DisposalMethodName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSDisposalMethods,
                        _ => _.TblQMSDisposalMethod.DisposalMethodName
                        );

					
					
                });
        }
    }
}
