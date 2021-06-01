(function () {
    $(function () {

        var _$agendaTasksTable = $('#AgendaTasksTable');
        var _agendaTasksService = abp.services.app.agendaTasks;
		var _entityTypeFullName = 'GRC.MRM.AgendaTask';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AgendaTasks.Create'),
            edit: abp.auth.hasPermission('Pages.AgendaTasks.Edit'),
            'delete': abp.auth.hasPermission('Pages.AgendaTasks.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaTasks/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAgendaTaskModal'
        });       

		 var _viewAgendaTaskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaTasks/ViewagendaTaskModal',
            modalClass: 'ViewAgendaTaskModal'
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

        var dataTable = _$agendaTasksTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _agendaTasksService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#AgendaTasksTableFilter').val(),
					minTaskStatusFilter: $('#MinTaskStatusFilterId').val(),
					maxTaskStatusFilter: $('#MaxTaskStatusFilterId').val(),
					minTaskPriorityFilter: $('#MinTaskPriorityFilterId').val(),
					maxTaskPriorityFilter: $('#MaxTaskPriorityFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					taskTitleFilter: $('#TaskTitleFilterId').val(),
					minModuleIdFilter: $('#MinModuleIdFilterId').val(),
					maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
					minProgressFilter: $('#MinProgressFilterId').val(),
					maxProgressFilter: $('#MaxProgressFilterId').val(),
					minMasterRecordIdFilter: $('#MinMasterRecordIdFilterId').val(),
					maxMasterRecordIdFilter: $('#MaxMasterRecordIdFilterId').val(),
					scoreFilter: $('#ScoreFilterId').val(),
					minResultTypeFilter: $('#MinResultTypeFilterId').val(),
					maxResultTypeFilter: $('#MaxResultTypeFilterId').val(),
					resultTypeNameFilter: $('#ResultTypeNameFilterId').val(),
					startValueFilter: $('#StartValueFilterId').val(),
					targetValueFilter: $('#TargetValueFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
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
                                    _viewAgendaTaskModal.open({ id: data.record.agendaTask.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.agendaTask.id });                                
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
                                    entityId: data.record.agendaTask.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteAgendaTask(data.record.agendaTask);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "agendaTask.taskStatus",
						 name: "taskStatus"   
					},
					{
						targets: 2,
						 data: "agendaTask.taskPriority",
						 name: "taskPriority"   
					},
					{
						targets: 3,
						 data: "agendaTask.filePath",
						 name: "filePath"   
					},
					{
						targets: 4,
						 data: "agendaTask.taskTitle",
						 name: "taskTitle"   
					},
					{
						targets: 5,
						 data: "agendaTask.moduleId",
						 name: "moduleId"   
					},
					{
						targets: 6,
						 data: "agendaTask.progress",
						 name: "progress"   
					},
					{
						targets: 7,
						 data: "agendaTask.masterRecordId",
						 name: "masterRecordId"   
					},
					{
						targets: 8,
						 data: "agendaTask.score",
						 name: "score"   
					},
					{
						targets: 9,
						 data: "agendaTask.resultType",
						 name: "resultType"   
					},
					{
						targets: 10,
						 data: "agendaTask.resultTypeName",
						 name: "resultTypeName"   
					},
					{
						targets: 11,
						 data: "agendaTask.startValue",
						 name: "startValue"   
					},
					{
						targets: 12,
						 data: "agendaTask.targetValue",
						 name: "targetValue"   
					},
					{
						targets: 13,
						 data: "userName" ,
						 name: "assignedToFk.name" 
					}
            ]
        });

        function getAgendaTasks() {
            dataTable.ajax.reload();
        }

        function deleteAgendaTask(agendaTask) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _agendaTasksService.delete({
                            id: agendaTask.id
                        }).done(function () {
                            getAgendaTasks(true);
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

        $('#CreateNewAgendaTaskButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _agendaTasksService
                .getAgendaTasksToExcel({
				filter : $('#AgendaTasksTableFilter').val(),
					minTaskStatusFilter: $('#MinTaskStatusFilterId').val(),
					maxTaskStatusFilter: $('#MaxTaskStatusFilterId').val(),
					minTaskPriorityFilter: $('#MinTaskPriorityFilterId').val(),
					maxTaskPriorityFilter: $('#MaxTaskPriorityFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					taskTitleFilter: $('#TaskTitleFilterId').val(),
					minModuleIdFilter: $('#MinModuleIdFilterId').val(),
					maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
					minProgressFilter: $('#MinProgressFilterId').val(),
					maxProgressFilter: $('#MaxProgressFilterId').val(),
					minMasterRecordIdFilter: $('#MinMasterRecordIdFilterId').val(),
					maxMasterRecordIdFilter: $('#MaxMasterRecordIdFilterId').val(),
					scoreFilter: $('#ScoreFilterId').val(),
					minResultTypeFilter: $('#MinResultTypeFilterId').val(),
					maxResultTypeFilter: $('#MaxResultTypeFilterId').val(),
					resultTypeNameFilter: $('#ResultTypeNameFilterId').val(),
					startValueFilter: $('#StartValueFilterId').val(),
					targetValueFilter: $('#TargetValueFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAgendaTaskModalSaved', function () {
            getAgendaTasks();
        });

		$('#GetAgendaTasksButton').click(function (e) {
            e.preventDefault();
            getAgendaTasks();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getAgendaTasks();
		  }
		});
    });
})();