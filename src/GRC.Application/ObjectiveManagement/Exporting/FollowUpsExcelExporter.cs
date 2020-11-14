using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class FollowUpsExcelExporter : NpoiExcelExporterBase, IFollowUpsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public FollowUpsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetFollowUpForViewDto> followUps)
        {
            return CreateExcelPackage(
                "FollowUps.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("FollowUps"));

                    AddHeader(
                        sheet,
                        L("ObjectiveId"),
                        L("Comments"),
                        L("FilePath"),
                        L("NextFollowUpDate"),
                        L("CommentedBy"),
                        L("Progress")
                        );

                    AddObjects(
                        sheet, 2, followUps,
                        _ => _.FollowUp.ObjectiveId,
                        _ => _.FollowUp.Comments,
                        _ => _.FollowUp.FilePath,
                        _ => _timeZoneConverter.Convert(_.FollowUp.NextFollowUpDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.FollowUp.CommentedBy,
                        _ => _.FollowUp.Progress
                        );

					
					for (var i = 1; i <= followUps.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[4], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(4);
                });
        }
    }
}
