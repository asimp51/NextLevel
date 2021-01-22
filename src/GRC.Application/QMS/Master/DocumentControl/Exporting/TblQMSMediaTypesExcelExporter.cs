using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.DocumentControl.Exporting
{
    public class TblQMSMediaTypesExcelExporter : NpoiExcelExporterBase, ITblQMSMediaTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSMediaTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSMediaTypeForViewDto> tblQMSMediaTypes)
        {
            return CreateExcelPackage(
                "TblQMSMediaTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSMediaTypes"));

                    AddHeader(
                        sheet,
                        L("MediaTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSMediaTypes,
                        _ => _.TblQMSMediaType.MediaTypeName
                        );

					
					
                });
        }
    }
}
