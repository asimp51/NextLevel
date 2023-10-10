using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MOC.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MOC.Exporting
{
    public class ManagementOfChangesExcelExporter : NpoiExcelExporterBase, IManagementOfChangesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ManagementOfChangesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetManagementOfChangeForViewDto> managementOfChanges)
        {
            return CreateExcelPackage(
                "ManagementOfChanges.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("ManagementOfChanges"));

                    AddHeader(
                        sheet,
                        L("ChangeSource"),
                        L("Description"),
                        L("IsRisk"),
                        L("ModuleId"),
                        L("ModuleName"),
                        L("RecordId"),
                        L("IsApproved"),
                        L("Signature"),
                        L("ImplementationDate"),
                        L("ImplementeeSignature"),
                        L("MOCCode"),
                        L("MitigationAction"),
                        L("IsCustomer"),
                        L("CustomerEmails"),
                        L("IsDocumentModified"),
                        L("IsPersonnelTrained"),
                        L("IsCustomerNotified"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("TypeOfChange")) + L("Title"),
                        (L("OrganizationUnit")) + L("DisplayName")
                        );

                    AddObjects(
                        sheet, 2, managementOfChanges,
                        _ => _.ManagementOfChange.ChangeSource,
                        _ => _.ManagementOfChange.Description,
                        _ => _.ManagementOfChange.IsRisk,
                        _ => _.ManagementOfChange.ModuleId,
                        _ => _.ManagementOfChange.ModuleName,
                        _ => _.ManagementOfChange.RecordId,
                        _ => _.ManagementOfChange.IsApproved,
                        _ => _.ManagementOfChange.Signature,
                        _ => _timeZoneConverter.Convert(_.ManagementOfChange.ImplementationDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.ManagementOfChange.ImplementeeSignature,
                        _ => _.ManagementOfChange.AutoCode,
                        _ => _.ManagementOfChange.MitigationAction,
                        _ => _.ManagementOfChange.IsCustomer,
                        _ => _.ManagementOfChange.CustomerEmails,
                        _ => _.ManagementOfChange.IsDocumentModified,
                        _ => _.ManagementOfChange.IsPersonnelTrained,
                        _ => _.ManagementOfChange.IsCustomerNotified,
                        _ => _.UserName,
                        _ => _.UserName2,
                        _ => _.TypeOfChangeTitle,
                        _ => _.OrganizationUnitDisplayName
                        );

                    for (var i = 1; i <= managementOfChanges.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[9], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(9);
                });
        }
    }
}