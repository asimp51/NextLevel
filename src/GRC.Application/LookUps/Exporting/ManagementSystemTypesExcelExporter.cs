using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class ManagementSystemTypesExcelExporter : NpoiExcelExporterBase, IManagementSystemTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ManagementSystemTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetManagementSystemTypeForViewDto> managementSystemTypes)
        {
            return CreateExcelPackage(
                "ManagementSystemTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ManagementSystemTypes"));

                    AddHeader(
                        sheet,
                        L("ManagementSystemName"),
                        L("ManagementSystemShortName")
                        );

                    AddObjects(
                        sheet, 2, managementSystemTypes,
                        _ => _.ManagementSystemType.ManagementSystemName,
                        _ => _.ManagementSystemType.ManagementSystemShortName
                        );

					
					
                });
        }
    }
}
