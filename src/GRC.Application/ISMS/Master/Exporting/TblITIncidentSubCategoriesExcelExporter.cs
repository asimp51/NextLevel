using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ISMS.Master.Exporting
{
    public class TblITIncidentSubCategoriesExcelExporter : NpoiExcelExporterBase, ITblITIncidentSubCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblITIncidentSubCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblITIncidentSubCategoryForViewDto> tblITIncidentSubCategories)
        {
            return CreateExcelPackage(
                "TblITIncidentSubCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblITIncidentSubCategories"));

                    AddHeader(
                        sheet,
                        L("IncidentSubCategory"),
                        (L("TblITIncidentCategory")) + L("IncidentCategory")
                        );

                    AddObjects(
                        sheet, 2, tblITIncidentSubCategories,
                        _ => _.TblITIncidentSubCategory.IncidentSubCategory,
                        _ => _.TblITIncidentCategoryIncidentCategory
                        );

					
					
                });
        }
    }
}
