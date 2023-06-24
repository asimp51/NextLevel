using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class FormBuildersExcelExporter : NpoiExcelExporterBase, IFormBuildersExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public FormBuildersExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetFormBuilderForViewDto> formBuilders)
        {
            return CreateExcelPackage(
                "FormBuilders.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("FormBuilders"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Description"),
                        L("JsonData"),
                        L("IsApproved"),
                        (L("OrganizationUnit")) + L("DisplayName")
                        );

                    AddObjects(
                        sheet, 2, formBuilders,
                        _ => _.FormBuilder.FormName,
                        _ => _.FormBuilder.FormDescription,
                        _ => _.FormBuilder.JsonData,
                        _ => _.FormBuilder.IsApproved,
                        _ => _.OrganizationUnitDisplayName
                        );

                });
        }
    }
}