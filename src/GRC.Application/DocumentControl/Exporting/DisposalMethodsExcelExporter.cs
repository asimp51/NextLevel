using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class DisposalMethodsExcelExporter : NpoiExcelExporterBase, IDisposalMethodsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public DisposalMethodsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetDisposalMethodForViewDto> disposalMethods)
        {
            return CreateExcelPackage(
                "DisposalMethods.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("DisposalMethods"));

                    AddHeader(
                        sheet,
                        L("DisposalMethodName")
                        );

                    AddObjects(
                        sheet, 2, disposalMethods,
                        _ => _.DisposalMethod.DisposalMethodName
                        );

					
					
                });
        }
    }
}
