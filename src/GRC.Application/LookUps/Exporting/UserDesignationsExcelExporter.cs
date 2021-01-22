using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class UserDesignationsExcelExporter : NpoiExcelExporterBase, IUserDesignationsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public UserDesignationsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetUserDesignationForViewDto> userDesignations)
        {
            return CreateExcelPackage(
                "UserDesignations.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("UserDesignations"));

                    AddHeader(
                        sheet,
                        (L("LTDesignation")) + L("DesignationTitle"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, userDesignations,
                        _ => _.LTDesignationDesignationTitle,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
