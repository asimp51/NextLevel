using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class OrganizationProcessesExcelExporter : NpoiExcelExporterBase, IOrganizationProcessesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public OrganizationProcessesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetOrganizationProcessForViewDto> organizationProcesses)
        {
            return CreateExcelPackage(
                "OrganizationProcesses.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("OrganizationProcesses"));

                    AddHeader(
                        sheet,
                        L("OrganizationProcessName")
                        );

                    AddObjects(
                        sheet, 2, organizationProcesses,
                        _ => _.OrganizationProcess.OrganizationProcessName
                        );

					
					
                });
        }
    }
}
