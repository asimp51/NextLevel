using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.TrainingManagement.Exporting
{
    public class TrainingRegistersExcelExporter : NpoiExcelExporterBase, ITrainingRegistersExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TrainingRegistersExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTrainingRegisterForViewDto> trainingRegisters)
        {
            return CreateExcelPackage(
                "TrainingRegisters.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("TrainingRegisters"));

                    AddHeader(
                        sheet,
                        L("Type"),
                        L("TrainerInfo"),
                        L("StartDate"),
                        L("EndDate"),
                        L("Location"),
                        L("Expiry"),
                        L("RenewalFrequency"),
                        L("Notes"),
                        L("BookingDate"),
                        L("TrainingProvider"),
                        L("SelfAssessmentId"),
                        L("ManagerAssessmentId"),
                        L("SelfNotes"),
                        L("ManagerNoted"),
                        (L("Training")) + L("Title")
                        );

                    AddObjects(
                        sheet, 2, trainingRegisters,
                        _ => _.TrainingRegister.Type,
                        _ => _.TrainingRegister.TrainerInfo,
                        _ => _timeZoneConverter.Convert(_.TrainingRegister.StartDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _timeZoneConverter.Convert(_.TrainingRegister.EndDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.TrainingRegister.Location,
                        _ => _timeZoneConverter.Convert(_.TrainingRegister.Expiry, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.TrainingRegister.RenewalFrequency,
                        _ => _.TrainingRegister.Notes,
                        _ => _timeZoneConverter.Convert(_.TrainingRegister.BookingDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.TrainingRegister.TrainingProvider,
                        _ => _.TrainingRegister.SelfAssessmentId,
                        _ => _.TrainingRegister.ManagerAssessmentId,
                        _ => _.TrainingRegister.SelfNotes,
                        _ => _.TrainingRegister.ManagerNoted,
                        _ => _.TrainingTitle
                        );

                    for (var i = 1; i <= trainingRegisters.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[3], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(3); for (var i = 1; i <= trainingRegisters.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[4], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(4); for (var i = 1; i <= trainingRegisters.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[6], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(6); for (var i = 1; i <= trainingRegisters.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[9], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(9);
                });
        }
    }
}