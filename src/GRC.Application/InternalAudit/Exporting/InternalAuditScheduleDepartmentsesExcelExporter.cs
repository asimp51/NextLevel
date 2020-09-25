using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class InternalAuditScheduleDepartmentsesExcelExporter : NpoiExcelExporterBase, IInternalAuditScheduleDepartmentsesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalAuditScheduleDepartmentsesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalAuditScheduleDepartmentsForViewDto> internalAuditScheduleDepartmentses)
        {
            return CreateExcelPackage(
                "InternalAuditScheduleDepartmentses.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalAuditScheduleDepartmentses"));

                    AddHeader(
                        sheet,
                        L("InternalAuditScheduleId"),
                        L("OrganizationUnitId")
                        );

                    AddObjects(
                        sheet, 2, internalAuditScheduleDepartmentses,
                        _ => _.InternalAuditScheduleDepartments.InternalAuditScheduleId,
                        _ => _.InternalAuditScheduleDepartments.OrganizationUnitId
                        );

					
					
                });
        }
    }
}
