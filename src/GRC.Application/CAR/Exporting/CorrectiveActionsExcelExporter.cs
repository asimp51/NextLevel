using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.CAR.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.CAR.Exporting
{
    public class CorrectiveActionsExcelExporter : NpoiExcelExporterBase, ICorrectiveActionsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public CorrectiveActionsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetCorrectiveActionForViewDto> correctiveActions)
        {
            return CreateExcelPackage(
                "CorrectiveActions.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("CorrectiveActions"));

                    AddHeader(
                        sheet,
                        L("NCCategoryId"),
                        L("CustomerName"),
                        L("CustomerId"),
                        L("CustomerRepresentative"),
                        L("CustomerContact"),
                        L("CustomerEmail"),
                        L("ProcessDescription"),
                        L("ProcessLocation"),
                        L("ProductDescription"),
                        L("BatchNo"),
                        L("ProductionDate"),
                        L("DesignDescription"),
                        L("DesignFileNo"),
                        L("CurrentVersion"),
                        L("ServiceDescription"),
                        L("ServiceLocation"),
                        L("ServiceCustomer"),
                        L("DateOfService"),
                        L("FieldStaff"),
                        L("LegalIssue"),
                        L("ExternalAuthority"),
                        L("Jurisdiction"),
                        L("CaseId"),
                        L("SupplierName"),
                        L("SupplierId"),
                        L("SupplierContact"),
                        L("SupplierLocation"),
                        L("POId"),
                        L("DateofProduct"),
                        L("EquipmentName"),
                        L("EquipmentId"),
                        L("EquipmentLocation"),
                        L("EquipmentIssueType"),
                        L("HSEIssueType"),
                        L("HSEIssueSubType"),
                        L("EquipmentType"),
                        L("SupplierEmail"),
                        L("NCSubject"),
                        L("NCDescription"),
                        L("NCSignature"),
                        L("IsAccepted"),
                        L("IsAcceptedReason"),
                        L("IsReassign"),
                        L("MRSignature"),
                        L("CorrectionDueDate"),
                        L("CorrectionStatus"),
                        L("CorrectionVerificationDueDate"),
                        L("CorrectionVerificationStatus"),
                        L("InvestigationDueDate"),
                        L("InvestigationStatus"),
                        L("ReviewAndApproveDate"),
                        L("ReviewAndApproveStatus"),
                        L("CorrectiveDate"),
                        L("CorrectiveStatus"),
                        L("ReviewAndVerificationDate"),
                        L("ReviewAndVerificationStatus"),
                        L("CorrectionDescription"),
                        L("CorrectionImplementationDate"),
                        L("CorrectionSingature"),
                        L("ReviewAndVerficationDescription"),
                        L("ReviewAndVerficationDate"),
                        L("ReviewAndVerficationSignature"),
                        L("InvestigationDescription"),
                        L("RCAMethod"),
                        L("IsConclusion"),
                        L("ConclusionReason"),
                        L("CorrectiveDescription"),
                        L("IsProposedRequired"),
                        L("StaffSelection"),
                        L("RCADate"),
                        L("RCASignature"),
                        L("IsReviewAndApproved"),
                        L("ReviewAndApprovedSignature"),
                        L("CorrectiveActionId"),
                        L("CorrectiveActionComments"),
                        L("CorrectiveActionSignature"),
                        L("CorrectiveActionDate"),
                        L("IsRequired"),
                        L("IsConcerned"),
                        L("IsNotified"),
                        L("IsEffective"),
                        L("ActionSignature"),
                        (L("NCSource")) + L("Name"),
                        (L("InternalAuditSchedule")) + L("AuditPurpose"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("DocumentManagement")) + L("DocumentName"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("User")) + L("Name"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("OrganizationUnit")) + L("DisplayName")
                        );

                    AddObjects(
                        sheet, 2, correctiveActions,
                        _ => _.CorrectiveAction.NCCategoryId,
                        _ => _.CorrectiveAction.CustomerName,
                        _ => _.CorrectiveAction.CustomerId,
                        _ => _.CorrectiveAction.CustomerRepresentative,
                        _ => _.CorrectiveAction.CustomerContact,
                        _ => _.CorrectiveAction.CustomerEmail,
                        _ => _.CorrectiveAction.ProcessDescription,
                        _ => _.CorrectiveAction.ProcessLocation,
                        _ => _.CorrectiveAction.ProductDescription,
                        _ => _.CorrectiveAction.BatchNo,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.ProductionDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.DesignDescription,
                        _ => _.CorrectiveAction.DesignFileNo,
                        _ => _.CorrectiveAction.CurrentVersion,
                        _ => _.CorrectiveAction.ServiceDescription,
                        _ => _.CorrectiveAction.ServiceLocation,
                        _ => _.CorrectiveAction.ServiceCustomer,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.DateOfService, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.FieldStaff,
                        _ => _.CorrectiveAction.LegalIssue,
                        _ => _.CorrectiveAction.ExternalAuthority,
                        _ => _.CorrectiveAction.Jurisdiction,
                        _ => _.CorrectiveAction.CaseId,
                        _ => _.CorrectiveAction.SupplierName,
                        _ => _.CorrectiveAction.SupplierId,
                        _ => _.CorrectiveAction.SupplierContact,
                        _ => _.CorrectiveAction.SupplierLocation,
                        _ => _.CorrectiveAction.POId,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.DateofProduct, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.EquipmentName,
                        _ => _.CorrectiveAction.EquipmentId,
                        _ => _.CorrectiveAction.EquipmentLocation,
                        _ => _.CorrectiveAction.EquipmentIssueType,
                        _ => _.CorrectiveAction.HSEIssueType,
                        _ => _.CorrectiveAction.HSEIssueSubType,
                        _ => _.CorrectiveAction.EquipmentType,
                        _ => _.CorrectiveAction.SupplierEmail,
                        _ => _.CorrectiveAction.NCSubject,
                        _ => _.CorrectiveAction.NCDescription,
                        _ => _.CorrectiveAction.NCSignature,
                        _ => _.CorrectiveAction.IsAccepted,
                        _ => _.CorrectiveAction.IsAcceptedReason,
                        _ => _.CorrectiveAction.IsReassign,
                        _ => _.CorrectiveAction.MRSignature,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.CorrectionDueDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.CorrectionStatus,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.CorrectionVerificationDueDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.CorrectionVerificationStatus,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.InvestigationDueDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.InvestigationStatus,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.ReviewAndApproveDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.ReviewAndApproveStatus,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.CorrectiveDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.CorrectiveStatus,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.ReviewAndVerificationDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.ReviewAndVerificationStatus,
                        _ => _.CorrectiveAction.CorrectionDescription,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.CorrectionImplementationDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.CorrectionSingature,
                        _ => _.CorrectiveAction.ReviewAndVerficationDescription,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.ReviewAndVerficationDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.ReviewAndVerficationSignature,
                        _ => _.CorrectiveAction.InvestigationDescription,
                        _ => _.CorrectiveAction.RCAMethod,
                        _ => _.CorrectiveAction.IsConclusion,
                        _ => _.CorrectiveAction.ConclusionReason,
                        _ => _.CorrectiveAction.CorrectiveDescription,
                        _ => _.CorrectiveAction.IsProposedRequired,
                        _ => _.CorrectiveAction.StaffSelection,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.RCADate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.RCASignature,
                        _ => _.CorrectiveAction.IsReviewAndApproved,
                        _ => _.CorrectiveAction.ReviewAndApprovedSignature,
                        _ => _.CorrectiveAction.CorrectiveActionId,
                        _ => _.CorrectiveAction.CorrectiveActionComments,
                        _ => _.CorrectiveAction.CorrectiveActionSignature,
                        _ => _timeZoneConverter.Convert(_.CorrectiveAction.CorrectiveActionDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.CorrectiveAction.IsRequired,
                        _ => _.CorrectiveAction.IsConcerned,
                        _ => _.CorrectiveAction.IsNotified,
                        _ => _.CorrectiveAction.IsEffective,
                        _ => _.CorrectiveAction.ActionSignature,
                        _ => _.NCSourceName,
                        _ => _.InternalAuditScheduleAuditPurpose,
                        _ => _.OrganizationUnitDisplayName,
                        _ => _.DocumentManagementDocumentName,
                        _ => _.OrganizationUnitDisplayName2,
                        _ => _.UserName,
                        _ => _.OrganizationUnitDisplayName3,
                        _ => _.UserName2,
                        _ => _.UserName3,
                        _ => _.UserName4,
                        _ => _.UserName5,
                        _ => _.UserName6,
                        _ => _.UserName7,
                        _ => _.UserName8,
                        _ => _.UserName9,
                        _ => _.UserName10,
                        _ => _.UserName11,
                        _ => _.UserName12,
                        _ => _.UserName13,
                        _ => _.UserName14,
                        _ => _.OrganizationUnitDisplayName4
                        );

					
					for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[11], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(11);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[18], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(18);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[29], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(29);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[45], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(45);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[47], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(47);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[49], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(49);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[51], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(51);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[53], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(53);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[55], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(55);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[58], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(58);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[61], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(61);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[70], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(70);for (var i = 1; i <= correctiveActions.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[77], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(77);
                });
        }
    }
}
