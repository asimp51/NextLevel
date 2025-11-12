ï»¿(function () {
    $(function () {

        var _$taskDependenciesTable = $('#TaskDependenciesTable');
        var _taskDependenciesService = abp.services.app.taskDependencies;
		var _entityTypeFullName = 'GRC.MRM.TaskDependency';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TaskDependencies.Create'),
            edit: abp.auth.hasPermission('Pages.TaskDependencies.Edit'),
            'delete': abp.auth.hasPermission('Pages.TaskDependencies.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskDependencies/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TaskDependencies/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskDependencyModal'
        });       

		 var _viewTaskDependencyModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskDependencies/ViewtaskDependencyModal',
            modalClass: 'ViewTaskDependencyModal'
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

        var dataTable = _$taskDependenciesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _taskDependenciesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TaskDependenciesTableFilter').val(),
					minTypeFilter: $('#MinTypeFilterId').val(),
					maxTypeFilter: $('#MaxTypeFilterId').val(),
					minOffsetFilter: $('#MinOffsetFilterId').val(),
					maxOffsetFilter: $('#MaxOffsetFilterId').val(),
					todolistTitleFilter: $('#TodolistTitleFilterId').val()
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
                                    _viewTaskDependencyModal.open({ id: data.record.taskDependency.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.taskDependency.id });                                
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
                                    entityId: data.record.taskDependency.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTaskDependency(data.record.taskDependency);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "taskDependency.type",
						 name: "type"   
					},
					{
						targets: 2,
						 data: "taskDependency.offset",
						 name: "offset"   
					},
					{
						targets: 3,
						 data: "todolistTitle" ,
						 name: "todolistFk.title" 
					}
            ]
        });

        function getTaskDependencies() {
            dataTable.ajax.reload();
        }

        function deleteTaskDependency(taskDependency) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _taskDependenciesService.delete({
                            id: taskDependency.id
                        }).done(function () {
                            getTaskDependencies(true);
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

        $('#CreateNewTaskDependencyButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _taskDependenciesService
                .getTaskDependenciesToExcel({
				filter : $('#TaskDependenciesTableFilter').val(),
					minTypeFilter: $('#MinTypeFilterId').val(),
					maxTypeFilter: $('#MaxTypeFilterId').val(),
					minOffsetFilter: $('#MinOffsetFilterId').val(),
					maxOffsetFilter: $('#MaxOffsetFilterId').val(),
					todolistTitleFilter: $('#TodolistTitleFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTaskDependencyModalSaved', function () {
            getTaskDependencies();
        });

		$('#GetTaskDependenciesButton').click(function (e) {
            e.preventDefault();
            getTaskDependencies();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTaskDependencies();
		  }
		});
    });
})();