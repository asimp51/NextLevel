using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class LocationsExcelExporter : NpoiExcelExporterBase, ILocationsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public LocationsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetLocationForViewDto> locations)
        {
            return CreateExcelPackage(
                "Locations.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("Locations"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description"),
                        L("Address")
                        );

                    AddObjects(
                        sheet, 2, locations,
                        _ => _.Location.Title,
                        _ => _.Location.Description,
                        _ => _.Location.Address
                        );

                });
        }
    }
}