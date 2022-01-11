using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class BodyPartsExcelExporter : NpoiExcelExporterBase, IBodyPartsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public BodyPartsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetBodyPartForViewDto> bodyParts)
        {
            return CreateExcelPackage(
                "BodyParts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("BodyParts"));

                    AddHeader(
                        sheet,
                        L("BodyName")
                        );

                    AddObjects(
                        sheet, 2, bodyParts,
                        _ => _.BodyPart.BodyName
                        );

					
					
                });
        }
    }
}
