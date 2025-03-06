(function () {
	$(function () {

		var _$correctiveActionsTable = $('#CorrectiveActionsTable');
		var _correctiveActionsService = abp.services.app.correctiveActions;

		$('.date-picker').datetimepicker({
			locale: abp.localization.currentLanguage.name,
			format: 'L'
		});

		var _permissions = {
			create: abp.auth.hasPermission('Pages.CorrectiveActions.Create'),
			edit: abp.auth.hasPermission('Pages.CorrectiveActions.Edit'),
			'delete': abp.auth.hasPermission('Pages.CorrectiveActions.Delete')
		};



		var _viewCorrectiveActionModal = new app.ModalManager({
			viewUrl: abp.appPath + 'App/CorrectiveActions/ViewcorrectiveActionModal',
			modalClass: 'ViewCorrectiveActionModal'
		});

		var _sendEmailModal = new app.ModalManager({
			viewUrl: abp.appPath + 'App/ManagementReviews/SendEmail',
			scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviews/MinutesView.js',
			modalClass: 'SendEmailModal'
		}); 
		abp.event.on('app.SendEmail', function () {
			debugger
			_sendEmailModal.open();
		});


		var getDateFilter = function (element) {
			if (element.data("DateTimePicker").date() == null) {
				return null;
			}
			return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
		}

		var dataTable = _$correctiveActionsTable.DataTable({
			paging: true,
			serverSide: true,
			processing: true,
			bFilter: false,
			order: [0, 'desc'],
			listAction: {
				ajaxFunction: _correctiveActionsService.getAll,
				inputFilter: function () {
					return {
						filter: $('#CorrectiveActionsTableFilter').val()
						//minNCCategoryIdFilter: $('#MinNCCategoryIdFilterId').val(),
						//maxNCCategoryIdFilter: $('#MaxNCCategoryIdFilterId').val(),
						//customerNameFilter: $('#CustomerNameFilterId').val(),
						//minCustomerIdFilter: $('#MinCustomerIdFilterId').val(),
						//maxCustomerIdFilter: $('#MaxCustomerIdFilterId').val(),
						//customerRepresentativeFilter: $('#CustomerRepresentativeFilterId').val(),
						//customerContactFilter: $('#CustomerContactFilterId').val(),
						//customerEmailFilter: $('#CustomerEmailFilterId').val(),
						//processDescriptionFilter: $('#ProcessDescriptionFilterId').val(),
						//processLocationFilter: $('#ProcessLocationFilterId').val(),
						//productDescriptionFilter: $('#ProductDescriptionFilterId').val(),
						//batchNoFilter: $('#BatchNoFilterId').val(),
						//minProductionDateFilter: getDateFilter($('#MinProductionDateFilterId')),
						//maxProductionDateFilter: getDateFilter($('#MaxProductionDateFilterId')),
						//designDescriptionFilter: $('#DesignDescriptionFilterId').val(),
						//designFileNoFilter: $('#DesignFileNoFilterId').val(),
						//currentVersionFilter: $('#CurrentVersionFilterId').val(),
						//serviceDescriptionFilter: $('#ServiceDescriptionFilterId').val(),
						//serviceLocationFilter: $('#ServiceLocationFilterId').val(),
						//serviceCustomerFilter: $('#ServiceCustomerFilterId').val(),
						//minDateOfServiceFilter: getDateFilter($('#MinDateOfServiceFilterId')),
						//maxDateOfServiceFilter: getDateFilter($('#MaxDateOfServiceFilterId')),
						//fieldStaffFilter: $('#FieldStaffFilterId').val(),
						//legalIssueFilter: $('#LegalIssueFilterId').val(),
						//externalAuthorityFilter: $('#ExternalAuthorityFilterId').val(),
						//jurisdictionFilter: $('#JurisdictionFilterId').val(),
						//caseIdFilter: $('#CaseIdFilterId').val(),
						//supplierNameFilter: $('#SupplierNameFilterId').val(),
						//minSupplierIdFilter: $('#MinSupplierIdFilterId').val(),
						//maxSupplierIdFilter: $('#MaxSupplierIdFilterId').val(),
						//supplierContactFilter: $('#SupplierContactFilterId').val(),
						//supplierLocationFilter: $('#SupplierLocationFilterId').val(),
						//pOIdFilter: $('#POIdFilterId').val(),
						//minDateofProductFilter: getDateFilter($('#MinDateofProductFilterId')),
						//maxDateofProductFilter: getDateFilter($('#MaxDateofProductFilterId')),
						//equipmentNameFilter: $('#EquipmentNameFilterId').val(),
						//equipmentIdFilter: $('#EquipmentIdFilterId').val(),
						//equipmentLocationFilter: $('#EquipmentLocationFilterId').val(),
						//minEquipmentIssueTypeFilter: $('#MinEquipmentIssueTypeFilterId').val(),
						//maxEquipmentIssueTypeFilter: $('#MaxEquipmentIssueTypeFilterId').val(),
						//minHSEIssueTypeFilter: $('#MinHSEIssueTypeFilterId').val(),
						//maxHSEIssueTypeFilter: $('#MaxHSEIssueTypeFilterId').val(),
						//minHSEIssueSubTypeFilter: $('#MinHSEIssueSubTypeFilterId').val(),
						//maxHSEIssueSubTypeFilter: $('#MaxHSEIssueSubTypeFilterId').val(),
						//minEquipmentTypeFilter: $('#MinEquipmentTypeFilterId').val(),
						//maxEquipmentTypeFilter: $('#MaxEquipmentTypeFilterId').val(),
						//supplierEmailFilter: $('#SupplierEmailFilterId').val(),
						//nCSubjectFilter: $('#NCSubjectFilterId').val(),
						//nCDescriptionFilter: $('#NCDescriptionFilterId').val(),
						//nCSignatureFilter: $('#NCSignatureFilterId').val(),
						//isAcceptedFilter: $('#IsAcceptedFilterId').val(),
						//isAcceptedReasonFilter: $('#IsAcceptedReasonFilterId').val(),
						//isReassignFilter: $('#IsReassignFilterId').val(),
						//mRSignatureFilter: $('#MRSignatureFilterId').val(),
						//minCorrectionDueDateFilter: getDateFilter($('#MinCorrectionDueDateFilterId')),
						//maxCorrectionDueDateFilter: getDateFilter($('#MaxCorrectionDueDateFilterId')),
						//minCorrectionStatusFilter: $('#MinCorrectionStatusFilterId').val(),
						//maxCorrectionStatusFilter: $('#MaxCorrectionStatusFilterId').val(),
						//minCorrectionVerificationDueDateFilter: getDateFilter($('#MinCorrectionVerificationDueDateFilterId')),
						//maxCorrectionVerificationDueDateFilter: getDateFilter($('#MaxCorrectionVerificationDueDateFilterId')),
						//minCorrectionVerificationStatusFilter: $('#MinCorrectionVerificationStatusFilterId').val(),
						//maxCorrectionVerificationStatusFilter: $('#MaxCorrectionVerificationStatusFilterId').val(),
						//minInvestigationDueDateFilter: getDateFilter($('#MinInvestigationDueDateFilterId')),
						//maxInvestigationDueDateFilter: getDateFilter($('#MaxInvestigationDueDateFilterId')),
						//minInvestigationStatusFilter: $('#MinInvestigationStatusFilterId').val(),
						//maxInvestigationStatusFilter: $('#MaxInvestigationStatusFilterId').val(),
						//minReviewAndApproveDateFilter: getDateFilter($('#MinReviewAndApproveDateFilterId')),
						//maxReviewAndApproveDateFilter: getDateFilter($('#MaxReviewAndApproveDateFilterId')),
						//minReviewAndApproveStatusFilter: $('#MinReviewAndApproveStatusFilterId').val(),
						//maxReviewAndApproveStatusFilter: $('#MaxReviewAndApproveStatusFilterId').val(),
						//minCorrectiveDateFilter: getDateFilter($('#MinCorrectiveDateFilterId')),
						//maxCorrectiveDateFilter: getDateFilter($('#MaxCorrectiveDateFilterId')),
						//minCorrectiveStatusFilter: $('#MinCorrectiveStatusFilterId').val(),
						//maxCorrectiveStatusFilter: $('#MaxCorrectiveStatusFilterId').val(),
						//minReviewAndVerificationDateFilter: getDateFilter($('#MinReviewAndVerificationDateFilterId')),
						//maxReviewAndVerificationDateFilter: getDateFilter($('#MaxReviewAndVerificationDateFilterId')),
						//minReviewAndVerificationStatusFilter: $('#MinReviewAndVerificationStatusFilterId').val(),
						//maxReviewAndVerificationStatusFilter: $('#MaxReviewAndVerificationStatusFilterId').val(),
						//correctionDescriptionFilter: $('#CorrectionDescriptionFilterId').val(),
						//minCorrectionImplementationDateFilter: getDateFilter($('#MinCorrectionImplementationDateFilterId')),
						//maxCorrectionImplementationDateFilter: getDateFilter($('#MaxCorrectionImplementationDateFilterId')),
						//correctionSingatureFilter: $('#CorrectionSingatureFilterId').val(),
						//reviewAndVerficationDescriptionFilter: $('#ReviewAndVerficationDescriptionFilterId').val(),
						//minReviewAndVerficationDateFilter: getDateFilter($('#MinReviewAndVerficationDateFilterId')),
						//maxReviewAndVerficationDateFilter: getDateFilter($('#MaxReviewAndVerficationDateFilterId')),
						//reviewAndVerficationSignatureFilter: $('#ReviewAndVerficationSignatureFilterId').val(),
						//investigationDescriptionFilter: $('#InvestigationDescriptionFilterId').val(),
						//minRCAMethodFilter: $('#MinRCAMethodFilterId').val(),
						//maxRCAMethodFilter: $('#MaxRCAMethodFilterId').val(),
						//isConclusionFilter: $('#IsConclusionFilterId').val(),
						//conclusionReasonFilter: $('#ConclusionReasonFilterId').val(),
						//correctiveDescriptionFilter: $('#CorrectiveDescriptionFilterId').val(),
						//isProposedRequiredFilter: $('#IsProposedRequiredFilterId').val(),
						//minStaffSelectionFilter: $('#MinStaffSelectionFilterId').val(),
						//maxStaffSelectionFilter: $('#MaxStaffSelectionFilterId').val(),
						//minRCADateFilter: getDateFilter($('#MinRCADateFilterId')),
						//maxRCADateFilter: getDateFilter($('#MaxRCADateFilterId')),
						//rCASignatureFilter: $('#RCASignatureFilterId').val(),
						//isReviewAndApprovedFilter: $('#IsReviewAndApprovedFilterId').val(),
						//reviewAndApprovedSignatureFilter: $('#ReviewAndApprovedSignatureFilterId').val(),
						//minCorrectiveActionIdFilter: $('#MinCorrectiveActionIdFilterId').val(),
						//maxCorrectiveActionIdFilter: $('#MaxCorrectiveActionIdFilterId').val(),
						//correctiveActionCommentsFilter: $('#CorrectiveActionCommentsFilterId').val(),
						//correctiveActionSignatureFilter: $('#CorrectiveActionSignatureFilterId').val(),
						//minCorrectiveActionDateFilter: getDateFilter($('#MinCorrectiveActionDateFilterId')),
						//maxCorrectiveActionDateFilter: getDateFilter($('#MaxCorrectiveActionDateFilterId')),
						//isRequiredFilter: $('#IsRequiredFilterId').val(),
						//isConcernedFilter: $('#IsConcernedFilterId').val(),
						//isNotifiedFilter: $('#IsNotifiedFilterId').val(),
						//isEffectiveFilter: $('#IsEffectiveFilterId').val(),
						//actionSignatureFilter: $('#ActionSignatureFilterId').val(),
						//ncSourceNameFilter: $('#NCSourceNameFilterId').val(),
						//internalAuditScheduleAuditPurposeFilter: $('#InternalAuditScheduleAuditPurposeFilterId').val(),
						//organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
						//documentManagementDocumentNameFilter: $('#DocumentManagementDocumentNameFilterId').val(),
						//organizationUnitDisplayName2Filter: $('#OrganizationUnitDisplayName2FilterId').val(),
						//userNameFilter: $('#UserNameFilterId').val(),
						//organizationUnitDisplayName3Filter: $('#OrganizationUnitDisplayName3FilterId').val(),
						//userName2Filter: $('#UserName2FilterId').val(),
						//userName3Filter: $('#UserName3FilterId').val(),
						//userName4Filter: $('#UserName4FilterId').val(),
						//userName5Filter: $('#UserName5FilterId').val(),
						//userName6Filter: $('#UserName6FilterId').val(),
						//userName7Filter: $('#UserName7FilterId').val(),
						//userName8Filter: $('#UserName8FilterId').val(),
						//userName9Filter: $('#UserName9FilterId').val(),
						//userName10Filter: $('#UserName10FilterId').val(),
						//userName11Filter: $('#UserName11FilterId').val(),
						//userName12Filter: $('#UserName12FilterId').val(),
						//userName13Filter: $('#UserName13FilterId').val(),
						//userName14Filter: $('#UserName14FilterId').val(),
						//organizationUnitDisplayName4Filter: $('#OrganizationUnitDisplayName4FilterId').val()
					};
				}
			},
			columnDefs: [
				{
					//width: 20,
					targets: 7,
					data: null,
					orderable: false,
					autoWidth: false,
					defaultContent: '',
					rowAction: {
						cssClass: '',
						text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
						items: [
							//{
							//	text: app.localize('View'),
							//	action: function (data) {
							//		window.location = "/App/CorrectiveActions/ViewCorrectiveAction/" + data.record.correctiveAction.id;
							//	}
							//},
							{
								text: app.localize('Edit'),
								visible: function () {
									return _permissions.edit;
								},
								action: function (data) {
									window.location = "/App/CorrectiveActions/CreateOrEdit/" + data.record.correctiveAction.id;
								}
							},
							{
								text: app.localize('Report'),

								action: function (data) {
									window.open("/App/CorrectiveActions/CorrectiveActionReport/" + data.record.correctiveAction.id, '_blank');

								}
							},
							{
								text: app.localize('Delete'),
								visible: function () {
									return _permissions.delete;
								},
								action: function (data) {
									deleteCorrectiveAction(data.record.correctiveAction);
								}
							}]
					}
				},
				{
					targets: 0,
					data: "correctiveAction.autoCode",
					name: "id"
				},
				{
					targets: 1,
					data: "correctiveAction.ncCategoryId",
					name: "ncCategoryId",
					render: (data, type, row, meta) => {
						var Category = {
							1:
							{
								'title': 'Audit Finding',
								'class': 'badge-warning'
							},
							2:
							{
								'title': 'Customer Complaint',
								'class': 'badge-success'
							},
							3:
							{
								'title': 'Process Issue/ Failure',
								'class': 'badge-warning'
							},
							4:
							{
								'title': 'Product Quality Issue/ Failure',
								'class': 'badge-success'
							},
							5:
							{
								'title': 'Design Issue',
								'class': 'badge-warning'
							},
							6:
							{
								'title': 'Service/ Delivery Issue/ failure',
								'class': 'badge-success'
							},
							7:
							{
								'title': 'Legal/ Compliance Issue',
								'class': 'badge-warning'
							},
							8:
							{
								'title': 'Supply Chain Issue',
								'class': 'badge-success'
							},
							9:
							{
								'title': 'Documentation Issue',
								'class': 'badge-warning'
							},
							10:
							{
								'title': 'Equipment Issue/ Failure',
								'class': 'badge-success'
							},
							11:
							{
								'title': 'HSE - Health, Safety and Environmental Issue',
								'class': 'badge-warning'
							},
							12:
							{
								'title': 'HR Related (Workplace Issue)',
								'class': 'badge-success'
							},
							13:
							{
								'title': 'Risk',
								'class': 'badge-success'
							},

						};
						if (typeof Category[data] === 'undefined') {
							return data;
						}
						return '<span>' + Category[data].title + '</span>';


					}

				},
				//{
				//	targets: 2,
				//	data: "correctiveAction.customerName",
				//	name: "customerName"
				//},
				//{
				//	targets: 3,
				//	data: "correctiveAction.customerId",
				//	name: "customerId"
				//},
				//{
				//	targets: 4,
				//	data: "correctiveAction.customerRepresentative",
				//	name: "customerRepresentative"
				//},
				//{
				//	targets: 5,
				//	data: "correctiveAction.customerContact",
				//	name: "customerContact"
				//},
				//{
				//	targets: 6,
				//	data: "correctiveAction.customerEmail",
				//	name: "customerEmail"
				//},
				//{
				//	targets: 7,
				//	data: "correctiveAction.processDescription",
				//	name: "processDescription"
				//},
				//{
				//	targets: 8,
				//	data: "correctiveAction.processLocation",
				//	name: "processLocation"
				//},
				//{
				//	targets: 9,
				//	data: "correctiveAction.productDescription",
				//	name: "productDescription"
				//},
				//{
				//	targets: 10,
				//	data: "correctiveAction.batchNo",
				//	name: "batchNo"
				//},
				//{
				//	targets: 11,
				//	data: "correctiveAction.productionDate",
				//	name: "productionDate",
				//	render: function (productionDate) {
				//		if (productionDate) {
				//			return moment(productionDate).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 12,
				//	data: "correctiveAction.designDescription",
				//	name: "designDescription"
				//},
				//{
				//	targets: 13,
				//	data: "correctiveAction.designFileNo",
				//	name: "designFileNo"
				//},
				//{
				//	targets: 14,
				//	data: "correctiveAction.currentVersion",
				//	name: "currentVersion"
				//},
				//{
				//	targets: 15,
				//	data: "correctiveAction.serviceDescription",
				//	name: "serviceDescription"
				//},
				//{
				//	targets: 16,
				//	data: "correctiveAction.serviceLocation",
				//	name: "serviceLocation"
				//},
				//{
				//	targets: 17,
				//	data: "correctiveAction.serviceCustomer",
				//	name: "serviceCustomer"
				//},
				//{
				//	targets: 18,
				//	data: "correctiveAction.dateOfService",
				//	name: "dateOfService",
				//	render: function (dateOfService) {
				//		if (dateOfService) {
				//			return moment(dateOfService).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 19,
				//	data: "correctiveAction.fieldStaff",
				//	name: "fieldStaff"
				//},
				//{
				//	targets: 20,
				//	data: "correctiveAction.legalIssue",
				//	name: "legalIssue"
				//},
				//{
				//	targets: 21,
				//	data: "correctiveAction.externalAuthority",
				//	name: "externalAuthority"
				//},
				//{
				//	targets: 22,
				//	data: "correctiveAction.jurisdiction",
				//	name: "jurisdiction"
				//},
				//{
				//	targets: 23,
				//	data: "correctiveAction.caseId",
				//	name: "caseId"
				//},
				//{
				//	targets: 24,
				//	data: "correctiveAction.supplierName",
				//	name: "supplierName"
				//},
				//{
				//	targets: 25,
				//	data: "correctiveAction.supplierId",
				//	name: "supplierId"
				//},
				//{
				//	targets: 26,
				//	data: "correctiveAction.supplierContact",
				//	name: "supplierContact"
				//},
				//{
				//	targets: 27,
				//	data: "correctiveAction.supplierLocation",
				//	name: "supplierLocation"
				//},
				//{
				//	targets: 28,
				//	data: "correctiveAction.poId",
				//	name: "poId"
				//},
				//{
				//	targets: 29,
				//	data: "correctiveAction.dateofProduct",
				//	name: "dateofProduct",
				//	render: function (dateofProduct) {
				//		if (dateofProduct) {
				//			return moment(dateofProduct).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 30,
				//	data: "correctiveAction.equipmentName",
				//	name: "equipmentName"
				//},
				//{
				//	targets: 31,
				//	data: "correctiveAction.equipmentId",
				//	name: "equipmentId"
				//},
				//{
				//	targets: 32,
				//	data: "correctiveAction.equipmentLocation",
				//	name: "equipmentLocation"
				//},
				//{
				//	targets: 33,
				//	data: "correctiveAction.equipmentIssueType",
				//	name: "equipmentIssueType"
				//},
				//{
				//	targets: 34,
				//	data: "correctiveAction.hseIssueType",
				//	name: "hseIssueType"
				//},
				//{
				//	targets: 35,
				//	data: "correctiveAction.hseIssueSubType",
				//	name: "hseIssueSubType"
				//},
				//{
				//	targets: 36,
				//	data: "correctiveAction.equipmentType",
				//	name: "equipmentType"
				//},
				//{
				//	targets: 37,
				//	data: "correctiveAction.supplierEmail",
				//	name: "supplierEmail"
				//},
				{
					targets: 2,
					data: "correctiveAction.ncSubject",
					name: "ncSubject"
				},
				{
					targets: 3,
					data: "correctiveAction.ncDescription",
					name: "ncDescription"
				},
				{
					targets: 4,
					data: "organizationUnitDisplayName3",
					name: "ncOrganizationUnitFk.displayName"
				},
				{
					targets: 5,
					data: "correctiveAction.status",
					name: "status",
					render: (data, type, row, meta) => {
						var status = {
							1:
							{
								'title': 'Open',
								'class': 'badge-warning'
							},
							12:
							{
								'title': 'Closed',
								'class': 'badge-success'
							},


						};
						if (typeof status[data] === 'undefined') {
							return '<span>In Process</span>';
						}
						return '<span>' + status[data].title + '</span>';


					}

				},
				{
					targets: 6,
					data: "correctiveAction.creationTime",
					render: function (creationTime) {
						return moment.utc(creationTime).local().format('L');
						//	return moment(creationTime).format('L');
					}
				},
				//{
				//	targets: 41,
				//	data: "correctiveAction.isAccepted",
				//	name: "isAccepted",
				//	render: function (isAccepted) {
				//		if (isAccepted) {
				//			return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
				//		}
				//		return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
				//	}

				//},
				//{
				//	targets: 42,
				//	data: "correctiveAction.isAcceptedReason",
				//	name: "isAcceptedReason"
				//},
				//{
				//	targets: 43,
				//	data: "correctiveAction.isReassign",
				//	name: "isReassign",
				//	render: function (isReassign) {
				//		if (isReassign) {
				//			return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
				//		}
				//		return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
				//	}

				//},
				//{
				//	targets: 44,
				//	data: "correctiveAction.mrSignature",
				//	name: "mrSignature"
				//},
				//{
				//	targets: 45,
				//	data: "correctiveAction.correctionDueDate",
				//	name: "correctionDueDate",
				//	render: function (correctionDueDate) {
				//		if (correctionDueDate) {
				//			return moment(correctionDueDate).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 46,
				//	data: "correctiveAction.correctionStatus",
				//	name: "correctionStatus"
				//},
				//{
				//	targets: 47,
				//	data: "correctiveAction.correctionVerificationDueDate",
				//	name: "correctionVerificationDueDate",
				//	render: function (correctionVerificationDueDate) {
				//		if (correctionVerificationDueDate) {
				//			return moment(correctionVerificationDueDate).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 48,
				//	data: "correctiveAction.correctionVerificationStatus",
				//	name: "correctionVerificationStatus"
				//},
				//{
				//	targets: 49,
				//	data: "correctiveAction.investigationDueDate",
				//	name: "investigationDueDate",
				//	render: function (investigationDueDate) {
				//		if (investigationDueDate) {
				//			return moment(investigationDueDate).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 50,
				//	data: "correctiveAction.investigationStatus",
				//	name: "investigationStatus"
				//},
				//{
				//	targets: 51,
				//	data: "correctiveAction.reviewAndApproveDate",
				//	name: "reviewAndApproveDate",
				//	render: function (reviewAndApproveDate) {
				//		if (reviewAndApproveDate) {
				//			return moment(reviewAndApproveDate).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 52,
				//	data: "correctiveAction.reviewAndApproveStatus",
				//	name: "reviewAndApproveStatus"
				//},
				//{
				//	targets: 53,
				//	data: "correctiveAction.correctiveDate",
				//	name: "correctiveDate",
				//	render: function (correctiveDate) {
				//		if (correctiveDate) {
				//			return moment(correctiveDate).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 54,
				//	data: "correctiveAction.correctiveStatus",
				//	name: "correctiveStatus"
				//},
				//{
				//	targets: 55,
				//	data: "correctiveAction.reviewAndVerificationDate",
				//	name: "reviewAndVerificationDate",
				//	render: function (reviewAndVerificationDate) {
				//		if (reviewAndVerificationDate) {
				//			return moment(reviewAndVerificationDate).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 56,
				//	data: "correctiveAction.reviewAndVerificationStatus",
				//	name: "reviewAndVerificationStatus"
				//},
				//{
				//	targets: 57,
				//	data: "correctiveAction.correctionDescription",
				//	name: "correctionDescription"
				//},
				//{
				//	targets: 58,
				//	data: "correctiveAction.correctionImplementationDate",
				//	name: "correctionImplementationDate",
				//	render: function (correctionImplementationDate) {
				//		if (correctionImplementationDate) {
				//			return moment(correctionImplementationDate).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 59,
				//	data: "correctiveAction.correctionSingature",
				//	name: "correctionSingature"
				//},
				//{
				//	targets: 60,
				//	data: "correctiveAction.reviewAndVerficationDescription",
				//	name: "reviewAndVerficationDescription"
				//},
				//{
				//	targets: 61,
				//	data: "correctiveAction.reviewAndVerficationDate",
				//	name: "reviewAndVerficationDate",
				//	render: function (reviewAndVerficationDate) {
				//		if (reviewAndVerficationDate) {
				//			return moment(reviewAndVerficationDate).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 62,
				//	data: "correctiveAction.reviewAndVerficationSignature",
				//	name: "reviewAndVerficationSignature"
				//},
				//{
				//	targets: 63,
				//	data: "correctiveAction.investigationDescription",
				//	name: "investigationDescription"
				//},
				//{
				//	targets: 64,
				//	data: "correctiveAction.rcaMethod",
				//	name: "rcaMethod"
				//},
				//{
				//	targets: 65,
				//	data: "correctiveAction.isConclusion",
				//	name: "isConclusion",
				//	render: function (isConclusion) {
				//		if (isConclusion) {
				//			return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
				//		}
				//		return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
				//	}

				//},
				//{
				//	targets: 66,
				//	data: "correctiveAction.conclusionReason",
				//	name: "conclusionReason"
				//},
				//{
				//	targets: 67,
				//	data: "correctiveAction.correctiveDescription",
				//	name: "correctiveDescription"
				//},
				//{
				//	targets: 68,
				//	data: "correctiveAction.isProposedRequired",
				//	name: "isProposedRequired",
				//	render: function (isProposedRequired) {
				//		if (isProposedRequired) {
				//			return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
				//		}
				//		return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
				//	}

				//},
				//{
				//	targets: 69,
				//	data: "correctiveAction.staffSelection",
				//	name: "staffSelection"
				//},
				//{
				//	targets: 70,
				//	data: "correctiveAction.rcaDate",
				//	name: "rcaDate",
				//	render: function (rcaDate) {
				//		if (rcaDate) {
				//			return moment(rcaDate).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 71,
				//	data: "correctiveAction.rcaSignature",
				//	name: "rcaSignature"
				//},
				//{
				//	targets: 72,
				//	data: "correctiveAction.isReviewAndApproved",
				//	name: "isReviewAndApproved",
				//	render: function (isReviewAndApproved) {
				//		if (isReviewAndApproved) {
				//			return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
				//		}
				//		return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
				//	}

				//},
				//{
				//	targets: 73,
				//	data: "correctiveAction.reviewAndApprovedSignature",
				//	name: "reviewAndApprovedSignature"
				//},
				//{
				//	targets: 74,
				//	data: "correctiveAction.correctiveActionId",
				//	name: "correctiveActionId"
				//},
				//{
				//	targets: 75,
				//	data: "correctiveAction.correctiveActionComments",
				//	name: "correctiveActionComments"
				//},
				//{
				//	targets: 76,
				//	data: "correctiveAction.correctiveActionSignature",
				//	name: "correctiveActionSignature"
				//},
				//{
				//	targets: 77,
				//	data: "correctiveAction.correctiveActionDate",
				//	name: "correctiveActionDate",
				//	render: function (correctiveActionDate) {
				//		if (correctiveActionDate) {
				//			return moment(correctiveActionDate).format('L');
				//		}
				//		return "";
				//	}

				//},
				//{
				//	targets: 78,
				//	data: "correctiveAction.isRequired",
				//	name: "isRequired",
				//	render: function (isRequired) {
				//		if (isRequired) {
				//			return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
				//		}
				//		return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
				//	}

				//},
				//{
				//	targets: 79,
				//	data: "correctiveAction.isConcerned",
				//	name: "isConcerned",
				//	render: function (isConcerned) {
				//		if (isConcerned) {
				//			return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
				//		}
				//		return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
				//	}

				//},
				//{
				//	targets: 80,
				//	data: "correctiveAction.isNotified",
				//	name: "isNotified",
				//	render: function (isNotified) {
				//		if (isNotified) {
				//			return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
				//		}
				//		return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
				//	}

				//},
				//{
				//	targets: 81,
				//	data: "correctiveAction.isEffective",
				//	name: "isEffective",
				//	render: function (isEffective) {
				//		if (isEffective) {
				//			return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
				//		}
				//		return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
				//	}

				//},
				//{
				//	targets: 82,
				//	data: "correctiveAction.actionSignature",
				//	name: "actionSignature"
				//},
				//{
				//	targets: 83,
				//	data: "ncSourceName",
				//	name: "ncSourceFk.name"
				//},
				//{
				//	targets: 84,
				//	data: "internalAuditScheduleAuditPurpose",
				//	name: "internalAuditScheduleFk.auditPurpose"
				//},
				//{
				//	targets: 85,
				//	data: "organizationUnitDisplayName",
				//	name: "productionOrganizationUnitFk.displayName"
				//},
				//{
				//	targets: 86,
				//	data: "documentManagementDocumentName",
				//	name: "documentManagementFk.documentName"
				//},
				//{
				//	targets: 87,
				//	data: "organizationUnitDisplayName2",
				//	name: "equipmentOrganizationUnitFk.displayName"
				//},
				//{
				//	targets: 88,
				//	data: "userName",
				//	name: "hrUserFk.name"
				//},

				//{
				//	targets: 90,
				//	data: "userName2",
				//	name: "reassignUserFk.name"
				//},
				//{
				//	targets: 91,
				//	data: "userName3",
				//	name: "correctionAssignedToFk.name"
				//},
				//{
				//	targets: 92,
				//	data: "userName4",
				//	name: "correctionVerificationUserFk.name"
				//},
				//{
				//	targets: 93,
				//	data: "userName5",
				//	name: "investigationUserFk.name"
				//},
				//{
				//	targets: 94,
				//	data: "userName6",
				//	name: "reviewAndApproveUserFk.name"
				//},
				//{
				//	targets: 95,
				//	data: "userName7",
				//	name: "correctiveUserFk.name"
				//},
				//{
				//	targets: 96,
				//	data: "userName8",
				//	name: "reviewAndVerificationUserFk.name"
				//},
				//{
				//	targets: 97,
				//	data: "userName9",
				//	name: "correctionActionTakekByFk.name"
				//},
				//{
				//	targets: 98,
				//	data: "userName10",
				//	name: "reviewAndVerficationUserFk.name"
				//},
				//{
				//	targets: 99,
				//	data: "userName11",
				//	name: "reviewAndApprovedByFk.name"
				//},
				//{
				//	targets: 100,
				//	data: "userName12",
				//	name: "correctiveActionByFk.name"
				//},
				//{
				//	targets: 101,
				//	data: "userName13",
				//	name: "sentbackUserFk.name"
				//},
				//{
				//	targets: 102,
				//	data: "userName14",
				//	name: "actionVerfiedUserFk.name"
				//},
				//{
				//	targets: 103,
				//	data: "organizationUnitDisplayName4",
				//	name: "organizationUnitFk.displayName"
				//}
			]
		});

		function getCorrectiveActions() {
			dataTable.ajax.reload();
		}

		function deleteCorrectiveAction(correctiveAction) {
			abp.message.confirm(
				'',
				app.localize('AreYouSure'),
				function (isConfirmed) {
					if (isConfirmed) {
						_correctiveActionsService.delete({
							id: correctiveAction.id
						}).done(function () {
							getCorrectiveActions(true);
							abp.notify.success(app.localize('SuccessfullyDeleted'));
						});
					}
				}
			);
		}

		$('#ShowAdvancedFiltersSpan').click(function () {
			$('#ShowAdvancedFiltersSpan').hide();
			$('#HideAdvancedFiltersSpan').show();
			$('#AdvacedAuditFiltersArea').slideDown();
		});

		$('#HideAdvancedFiltersSpan').click(function () {
			$('#HideAdvancedFiltersSpan').hide();
			$('#ShowAdvancedFiltersSpan').show();
			$('#AdvacedAuditFiltersArea').slideUp();
		});



		$('#ExportToExcelButton').click(function () {
			_correctiveActionsService
				.getCorrectiveActionsToExcel({
					filter: $('#CorrectiveActionsTableFilter').val()
					//minNCCategoryIdFilter: $('#MinNCCategoryIdFilterId').val(),
					//maxNCCategoryIdFilter: $('#MaxNCCategoryIdFilterId').val(),
					//customerNameFilter: $('#CustomerNameFilterId').val(),
					//minCustomerIdFilter: $('#MinCustomerIdFilterId').val(),
					//maxCustomerIdFilter: $('#MaxCustomerIdFilterId').val(),
					//customerRepresentativeFilter: $('#CustomerRepresentativeFilterId').val(),
					//customerContactFilter: $('#CustomerContactFilterId').val(),
					//customerEmailFilter: $('#CustomerEmailFilterId').val(),
					//processDescriptionFilter: $('#ProcessDescriptionFilterId').val(),
					//processLocationFilter: $('#ProcessLocationFilterId').val(),
					//productDescriptionFilter: $('#ProductDescriptionFilterId').val(),
					//batchNoFilter: $('#BatchNoFilterId').val(),
					//minProductionDateFilter:  getDateFilter($('#MinProductionDateFilterId')),
					//maxProductionDateFilter:  getDateFilter($('#MaxProductionDateFilterId')),
					//designDescriptionFilter: $('#DesignDescriptionFilterId').val(),
					//designFileNoFilter: $('#DesignFileNoFilterId').val(),
					//currentVersionFilter: $('#CurrentVersionFilterId').val(),
					//serviceDescriptionFilter: $('#ServiceDescriptionFilterId').val(),
					//serviceLocationFilter: $('#ServiceLocationFilterId').val(),
					//serviceCustomerFilter: $('#ServiceCustomerFilterId').val(),
					//minDateOfServiceFilter:  getDateFilter($('#MinDateOfServiceFilterId')),
					//maxDateOfServiceFilter:  getDateFilter($('#MaxDateOfServiceFilterId')),
					//fieldStaffFilter: $('#FieldStaffFilterId').val(),
					//legalIssueFilter: $('#LegalIssueFilterId').val(),
					//externalAuthorityFilter: $('#ExternalAuthorityFilterId').val(),
					//jurisdictionFilter: $('#JurisdictionFilterId').val(),
					//caseIdFilter: $('#CaseIdFilterId').val(),
					//supplierNameFilter: $('#SupplierNameFilterId').val(),
					//minSupplierIdFilter: $('#MinSupplierIdFilterId').val(),
					//maxSupplierIdFilter: $('#MaxSupplierIdFilterId').val(),
					//supplierContactFilter: $('#SupplierContactFilterId').val(),
					//supplierLocationFilter: $('#SupplierLocationFilterId').val(),
					//pOIdFilter: $('#POIdFilterId').val(),
					//minDateofProductFilter:  getDateFilter($('#MinDateofProductFilterId')),
					//maxDateofProductFilter:  getDateFilter($('#MaxDateofProductFilterId')),
					//equipmentNameFilter: $('#EquipmentNameFilterId').val(),
					//equipmentIdFilter: $('#EquipmentIdFilterId').val(),
					//equipmentLocationFilter: $('#EquipmentLocationFilterId').val(),
					//minEquipmentIssueTypeFilter: $('#MinEquipmentIssueTypeFilterId').val(),
					//maxEquipmentIssueTypeFilter: $('#MaxEquipmentIssueTypeFilterId').val(),
					//minHSEIssueTypeFilter: $('#MinHSEIssueTypeFilterId').val(),
					//maxHSEIssueTypeFilter: $('#MaxHSEIssueTypeFilterId').val(),
					//minHSEIssueSubTypeFilter: $('#MinHSEIssueSubTypeFilterId').val(),
					//maxHSEIssueSubTypeFilter: $('#MaxHSEIssueSubTypeFilterId').val(),
					//minEquipmentTypeFilter: $('#MinEquipmentTypeFilterId').val(),
					//maxEquipmentTypeFilter: $('#MaxEquipmentTypeFilterId').val(),
					//supplierEmailFilter: $('#SupplierEmailFilterId').val(),
					//nCSubjectFilter: $('#NCSubjectFilterId').val(),
					//nCDescriptionFilter: $('#NCDescriptionFilterId').val(),
					//nCSignatureFilter: $('#NCSignatureFilterId').val(),
					//isAcceptedFilter: $('#IsAcceptedFilterId').val(),
					//isAcceptedReasonFilter: $('#IsAcceptedReasonFilterId').val(),
					//isReassignFilter: $('#IsReassignFilterId').val(),
					//mRSignatureFilter: $('#MRSignatureFilterId').val(),
					//minCorrectionDueDateFilter:  getDateFilter($('#MinCorrectionDueDateFilterId')),
					//maxCorrectionDueDateFilter:  getDateFilter($('#MaxCorrectionDueDateFilterId')),
					//minCorrectionStatusFilter: $('#MinCorrectionStatusFilterId').val(),
					//maxCorrectionStatusFilter: $('#MaxCorrectionStatusFilterId').val(),
					//minCorrectionVerificationDueDateFilter:  getDateFilter($('#MinCorrectionVerificationDueDateFilterId')),
					//maxCorrectionVerificationDueDateFilter:  getDateFilter($('#MaxCorrectionVerificationDueDateFilterId')),
					//minCorrectionVerificationStatusFilter: $('#MinCorrectionVerificationStatusFilterId').val(),
					//maxCorrectionVerificationStatusFilter: $('#MaxCorrectionVerificationStatusFilterId').val(),
					//minInvestigationDueDateFilter:  getDateFilter($('#MinInvestigationDueDateFilterId')),
					//maxInvestigationDueDateFilter:  getDateFilter($('#MaxInvestigationDueDateFilterId')),
					//minInvestigationStatusFilter: $('#MinInvestigationStatusFilterId').val(),
					//maxInvestigationStatusFilter: $('#MaxInvestigationStatusFilterId').val(),
					//minReviewAndApproveDateFilter:  getDateFilter($('#MinReviewAndApproveDateFilterId')),
					//maxReviewAndApproveDateFilter:  getDateFilter($('#MaxReviewAndApproveDateFilterId')),
					//minReviewAndApproveStatusFilter: $('#MinReviewAndApproveStatusFilterId').val(),
					//maxReviewAndApproveStatusFilter: $('#MaxReviewAndApproveStatusFilterId').val(),
					//minCorrectiveDateFilter:  getDateFilter($('#MinCorrectiveDateFilterId')),
					//maxCorrectiveDateFilter:  getDateFilter($('#MaxCorrectiveDateFilterId')),
					//minCorrectiveStatusFilter: $('#MinCorrectiveStatusFilterId').val(),
					//maxCorrectiveStatusFilter: $('#MaxCorrectiveStatusFilterId').val(),
					//minReviewAndVerificationDateFilter:  getDateFilter($('#MinReviewAndVerificationDateFilterId')),
					//maxReviewAndVerificationDateFilter:  getDateFilter($('#MaxReviewAndVerificationDateFilterId')),
					//minReviewAndVerificationStatusFilter: $('#MinReviewAndVerificationStatusFilterId').val(),
					//maxReviewAndVerificationStatusFilter: $('#MaxReviewAndVerificationStatusFilterId').val(),
					//correctionDescriptionFilter: $('#CorrectionDescriptionFilterId').val(),
					//minCorrectionImplementationDateFilter:  getDateFilter($('#MinCorrectionImplementationDateFilterId')),
					//maxCorrectionImplementationDateFilter:  getDateFilter($('#MaxCorrectionImplementationDateFilterId')),
					//correctionSingatureFilter: $('#CorrectionSingatureFilterId').val(),
					//reviewAndVerficationDescriptionFilter: $('#ReviewAndVerficationDescriptionFilterId').val(),
					//minReviewAndVerficationDateFilter:  getDateFilter($('#MinReviewAndVerficationDateFilterId')),
					//maxReviewAndVerficationDateFilter:  getDateFilter($('#MaxReviewAndVerficationDateFilterId')),
					//reviewAndVerficationSignatureFilter: $('#ReviewAndVerficationSignatureFilterId').val(),
					//investigationDescriptionFilter: $('#InvestigationDescriptionFilterId').val(),
					//minRCAMethodFilter: $('#MinRCAMethodFilterId').val(),
					//maxRCAMethodFilter: $('#MaxRCAMethodFilterId').val(),
					//isConclusionFilter: $('#IsConclusionFilterId').val(),
					//conclusionReasonFilter: $('#ConclusionReasonFilterId').val(),
					//correctiveDescriptionFilter: $('#CorrectiveDescriptionFilterId').val(),
					//isProposedRequiredFilter: $('#IsProposedRequiredFilterId').val(),
					//minStaffSelectionFilter: $('#MinStaffSelectionFilterId').val(),
					//maxStaffSelectionFilter: $('#MaxStaffSelectionFilterId').val(),
					//minRCADateFilter:  getDateFilter($('#MinRCADateFilterId')),
					//maxRCADateFilter:  getDateFilter($('#MaxRCADateFilterId')),
					//rCASignatureFilter: $('#RCASignatureFilterId').val(),
					//isReviewAndApprovedFilter: $('#IsReviewAndApprovedFilterId').val(),
					//reviewAndApprovedSignatureFilter: $('#ReviewAndApprovedSignatureFilterId').val(),
					//minCorrectiveActionIdFilter: $('#MinCorrectiveActionIdFilterId').val(),
					//maxCorrectiveActionIdFilter: $('#MaxCorrectiveActionIdFilterId').val(),
					//correctiveActionCommentsFilter: $('#CorrectiveActionCommentsFilterId').val(),
					//correctiveActionSignatureFilter: $('#CorrectiveActionSignatureFilterId').val(),
					//minCorrectiveActionDateFilter:  getDateFilter($('#MinCorrectiveActionDateFilterId')),
					//maxCorrectiveActionDateFilter:  getDateFilter($('#MaxCorrectiveActionDateFilterId')),
					//isRequiredFilter: $('#IsRequiredFilterId').val(),
					//isConcernedFilter: $('#IsConcernedFilterId').val(),
					//isNotifiedFilter: $('#IsNotifiedFilterId').val(),
					//isEffectiveFilter: $('#IsEffectiveFilterId').val(),
					//actionSignatureFilter: $('#ActionSignatureFilterId').val(),
					//ncSourceNameFilter: $('#NCSourceNameFilterId').val(),
					//internalAuditScheduleAuditPurposeFilter: $('#InternalAuditScheduleAuditPurposeFilterId').val(),
					//organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					//documentManagementDocumentNameFilter: $('#DocumentManagementDocumentNameFilterId').val(),
					//organizationUnitDisplayName2Filter: $('#OrganizationUnitDisplayName2FilterId').val(),
					//userNameFilter: $('#UserNameFilterId').val(),
					//organizationUnitDisplayName3Filter: $('#OrganizationUnitDisplayName3FilterId').val(),
					//userName2Filter: $('#UserName2FilterId').val(),
					//userName3Filter: $('#UserName3FilterId').val(),
					//userName4Filter: $('#UserName4FilterId').val(),
					//userName5Filter: $('#UserName5FilterId').val(),
					//userName6Filter: $('#UserName6FilterId').val(),
					//userName7Filter: $('#UserName7FilterId').val(),
					//userName8Filter: $('#UserName8FilterId').val(),
					//userName9Filter: $('#UserName9FilterId').val(),
					//userName10Filter: $('#UserName10FilterId').val(),
					//userName11Filter: $('#UserName11FilterId').val(),
					//userName12Filter: $('#UserName12FilterId').val(),
					//userName13Filter: $('#UserName13FilterId').val(),
					//userName14Filter: $('#UserName14FilterId').val(),
					//organizationUnitDisplayName4Filter: $('#OrganizationUnitDisplayName4FilterId').val()
				})
				.done(function (result) {
					app.downloadTempFile(result);
				});
		});
		$('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
			var target = $(e.target).attr("href") // activated tab
			debugger;
			if (target == "#js_pill_border_icon-2") {
				abp.ui.setBusy();

				$.ajax({
					url: abp.appPath + "App/CorrectiveActions/GetStatsVC",
					type: 'POST',
					datatype: 'html',
					//data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
					success: function (data) {
						abp.ui.clearBusy();

						$("#js_pill_border_icon-2").html("");
						$("#js_pill_border_icon-2").html(data);


					}

				});

			}
		});

		abp.event.on('app.createOrEditCorrectiveActionModalSaved', function () {
			getCorrectiveActions();
		});

		$('#GetCorrectiveActionsButton').click(function (e) {
			e.preventDefault();
			getCorrectiveActions();
		});

		$(document).keypress(function (e) {
			if (e.which === 13) {
				getCorrectiveActions();
			}
		});
	});
})();