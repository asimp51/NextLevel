(function () {
    $(function () {

        var _$objectivesTable = $('#ObjectivesTable');
        var _objectivesService = abp.services.app.objectives;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Objectives.Create'),
            edit: abp.auth.hasPermission('Pages.Objectives.Edit'),
            'delete': abp.auth.hasPermission('Pages.Objectives.Delete')
        };

               

		 var _viewObjectiveModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/ViewobjectiveModal',
            modalClass: 'ViewObjectiveModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$objectivesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _objectivesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ObjectivesTableFilter').val(),
					minObjectiveLevelIdFilter: $('#MinObjectiveLevelIdFilterId').val(),
					maxObjectiveLevelIdFilter: $('#MaxObjectiveLevelIdFilterId').val(),
					minDepartmentIdFilter: $('#MinDepartmentIdFilterId').val(),
					maxDepartmentIdFilter: $('#MaxDepartmentIdFilterId').val(),
					minProcessIdFilter: $('#MinProcessIdFilterId').val(),
					maxProcessIdFilter: $('#MaxProcessIdFilterId').val(),
					minResponsibilityFilter: $('#MinResponsibilityFilterId').val(),
					maxResponsibilityFilter: $('#MaxResponsibilityFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minMonitoringIdFilter: $('#MinMonitoringIdFilterId').val(),
					maxMonitoringIdFilter: $('#MaxMonitoringIdFilterId').val()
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
                                    window.location="/App/Objectives/ViewObjective/" + data.record.objective.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/Objectives/CreateOrEdit/" + data.record.objective.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteObjective(data.record.objective);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "objective.objectiveLevelId",
						 name: "objectiveLevelId"   
					},
					{
						targets: 2,
						 data: "objective.departmentId",
						 name: "departmentId"   
					},
					{
						targets: 3,
						 data: "objective.processId",
						 name: "processId"   
					},
					{
						targets: 4,
						 data: "objective.responsibility",
						 name: "responsibility"   
					},
					{
						targets: 5,
						 data: "objective.description",
						 name: "description"   
					},
					{
						targets: 6,
						 data: "objective.monitoringId",
						 name: "monitoringId"   
					}
            ]
        });

        function getObjectives() {
            dataTable.ajax.reload();
        }

        function deleteObjective(objective) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _objectivesService.delete({
                            id: objective.id
                        }).done(function () {
                            getObjectives(true);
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
            _objectivesService
                .getObjectivesToExcel({
				filter : $('#ObjectivesTableFilter').val(),
					minObjectiveLevelIdFilter: $('#MinObjectiveLevelIdFilterId').val(),
					maxObjectiveLevelIdFilter: $('#MaxObjectiveLevelIdFilterId').val(),
					minDepartmentIdFilter: $('#MinDepartmentIdFilterId').val(),
					maxDepartmentIdFilter: $('#MaxDepartmentIdFilterId').val(),
					minProcessIdFilter: $('#MinProcessIdFilterId').val(),
					maxProcessIdFilter: $('#MaxProcessIdFilterId').val(),
					minResponsibilityFilter: $('#MinResponsibilityFilterId').val(),
					maxResponsibilityFilter: $('#MaxResponsibilityFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minMonitoringIdFilter: $('#MinMonitoringIdFilterId').val(),
					maxMonitoringIdFilter: $('#MaxMonitoringIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditObjectiveModalSaved', function () {
            getObjectives();
        });

		$('#GetObjectivesButton').click(function (e) {
            e.preventDefault();
            getObjectives();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getObjectives();
		  }
		});
    });
})();