using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ISMS.Master.Exporting
{
    public class TblITIncidentCategoriesExcelExporter : NpoiExcelExporterBase, ITblITIncidentCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblITIncidentCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblITIncidentCategoryForViewDto> tblITIncidentCategories)
        {
            return CreateExcelPackage(
                "TblITIncidentCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblITIncidentCategories"));

                    AddHeader(
                        sheet,
                        L("IncidentCategory")
                        );

                    AddObjects(
                        sheet, 2, tblITIncidentCategories,
                        _ => _.TblITIncidentCategory.IncidentCategory
                        );

					
					
                });
        }
    }
}
