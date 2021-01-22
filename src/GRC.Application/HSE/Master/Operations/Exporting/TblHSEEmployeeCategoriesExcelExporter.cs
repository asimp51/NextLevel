using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEEmployeeCategoriesExcelExporter : NpoiExcelExporterBase, ITblHSEEmployeeCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEEmployeeCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEEmployeeCategoryForViewDto> tblHSEEmployeeCategories)
        {
            return CreateExcelPackage(
                "TblHSEEmployeeCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEEmployeeCategories"));

                    AddHeader(
                        sheet,
                        L("EmployeeCategoryName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEEmployeeCategories,
                        _ => _.TblHSEEmployeeCategory.EmployeeCategoryName
                        );

					
					
                });
        }
    }
}
