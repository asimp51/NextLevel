using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class RecordGroupTypesExcelExporter : NpoiExcelExporterBase, IRecordGroupTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RecordGroupTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRecordGroupTypeForViewDto> recordGroupTypes)
        {
            return CreateExcelPackage(
                "RecordGroupTypes.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("RecordGroupTypes"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, recordGroupTypes,
                        _ => _.RecordGroupType.Name,
                        _ => _.RecordGroupType.Description
                        );

                });
        }
    }
}