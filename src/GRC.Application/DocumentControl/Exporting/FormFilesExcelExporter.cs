using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class FormFilesExcelExporter : NpoiExcelExporterBase, IFormFilesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public FormFilesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetFormFileForViewDto> formFiles)
        {
            return CreateExcelPackage(
                "FormFiles.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("FormFiles"));

                    AddHeader(
                        sheet,
                        L("FileExtension"),
                        L("FileName"),
                        L("FileSize"),
                        L("Bytes"),
                        L("ContentType"),
                        (L("FormEntry")) + L("FormName")
                        );

                    AddObjects(
                        sheet, 2, formFiles,
                        _ => _.FormFile.FileExtension,
                        _ => _.FormFile.FileName,
                        _ => _.FormFile.FileSize,
                        _ => _.FormFile.Bytes,
                        _ => _.FormFile.ContentType,
                        _ => _.FormEntryFormName
                        );

                });
        }
    }
}