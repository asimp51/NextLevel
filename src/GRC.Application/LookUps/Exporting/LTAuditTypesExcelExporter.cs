using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
 //   public class LTAuditTypesExcelExporter : NpoiExcelExporterBase, ILTAuditTypesExcelExporter
 //   {

 //       private readonly ITimeZoneConverter _timeZoneConverter;
 //       private readonly IAbpSession _abpSession;

 //       public LTAuditTypesExcelExporter(
 //           ITimeZoneConverter timeZoneConverter,
 //           IAbpSession abpSession,
	//		ITempFileCacheManager tempFileCacheManager) :  
	//base(tempFileCacheManager)
 //       {
 //           _timeZoneConverter = timeZoneConverter;
 //           _abpSession = abpSession;
 //       }

 //       //public FileDto ExportToFile(List<GetLTAuditTypeForViewDto> ltAuditTypes)
 //       //{
 //       //    return CreateExcelPackage(
 //       //        "LTAuditTypes.xlsx",
 //       //        excelPackage =>
 //       //        {
                    
 //       //            var sheet = excelPackage.CreateSheet(L("LTAuditTypes"));

 //       //            AddHeader(
 //       //                sheet,
 //       //                L("AuditTypeName")
 //       //                );

 //       //            AddObjects(
 //       //                sheet, 2, ltAuditTypes,
 //       //                _ => _.LTAuditType.
 //       //                );

					
					
 //       //        });
 //       //}
 //   }
}
