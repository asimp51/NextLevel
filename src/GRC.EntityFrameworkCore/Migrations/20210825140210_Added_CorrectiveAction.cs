using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GRC.Migrations
{
    public partial class Added_CorrectiveAction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CorrectiveActions",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(nullable: false),
                    CreatorUserId = table.Column<long>(nullable: true),
                    LastModificationTime = table.Column<DateTime>(nullable: true),
                    LastModifierUserId = table.Column<long>(nullable: true),
                    IsDeleted = table.Column<bool>(nullable: false),
                    DeleterUserId = table.Column<long>(nullable: true),
                    DeletionTime = table.Column<DateTime>(nullable: true),
                    TenantId = table.Column<int>(nullable: true),
                    NCCategoryId = table.Column<int>(nullable: true),
                    CustomerName = table.Column<string>(nullable: true),
                    CustomerId = table.Column<int>(nullable: true),
                    CustomerRepresentative = table.Column<string>(nullable: true),
                    CustomerContact = table.Column<string>(nullable: true),
                    CustomerEmail = table.Column<string>(nullable: true),
                    ProcessDescription = table.Column<string>(nullable: true),
                    ProcessLocation = table.Column<string>(nullable: true),
                    ProductDescription = table.Column<string>(nullable: true),
                    BatchNo = table.Column<string>(nullable: true),
                    ProductionDate = table.Column<DateTime>(nullable: true),
                    DesignDescription = table.Column<string>(nullable: true),
                    DesignFileNo = table.Column<string>(nullable: true),
                    CurrentVersion = table.Column<string>(nullable: true),
                    ServiceDescription = table.Column<string>(nullable: true),
                    ServiceLocation = table.Column<string>(nullable: true),
                    ServiceCustomer = table.Column<string>(nullable: true),
                    DateOfService = table.Column<DateTime>(nullable: true),
                    FieldStaff = table.Column<string>(nullable: true),
                    LegalIssue = table.Column<string>(nullable: true),
                    ExternalAuthority = table.Column<string>(nullable: true),
                    Jurisdiction = table.Column<string>(nullable: true),
                    CaseId = table.Column<string>(nullable: true),
                    SupplierName = table.Column<string>(nullable: true),
                    SupplierId = table.Column<int>(nullable: true),
                    SupplierContact = table.Column<string>(nullable: true),
                    SupplierLocation = table.Column<string>(nullable: true),
                    POId = table.Column<string>(nullable: true),
                    DateofProduct = table.Column<DateTime>(nullable: true),
                    EquipmentName = table.Column<string>(nullable: true),
                    EquipmentId = table.Column<string>(nullable: true),
                    EquipmentLocation = table.Column<string>(nullable: true),
                    EquipmentIssueType = table.Column<int>(nullable: true),
                    HSEIssueType = table.Column<int>(nullable: true),
                    HSEIssueSubType = table.Column<int>(nullable: true),
                    EquipmentType = table.Column<int>(nullable: true),
                    SupplierEmail = table.Column<string>(nullable: true),
                    NCSubject = table.Column<string>(nullable: true),
                    NCDescription = table.Column<string>(nullable: true),
                    NCSignature = table.Column<string>(nullable: true),
                    IsAccepted = table.Column<bool>(nullable: false),
                    IsAcceptedReason = table.Column<string>(nullable: true),
                    IsReassign = table.Column<bool>(nullable: false),
                    MRSignature = table.Column<string>(nullable: true),
                    CorrectionDueDate = table.Column<DateTime>(nullable: true),
                    CorrectionStatus = table.Column<int>(nullable: true),
                    CorrectionVerificationDueDate = table.Column<DateTime>(nullable: true),
                    CorrectionVerificationStatus = table.Column<int>(nullable: true),
                    InvestigationDueDate = table.Column<DateTime>(nullable: true),
                    InvestigationStatus = table.Column<int>(nullable: true),
                    ReviewAndApproveDate = table.Column<DateTime>(nullable: true),
                    ReviewAndApproveStatus = table.Column<int>(nullable: true),
                    CorrectiveDate = table.Column<DateTime>(nullable: true),
                    CorrectiveStatus = table.Column<int>(nullable: true),
                    ReviewAndVerificationDate = table.Column<DateTime>(nullable: true),
                    ReviewAndVerificationStatus = table.Column<int>(nullable: true),
                    CorrectionDescription = table.Column<string>(nullable: true),
                    CorrectionImplementationDate = table.Column<DateTime>(nullable: true),
                    CorrectionSingature = table.Column<string>(nullable: true),
                    ReviewAndVerficationDescription = table.Column<string>(nullable: true),
                    ReviewAndVerficationDate = table.Column<DateTime>(nullable: true),
                    ReviewAndVerficationSignature = table.Column<string>(nullable: true),
                    InvestigationDescription = table.Column<string>(nullable: true),
                    RCAMethod = table.Column<int>(nullable: true),
                    IsConclusion = table.Column<bool>(nullable: false),
                    ConclusionReason = table.Column<string>(nullable: true),
                    CorrectiveDescription = table.Column<string>(nullable: true),
                    IsProposedRequired = table.Column<bool>(nullable: false),
                    StaffSelection = table.Column<int>(nullable: true),
                    RCADate = table.Column<DateTime>(nullable: true),
                    RCASignature = table.Column<string>(nullable: true),
                    IsReviewAndApproved = table.Column<bool>(nullable: false),
                    ReviewAndApprovedSignature = table.Column<string>(nullable: true),
                    CorrectiveActionId = table.Column<int>(nullable: true),
                    CorrectiveActionComments = table.Column<string>(nullable: true),
                    CorrectiveActionSignature = table.Column<string>(nullable: true),
                    CorrectiveActionDate = table.Column<DateTime>(nullable: true),
                    IsRequired = table.Column<bool>(nullable: false),
                    IsConcerned = table.Column<bool>(nullable: false),
                    IsNotified = table.Column<bool>(nullable: false),
                    IsEffective = table.Column<bool>(nullable: false),
                    ActionSignature = table.Column<string>(nullable: true),
                    NCSourceId = table.Column<int>(nullable: true),
                    OrganizationUnitId = table.Column<long>(nullable: true),
                    InternalAuditScheduleId = table.Column<int>(nullable: true),
                    ProductionOrganizationUnitId = table.Column<long>(nullable: true),
                    DocumentManagementId = table.Column<int>(nullable: true),
                    EquipmentOrganizationUnitId = table.Column<long>(nullable: true),
                    HRUserId = table.Column<long>(nullable: true),
                    NCOrganizationUnitId = table.Column<long>(nullable: true),
                    ReassignUserId = table.Column<long>(nullable: true),
                    CorrectionAssignedTo = table.Column<long>(nullable: true),
                    CorrectionVerificationUserID = table.Column<long>(nullable: true),
                    InvestigationUserId = table.Column<long>(nullable: true),
                    ReviewAndApproveUserId = table.Column<long>(nullable: true),
                    CorrectiveUserId = table.Column<long>(nullable: true),
                    ReviewAndVerificationUserId = table.Column<long>(nullable: true),
                    CorrectionActionTakekById = table.Column<long>(nullable: true),
                    ReviewAndVerficationUserId = table.Column<long>(nullable: true),
                    ReviewAndApprovedById = table.Column<long>(nullable: true),
                    CorrectiveActionById = table.Column<long>(nullable: true),
                    SentbackUserId = table.Column<long>(nullable: true),
                    ActionVerfiedUserId = table.Column<long>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CorrectiveActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_ActionVerfiedUserId",
                        column: x => x.ActionVerfiedUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_CorrectionActionTakekById",
                        column: x => x.CorrectionActionTakekById,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_CorrectionAssignedTo",
                        column: x => x.CorrectionAssignedTo,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_CorrectionVerificationUserID",
                        column: x => x.CorrectionVerificationUserID,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_CorrectiveActionById",
                        column: x => x.CorrectiveActionById,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_CorrectiveUserId",
                        column: x => x.CorrectiveUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_DocumentManagements_DocumentManagementId",
                        column: x => x.DocumentManagementId,
                        principalTable: "DocumentManagements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpOrganizationUnits_EquipmentOrganizationUnitId",
                        column: x => x.EquipmentOrganizationUnitId,
                        principalTable: "AbpOrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_HRUserId",
                        column: x => x.HRUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_InternalAuditSchedules_InternalAuditScheduleId",
                        column: x => x.InternalAuditScheduleId,
                        principalTable: "InternalAuditSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_InvestigationUserId",
                        column: x => x.InvestigationUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpOrganizationUnits_NCOrganizationUnitId",
                        column: x => x.NCOrganizationUnitId,
                        principalTable: "AbpOrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_NCSources_NCSourceId",
                        column: x => x.NCSourceId,
                        principalTable: "NCSources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpOrganizationUnits_OrganizationUnitId",
                        column: x => x.OrganizationUnitId,
                        principalTable: "AbpOrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpOrganizationUnits_ProductionOrganizationUnitId",
                        column: x => x.ProductionOrganizationUnitId,
                        principalTable: "AbpOrganizationUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_ReassignUserId",
                        column: x => x.ReassignUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_ReviewAndApproveUserId",
                        column: x => x.ReviewAndApproveUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_ReviewAndApprovedById",
                        column: x => x.ReviewAndApprovedById,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_ReviewAndVerficationUserId",
                        column: x => x.ReviewAndVerficationUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_ReviewAndVerificationUserId",
                        column: x => x.ReviewAndVerificationUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectiveActions_AbpUsers_SentbackUserId",
                        column: x => x.SentbackUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_ActionVerfiedUserId",
                table: "CorrectiveActions",
                column: "ActionVerfiedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_CorrectionActionTakekById",
                table: "CorrectiveActions",
                column: "CorrectionActionTakekById");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_CorrectionAssignedTo",
                table: "CorrectiveActions",
                column: "CorrectionAssignedTo");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_CorrectionVerificationUserID",
                table: "CorrectiveActions",
                column: "CorrectionVerificationUserID");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_CorrectiveActionById",
                table: "CorrectiveActions",
                column: "CorrectiveActionById");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_CorrectiveUserId",
                table: "CorrectiveActions",
                column: "CorrectiveUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_DocumentManagementId",
                table: "CorrectiveActions",
                column: "DocumentManagementId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_EquipmentOrganizationUnitId",
                table: "CorrectiveActions",
                column: "EquipmentOrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_HRUserId",
                table: "CorrectiveActions",
                column: "HRUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_InternalAuditScheduleId",
                table: "CorrectiveActions",
                column: "InternalAuditScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_InvestigationUserId",
                table: "CorrectiveActions",
                column: "InvestigationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_NCOrganizationUnitId",
                table: "CorrectiveActions",
                column: "NCOrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_NCSourceId",
                table: "CorrectiveActions",
                column: "NCSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_OrganizationUnitId",
                table: "CorrectiveActions",
                column: "OrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_ProductionOrganizationUnitId",
                table: "CorrectiveActions",
                column: "ProductionOrganizationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_ReassignUserId",
                table: "CorrectiveActions",
                column: "ReassignUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_ReviewAndApproveUserId",
                table: "CorrectiveActions",
                column: "ReviewAndApproveUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_ReviewAndApprovedById",
                table: "CorrectiveActions",
                column: "ReviewAndApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_ReviewAndVerficationUserId",
                table: "CorrectiveActions",
                column: "ReviewAndVerficationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_ReviewAndVerificationUserId",
                table: "CorrectiveActions",
                column: "ReviewAndVerificationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_SentbackUserId",
                table: "CorrectiveActions",
                column: "SentbackUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectiveActions_TenantId",
                table: "CorrectiveActions",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CorrectiveActions");
        }
    }
}
