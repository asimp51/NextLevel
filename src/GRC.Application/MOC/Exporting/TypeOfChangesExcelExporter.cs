using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MOC.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MOC.Exporting
{
    public class TypeOfChangesExcelExporter : NpoiExcelExporterBase, ITypeOfChangesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TypeOfChangesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTypeOfChangeForViewDto> typeOfChanges)
        {
            return CreateExcelPackage(
                "TypeOfChanges.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("TypeOfChanges"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, typeOfChanges,
                        _ => _.TypeOfChange.Title,
                        _ => _.TypeOfChange.Description
                        );

                });
        }
    }
}