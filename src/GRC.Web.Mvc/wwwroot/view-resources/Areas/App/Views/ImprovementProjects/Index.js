(function () {
	$(function () {

		var _$improvementProjectsTable = $('#ImprovementProjectsTable');
		var _improvementProjectsService = abp.services.app.improvementProjects;
		var _entityTypeFullName = 'GRC.Improvement.ImprovementProject';

		$('.date-picker').datetimepicker({
			locale: abp.localization.currentLanguage.name,
			format: 'L'
		});

		var _permissions = {
			create: abp.auth.hasPermission('Pages.ImprovementProjects.Create'),
			edit: abp.auth.hasPermission('Pages.ImprovementProjects.Edit'),
			'delete': abp.auth.hasPermission('Pages.ImprovementProjects.Delete')
		};



		var _viewImprovementProjectModal = new app.ModalManager({
			viewUrl: abp.appPath + 'App/ImprovementProjects/ViewimprovementProjectModal',
			modalClass: 'ViewImprovementProjectModal'
		});

		var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
		function entityHistoryIsEnabled() {
			return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
				abp.custom.EntityHistory &&
				abp.custom.EntityHistory.IsEnabled &&
				_.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
		}

		var getDateFilter = function (element) {
			if (element.data("DateTimePicker").date() == null) {
				return null;
			}
			return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
		}

		var dataTable = _$improvementProjectsTable.DataTable({
			paging: true,
			serverSide: true,
			processing: true,
			listAction: {
				ajaxFunction: _improvementProjectsService.getAll,
				inputFilter: function () {
					return {
						filter: $('#ImprovementProjectsTableFilter').val(),
						titleFilter: $('#TitleFilterId').val(),
						filePathFilter: $('#FilePathFilterId').val(),
						descriptionFilter: $('#DescriptionFilterId').val(),
						minStatusFilter: $('#MinStatusFilterId').val(),
						maxStatusFilter: $('#MaxStatusFilterId').val(),
						minPriorityFilter: $('#MinPriorityFilterId').val(),
						maxPriorityFilter: $('#MaxPriorityFilterId').val(),
						minBudgetFilter: $('#MinBudgetFilterId').val(),
						maxBudgetFilter: $('#MaxBudgetFilterId').val(),
						minStartDateFilter: getDateFilter($('#MinStartDateFilterId')),
						maxStartDateFilter: getDateFilter($('#MaxStartDateFilterId')),
						minEndDateFilter: getDateFilter($('#MinEndDateFilterId')),
						maxEndDateFilter: getDateFilter($('#MaxEndDateFilterId')),
						minProgressFilter: $('#MinProgressFilterId').val(),
						maxProgressFilter: $('#MaxProgressFilterId').val(),
						isApprovedFilter: $('#IsApprovedFilterId').val(),
						isTeamFilter: $('#IsTeamFilterId').val(),
						tblTeamTeamNameFilter: $('#TblTeamTeamNameFilterId').val(),
						userNameFilter: $('#UserNameFilterId').val(),
						userName2Filter: $('#UserName2FilterId').val(),
						organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
						userName3Filter: $('#UserName3FilterId').val(),
						projectTypeNameFilter: $('#ProjectTypeNameFilterId').val(),
						projectSubTypeNameFilter: $('#ProjectSubTypeNameFilterId').val()
					};
				}
			},
			columnDefs: [
				{
					width: 120,
					targets: 0,
					data: null,
					orderable: false,
					autoWidth: false,
					defaultContent: '',
					rowAction: {
						cssClass: 'btn btn-brand dropdown-toggle',
						text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
						items: [
							{
								text: app.localize('View'),
								action: function (data) {
									window.location = "/App/ImprovementProjects/ViewImprovementProject/" + data.record.improvementProject.id;
								}
							},
							{
								text: app.localize('Edit'),
								visible: function () {
									return _permissions.edit;
								},
								action: function (data) {
									window.location = "/App/ImprovementProjects/CreateOrEdit/" + data.record.improvementProject.id;
								}
							},
							{
								text: app.localize('History'),
								visible: function () {
									return entityHistoryIsEnabled();
								},
								action: function (data) {
									_entityTypeHistoryModal.open({
										entityTypeFullName: _entityTypeFullName,
										entityId: data.record.improvementProject.id
									});
								}
							},
							{
								text: app.localize('Delete'),
								visible: function () {
									return _permissions.delete;
								},
								action: function (data) {
									deleteImprovementProject(data.record.improvementProject);
								}
							}]
					}
				},
				{
					targets: 1,
					data: "improvementProject.title",
					name: "title"
				},
				{
					targets: 2,
					data: "improvementProject.filePath",
					name: "filePath"
				},
				{
					targets: 3,
					data: "improvementProject.description",
					name: "description"
				},
				{
					targets: 4,
					data: "improvementProject.status",
					name: "status"
				},
				{
					targets: 5,
					data: "improvementProject.priority",
					name: "priority"
				},
				{
					targets: 6,
					data: "improvementProject.budget",
					name: "budget"
				},
				{
					targets: 7,
					data: "improvementProject.startDate",
					name: "startDate",
					render: function (startDate) {
						if (startDate) {
							return moment(startDate).format('L');
						}
						return "";
					}

				},
				{
					targets: 8,
					data: "improvementProject.endDate",
					name: "endDate",
					render: function (endDate) {
						if (endDate) {
							return moment(endDate).format('L');
						}
						return "";
					}

				},
				{
					targets: 9,
					data: "improvementProject.progress",
					name: "progress"
				},
				{
					targets: 10,
					data: "improvementProject.isApproved",
					name: "isApproved",
					render: function (isApproved) {
						if (isApproved) {
							return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
						}
						return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}

				},
				{
					targets: 11,
					data: "improvementProject.isTeam",
					name: "isTeam",
					render: function (isTeam) {
						if (isTeam) {
							return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
						}
						return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}

				},
				{
					targets: 12,
					data: "tblTeamTeamName",
					name: "teamFk.teamName"
				},
				{
					targets: 13,
					data: "userName",
					name: "projectManagerFk.name"
				},
				{
					targets: 14,
					data: "userName2",
					name: "projectApproverFk.name"
				},
				{
					targets: 15,
					data: "organizationUnitDisplayName",
					name: "departmentFk.displayName"
				},
				{
					targets: 16,
					data: "userName3",
					name: "responsibilityFk.name"
				},
				{
					targets: 17,
					data: "projectTypeName",
					name: "projectTypeFk.name"
				},
				{
					targets: 18,
					data: "projectSubTypeName",
					name: "projectSubTypeFk.name"
				}
			]
		});

		function getImprovementProjects() {
			dataTable.ajax.reload();
		}

		function deleteImprovementProject(improvementProject) {
			abp.message.confirm(
				'',
				app.localize('AreYouSure'),
				function (isConfirmed) {
					if (isConfirmed) {
						_improvementProjectsService.delete({
							id: improvementProject.id
						}).done(function () {
							getImprovementProjects(true);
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
			_improvementProjectsService
				.getImprovementProjectsToExcel({
					filter: $('#ImprovementProjectsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					minPriorityFilter: $('#MinPriorityFilterId').val(),
					maxPriorityFilter: $('#MaxPriorityFilterId').val(),
					minBudgetFilter: $('#MinBudgetFilterId').val(),
					maxBudgetFilter: $('#MaxBudgetFilterId').val(),
					minStartDateFilter: getDateFilter($('#MinStartDateFilterId')),
					maxStartDateFilter: getDateFilter($('#MaxStartDateFilterId')),
					minEndDateFilter: getDateFilter($('#MinEndDateFilterId')),
					maxEndDateFilter: getDateFilter($('#MaxEndDateFilterId')),
					minProgressFilter: $('#MinProgressFilterId').val(),
					maxProgressFilter: $('#MaxProgressFilterId').val(),
					isApprovedFilter: $('#IsApprovedFilterId').val(),
					isTeamFilter: $('#IsTeamFilterId').val(),
					tblTeamTeamNameFilter: $('#TblTeamTeamNameFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					userName3Filter: $('#UserName3FilterId').val(),
					projectTypeNameFilter: $('#ProjectTypeNameFilterId').val(),
					projectSubTypeNameFilter: $('#ProjectSubTypeNameFilterId').val()
				})
				.done(function (result) {
					app.downloadTempFile(result);
				});
		});

		abp.event.on('app.createOrEditImprovementProjectModalSaved', function () {
			getImprovementProjects();
		});

		$('#GetImprovementProjectsButton').click(function (e) {
			e.preventDefault();
			getImprovementProjects();
		});
		$('.approve').click(function (e) {
			e.stopPropagation();
			var id = this.id;
			abp.ui.setBusy();
			debugger
			_improvementProjectsService.updateIsApprove({
				id: id
			}).done(function () {
				abp.notify.info(app.localize('SavedSuccessfully'));
				abp.event.trigger('app.UpdateListing');

			}).always(function () {
				abp.ui.clearBusy();
			});
		});
		abp.event.on('app.UpdateListing', function () {
			UpdateListing();
		});

		function UpdateListing(data) {
			debugger;
			abp.ui.setBusy();

			$.ajax({
				type: "POST",
				url: abp.appPath + 'App/ImprovementProjects/UpdateListing',
				dataType: "html",
				// contentType: "application/json; charset=utf-8",
				//data: { TaskId: data.TaskId },
				success: function (data) {
					debugger;
					$(".listing").html("");
					$(".listing").html(data);
					abp.ui.clearBusy();

				},
				error: function (data) {
					abp.ui.clearBusy();

				},
			});

		}

		var _createOrEditKR = new app.RightModalManager({
			viewUrl: abp.appPath + 'App/ImprovementProjects/GetKR',
			scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ImprovementProjects/GetKR.js',
			modalClass: 'EditKeyResult'
		});
		$('.edit').click(function (e) {
			e.stopPropagation();
			var id = this.id;
			$("#MasterRecordId").val(id);
			_createOrEditKR.open({ id: id });

			//    $.ajax({
			//        type: "POST",
			//        url: abp.appPath + 'App/Objectives/GetKR',
			//        dataType: "html",
			//        data: { id: id },
			//        async: false,
			//        success: function (data) {
			//            $(".panel-footer" + id).html(data);


			//        },
			//        error: function (data) {

			//        },
			//    });
		});

		$(document).keypress(function (e) {
			if (e.which === 13) {
				getImprovementProjects();
			}
		});
	});
})();
$(document).ready(function () {

	$('input[type=radio][name=contactview]').change(function () {
		if (this.value == 'grid') {
			$('#js-contacts .card').removeClassPrefix('mb-').addClass('mb-g');
			$('#js-contacts .col-xl-12').removeClassPrefix('col-xl-').addClass('col-xl-4');
			$('#js-contacts .js-expand-btn').addClass('d-none');
			$('#js-contacts .card-body + .card-body').addClass('show');

		}
		else if (this.value == 'table') {
			$('#js-contacts .card').removeClassPrefix('mb-').addClass('mb-1');
			$('#js-contacts .col-xl-4').removeClassPrefix('col-xl-').addClass('col-xl-12');
			$('#js-contacts .js-expand-btn').removeClass('d-none');
			$('#js-contacts .card-body + .card-body').removeClass('show');
		}

	});

	//initialize filter
	initApp.listFilter($('#js-contacts'), $('#js-filter-contacts'));





});
