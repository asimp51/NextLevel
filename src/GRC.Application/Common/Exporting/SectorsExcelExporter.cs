using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Common.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Common.Exporting
{
    public class SectorsExcelExporter : NpoiExcelExporterBase, ISectorsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public SectorsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetSectorForViewDto> sectors)
        {
            return CreateExcelPackage(
                "Sectors.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("Sectors"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, sectors,
                        _ => _.Sector.Title,
                        _ => _.Sector.Description
                        );

                });
        }
    }
}