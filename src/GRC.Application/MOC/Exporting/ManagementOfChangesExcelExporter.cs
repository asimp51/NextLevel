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
                        L("ChangeType"),
                        L("ChangeSource"),
                        L("OtherChange"),
                        L("OtherSource"),
                        L("Description"),
                        L("IsRisk"),
                        L("ModuleId"),
                        L("ModuleName"),
                        L("RecordId"),
                        L("IsApproved"),
                        L("Signature"),
                        L("IsImplemented"),
                        L("ImplementationDate"),
                        L("ImplementeeSignature"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, managementOfChanges,
                        _ => _.ManagementOfChange.ChangeType,
                        _ => _.ManagementOfChange.ChangeSource,
                        _ => _.ManagementOfChange.OtherChange,
                        _ => _.ManagementOfChange.OtherSource,
                        _ => _.ManagementOfChange.Description,
                        _ => _.ManagementOfChange.IsRisk,
                        _ => _.ManagementOfChange.ModuleId,
                        _ => _.ManagementOfChange.ModuleName,
                        _ => _.ManagementOfChange.RecordId,
                        _ => _.ManagementOfChange.IsApproved,
                        _ => _.ManagementOfChange.Signature,
                        _ => _.ManagementOfChange.IsImplemented,
                        _ => _timeZoneConverter.Convert(_.ManagementOfChange.ImplementationDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.ManagementOfChange.ImplementeeSignature,
                        _ => _.OrganizationUnitDisplayName,
                        _ => _.UserName,
                        _ => _.UserName2
                        );

					
					for (var i = 1; i <= managementOfChanges.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[13], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(13);
                });
        }
    }
}
