using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEIncidentCategoriesExcelExporter : NpoiExcelExporterBase, ITblHSEIncidentCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEIncidentCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEIncidentCategoryForViewDto> tblHSEIncidentCategories)
        {
            return CreateExcelPackage(
                "TblHSEIncidentCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEIncidentCategories"));

                    AddHeader(
                        sheet,
                        L("IncidentCategoryName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEIncidentCategories,
                        _ => _.TblHSEIncidentCategory.IncidentCategoryName
                        );

					
					
                });
        }
    }
}
