using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.OrganizationContext.Exporting
{
    public class TblQMSIssueTypesExcelExporter : NpoiExcelExporterBase, ITblQMSIssueTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSIssueTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSIssueTypeForViewDto> tblQMSIssueTypes)
        {
            return CreateExcelPackage(
                "TblQMSIssueTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSIssueTypes"));

                    AddHeader(
                        sheet,
                        L("IssueTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSIssueTypes,
                        _ => _.TblQMSIssueType.IssueTypeName
                        );

					
					
                });
        }
    }
}
