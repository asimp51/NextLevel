using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class LTDesignationsExcelExporter : NpoiExcelExporterBase, ILTDesignationsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public LTDesignationsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetLTDesignationForViewDto> ltDesignations)
        {
            return CreateExcelPackage(
                "LTDesignations.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("LTDesignations"));

                    AddHeader(
                        sheet,
                        L("DesignationTitle"),
                        L("ParentId")
                        );

                    AddObjects(
                        sheet, 2, ltDesignations,
                        _ => _.LTDesignation.DesignationTitle,
                        _ => _.LTDesignation.ParentId
                        );

					
					
                });
        }
    }
}
