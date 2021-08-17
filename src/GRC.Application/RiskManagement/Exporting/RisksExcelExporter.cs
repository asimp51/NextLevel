using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RisksExcelExporter : NpoiExcelExporterBase, IRisksExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RisksExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskForViewDto> risks)
        {
            return CreateExcelPackage(
                "Risks.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Risks"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description"),
                        L("RiskType"),
                        L("RiskScope"),
                        L("DueDate"),
                        (L("OrganizationUnit")) + L("DisplayName")
                        );

                    AddObjects(
                        sheet, 2, risks,
                        _ => _.Risk.Title,
                        _ => _.Risk.Description,
                        _ => _.Risk.RiskType,
                        _ => _.Risk.RiskScope,
                        _ => _timeZoneConverter.Convert(_.Risk.DueDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.OrganizationUnitDisplayName
                        );

					
					for (var i = 1; i <= risks.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[5], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(5);
                });
        }
    }
}
