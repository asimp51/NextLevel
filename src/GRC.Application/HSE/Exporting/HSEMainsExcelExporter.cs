using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Exporting
{
    public class HSEMainsExcelExporter : NpoiExcelExporterBase, IHSEMainsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public HSEMainsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetHSEMainForViewDto> hseMains)
        {
            return CreateExcelPackage(
                "HSEMains.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("HSEMains"));

                    AddHeader(
                        sheet,
                        L("ReportingPeriod"),
                        (L("HSESite")) + L("SiteName")
                        );

                    AddObjects(
                        sheet, 2, hseMains,
                        _ => _timeZoneConverter.Convert(_.HSEMain.ReportingPeriod, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.HSESiteSiteName
                        );

					
					for (var i = 1; i <= hseMains.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[1], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(1);
                });
        }
    }
}
