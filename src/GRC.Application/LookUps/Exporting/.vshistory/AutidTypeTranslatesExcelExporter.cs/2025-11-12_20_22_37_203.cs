using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class AutidTypeTranslatesExcelExporter : NpoiExcelExporterBase, IAutidTypeTranslatesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public AutidTypeTranslatesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetAutidTypeTranslateForViewDto> autidTypeTranslates)
        {
            return CreateExcelPackage(
                "AutidTypeTranslates.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("AutidTypeTranslates"));

                    AddHeader(
                        sheet,
                        L("AuditTypeName"),
                        L("LanguageCode"),
                        L("Description"),
                        (L("LTAuditType")) + L("AuditTypeName")
                        );

                    AddObjects(
                        sheet, 2, autidTypeTranslates,
                        _ => _.AutidTypeTranslate.AuditTypeName,
                        _ => _.AutidTypeTranslate.LanguageCode,
                        _ => _.AutidTypeTranslate.Description,
                        _ => _.LTAuditTypeAuditTypeName
                        );

                });
        }
    }
}