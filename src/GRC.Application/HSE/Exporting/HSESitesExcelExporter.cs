using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Exporting
{
    public class HSESitesExcelExporter : NpoiExcelExporterBase, IHSESitesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public HSESitesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetHSESiteForViewDto> hseSites)
        {
            return CreateExcelPackage(
                "HSESites.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("HSESites"));

                    AddHeader(
                        sheet,
                        L("SiteName"),
                        L("Location"),
                        L("FileName"),
                        L("FileExtension"),
                        L("FilePath"),
                        L("FileSize")
                        );

                    AddObjects(
                        sheet, 2, hseSites,
                        _ => _.HSESite.SiteName,
                        _ => _.HSESite.Location,
                        _ => _.HSESite.FileName,
                        _ => _.HSESite.FileExtension,
                        _ => _.HSESite.FilePath,
                        _ => _.HSESite.FileSize
                        );

					
					
                });
        }
    }
}
