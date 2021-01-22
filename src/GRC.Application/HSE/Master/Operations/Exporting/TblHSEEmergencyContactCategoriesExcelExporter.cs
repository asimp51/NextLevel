using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEEmergencyContactCategoriesExcelExporter : NpoiExcelExporterBase, ITblHSEEmergencyContactCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEEmergencyContactCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEEmergencyContactCategoryForViewDto> tblHSEEmergencyContactCategories)
        {
            return CreateExcelPackage(
                "TblHSEEmergencyContactCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEEmergencyContactCategories"));

                    AddHeader(
                        sheet,
                        L("EmergencyContactCategoryName"),
                        L("IsActive")
                        );

                    AddObjects(
                        sheet, 2, tblHSEEmergencyContactCategories,
                        _ => _.TblHSEEmergencyContactCategory.EmergencyContactCategoryName,
                        _ => _.TblHSEEmergencyContactCategory.IsActive
                        );

					
					
                });
        }
    }
}
