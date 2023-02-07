using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Common.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Common.Exporting
{
    public class ApplicationRemindersExcelExporter : NpoiExcelExporterBase, IApplicationRemindersExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ApplicationRemindersExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetApplicationReminderForViewDto> applicationReminders)
        {
            return CreateExcelPackage(
                "ApplicationReminders.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ApplicationReminders"));

                    AddHeader(
                        sheet,
                        L("ReminderDate"),
                        L("Message"),
                        L("IsSingle"),
                        L("RecordId"),
                        L("ModuleId"),
                        L("Email"),
                        (L("TblTeam")) + L("TeamName")
                        );

                    AddObjects(
                        sheet, 2, applicationReminders,
                        _ => _timeZoneConverter.Convert(_.ApplicationReminder.ReminderDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.ApplicationReminder.Message,
                        _ => _.ApplicationReminder.IsSingle,
                        _ => _.ApplicationReminder.RecordId,
                        _ => _.ApplicationReminder.ModuleId,
                        _ => _.ApplicationReminder.Email,
                        _ => _.TblTeamTeamName
                        );

					
					for (var i = 1; i <= applicationReminders.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[1], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(1);
                });
        }
    }
}
