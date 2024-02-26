using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class InternalAuditActivityDepartmentsExcelExporter : NpoiExcelExporterBase, IInternalAuditActivityDepartmentsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalAuditActivityDepartmentsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalAuditActivityDepartmentForViewDto> internalAuditActivityDepartments)
        {
            return CreateExcelPackage(
                "InternalAuditActivityDepartments.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("InternalAuditActivityDepartments"));

                    AddHeader(
                        sheet,
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("InternalAuditActivity")) + L("Description")
                        );

                    AddObjects(
                        sheet, 2, internalAuditActivityDepartments,
                        _ => _.OrganizationUnitDisplayName,
                        _ => _.InternalAuditActivityDescription
                        );

                });
        }
    }
}