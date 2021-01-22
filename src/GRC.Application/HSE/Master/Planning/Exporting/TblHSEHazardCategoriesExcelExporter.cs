using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Planning.Exporting
{
    public class TblHSEHazardCategoriesExcelExporter : NpoiExcelExporterBase, ITblHSEHazardCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEHazardCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEHazardCategoryForViewDto> tblHSEHazardCategories)
        {
            return CreateExcelPackage(
                "TblHSEHazardCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEHazardCategories"));

                    AddHeader(
                        sheet,
                        L("HazardCategoryName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEHazardCategories,
                        _ => _.TblHSEHazardCategory.HazardCategoryName
                        );

					
					
                });
        }
    }
}
