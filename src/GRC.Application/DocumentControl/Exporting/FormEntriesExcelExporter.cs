using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class FormEntriesExcelExporter : NpoiExcelExporterBase, IFormEntriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public FormEntriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetFormEntryForViewDto> formEntries)
        {
            return CreateExcelPackage(
                "FormEntries.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("FormEntries"));

                    AddHeader(
                        sheet,
                        L("JsonData"),
                        (L("FormBuilder")) + L("FormName")
                        );

                    AddObjects(
                        sheet, 2, formEntries,
                        _ => _.FormEntry.JsonData,
                        _ => _.FormBuilderFormName
                        );

                });
        }
    }
}