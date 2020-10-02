using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class MediaTypesExcelExporter : NpoiExcelExporterBase, IMediaTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public MediaTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetMediaTypeForViewDto> mediaTypes)
        {
            return CreateExcelPackage(
                "MediaTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("MediaTypes"));

                    AddHeader(
                        sheet,
                        L("MediaTypeName")
                        );

                    AddObjects(
                        sheet, 2, mediaTypes,
                        _ => _.MediaType.MediaTypeName
                        );

					
					
                });
        }
    }
}
