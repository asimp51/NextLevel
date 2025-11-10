ï»¿(function () {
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
					};
				}
			},
			columnDefs: [
				{
					//width: 20,
					targets: 8,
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
								visible: function (data) {
									return _permissions.edit || 
										   data.record.correctiveAction.creatorUserId === abp.session.userId ||
										   data.record.correctiveAction.correctionAssignedTo === abp.session.userId ||
										   data.record.correctiveAction.investigationUserId === abp.session.userId ||
										   data.record.correctiveAction.correctiveUserId === abp.session.userId ||
										   data.record.correctiveAction.reviewAndVerificationUserId === abp.session.userId ||
										   data.record.correctiveAction.reviewAndApproveUserId === abp.session.userId;
								},
								action: function (data) {
									window.location = "/App/CorrectiveActions/CreateOrEdit/" + data.record.correctiveAction.id;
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
							},
							{
								text: app.localize('Report'),
								action: function (data) {
									//window.location = "/App/CorrectiveActions/CorrectiveActionReport/" + data.record.correctiveAction.id;
									window.open("/App/CorrectiveActions/CorrectiveActionReport/" + data.record.correctiveAction.id, "_blank");
								}
							}]
					}
				},
				{
					'targets': 0,
					"class": 'details-control',
					"orderable": false,
					"data": null,
					"defaultContent": ''

				},
				{
					targets: 1,
					data: "correctiveAction.autoCode",
					name: "id"
				},
				{
					targets: 2,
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

				{
					targets: 3,
					data: "correctiveAction.ncSubject",
					name: "ncSubject"
				},
				//{
				//	targets: 4,
				//	data: "correctiveAction.ncDescription",
				//	name: "ncDescription"
				//},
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
					name: "creationTime",
					render: function (creationTime) {
						return moment.utc(creationTime).local().format('L');
						//	return moment(creationTime).format('L');
					}
				},
				{
					targets: 7,
					sortable:false,
					data: "userName9",
					name: "userFk.FullName",

					render: function (userName2, type, row, meta) {
						var $container = $("<span/>");
						var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.correctiveAction.creatorUserId;

						if (profilePicture) {
							var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
							var $img = $("<img/>")
								.addClass("profile-image-sm rounded-circle mr-2")
								.attr("src", profilePicture);

							$link.append($img);
							$container.append($link);
						}

						$container.append(userName2);
						return $container[0].outerHTML;
					}
				},

			]
		});


		$('#CorrectiveActionsTable tbody').on('click', 'tr.group-start', function () {
			var name = $(this).data('name');
			collapsedGroups[name] = !collapsedGroups[name];
			dataTable.draw(false);
		});

		$('#CorrectiveActionsTable tbody').on('click', 'td.details-control', function () {
			var tr = $(this).closest('tr');
			var row = dataTable.row(tr);

			if (row.child.isShown()) {
				row.child.hide();
				tr.removeClass('shown');
			}
			else {
				if (dataTable.row('.shown').length) {
					$('.details-control', dataTable.row('.shown').node()).click();
				}

				row.child(format(row.data())).show();
				tr.addClass('shown');

			}
		});

		function format(rowData) {
			debugger;
			var id = rowData.correctiveAction.id;

			var record;
			debugger
			var div = $('<div/>')
				.addClass('loading')
				.text('Loading...');
			//   abp.ui.setBusy();

			var $table = $("<table/>", {
				id: "RiskList",
				class: "table table-clean table-sm align-self-end"
			});

			//var $thead = $("<thead/>", {
			//	style: "background-color: #cbc3c7f7"
			//});

			//var $headerRow = $("<tr/>");
			//var headers = [app.localize("Description")];

			//$.each(headers, function (index, value) {
			//	$headerRow.append($("<th/>").text(value));
			//});

			//$thead.append($headerRow);
			//	$table.append($thead);


			var $row = $("<tr/>");

			$row.append($("<td/>").html("<strong>" + app.localize("Description") + "</strong> :  " + rowData.correctiveAction.ncDescription));

			//	$row.append($("<td/>").text(rowData.correctiveAction.ncDescription));




			$table.append($row);

			div.html($table).removeClass('loading');
			div.addClass('detaildata')
			//        // record= data;


			//    },
			//    error: function (data) {

			//    },
			//});
			return div;

		}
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