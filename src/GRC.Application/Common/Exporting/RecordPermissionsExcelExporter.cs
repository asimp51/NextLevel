using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Common.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Common.Exporting
{
    public class RecordPermissionsExcelExporter : NpoiExcelExporterBase, IRecordPermissionsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RecordPermissionsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRecordPermissionForViewDto> recordPermissions)
        {
            return CreateExcelPackage(
                "RecordPermissions.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("RecordPermissions"));

                    AddHeader(
                        sheet,
                        L("RecordId"),
                        L("ModuleId"),
                        L("View"),
                        L("Edit"),
                        L("Create"),
                        L("Delete"),
                        L("NotifiedUsers"),
                        L("Filled"),
                        L("Edited"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, recordPermissions,
                        _ => _.RecordPermission.RecordId,
                        _ => _.RecordPermission.ModuleId,
                        _ => _.RecordPermission.View,
                        _ => _.RecordPermission.Edit,
                        _ => _.RecordPermission.Create,
                        _ => _.RecordPermission.Delete,
                        _ => _.RecordPermission.NotifiedUsers,
                        _ => _.RecordPermission.Filled,
                        _ => _.RecordPermission.Edited,
                        _ => _.UserName
                        );

                });
        }
    }
}