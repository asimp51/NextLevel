using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEHazardSubCategoriesExcelExporter : NpoiExcelExporterBase, ITblHSEHazardSubCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEHazardSubCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEHazardSubCategoryForViewDto> tblHSEHazardSubCategories)
        {
            return CreateExcelPackage(
                "TblHSEHazardSubCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEHazardSubCategories"));

                    AddHeader(
                        sheet,
                        L("HazardSubCategoryName"),
                        (L("TblHSEHazardCategory")) + L("HazardCategoryName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEHazardSubCategories,
                        _ => _.TblHSEHazardSubCategory.HazardSubCategoryName,
                        _ => _.TblHSEHazardCategoryHazardCategoryName
                        );

					
					
                });
        }
    }
}
