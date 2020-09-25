using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class LTMeetingTypesExcelExporter : NpoiExcelExporterBase, ILTMeetingTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public LTMeetingTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetLTMeetingTypeForViewDto> ltMeetingTypes)
        {
            return CreateExcelPackage(
                "LTMeetingTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("LTMeetingTypes"));

                    AddHeader(
                        sheet,
                        L("MeetingTypeName")
                        );

                    AddObjects(
                        sheet, 2, ltMeetingTypes,
                        _ => _.LTMeetingType.MeetingTypeName
                        );

					
					
                });
        }
    }
}
