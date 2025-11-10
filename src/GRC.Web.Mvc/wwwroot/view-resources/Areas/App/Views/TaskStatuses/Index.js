ï»¿(function () {
    $(function () {

        var _$taskStatusesTable = $('#TaskStatusesTable');
        var _taskStatusesService = abp.services.app.taskStatuses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TaskStatuses.Create'),
            edit: abp.auth.hasPermission('Pages.TaskStatuses.Edit'),
            'delete': abp.auth.hasPermission('Pages.TaskStatuses.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskStatuses/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TaskStatuses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskStatusModal'
        });       

		 var _viewTaskStatusModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskStatuses/ViewtaskStatusModal',
            modalClass: 'ViewTaskStatusModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$taskStatusesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _taskStatusesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TaskStatusesTableFilter').val(),
					taskNameFilter: $('#TaskNameFilterId').val(),
					colorFilter: $('#ColorFilterId').val()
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
                                    _viewTaskStatusModal.open({ id: data.record.taskStatus.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.taskStatus.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTaskStatus(data.record.taskStatus);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "taskStatus.taskName",
						 name: "taskName"   
					},
					{
						targets: 2,
						 data: "taskStatus.color",
						 name: "color"   
					}
            ]
        });

        function getTaskStatuses() {
            dataTable.ajax.reload();
        }

        function deleteTaskStatus(taskStatus) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _taskStatusesService.delete({
                            id: taskStatus.id
                        }).done(function () {
                            getTaskStatuses(true);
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

        $('#CreateNewTaskStatusButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _taskStatusesService
                .getTaskStatusesToExcel({
				filter : $('#TaskStatusesTableFilter').val(),
					taskNameFilter: $('#TaskNameFilterId').val(),
					colorFilter: $('#ColorFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTaskStatusModalSaved', function () {
            getTaskStatuses();
        });

		$('#GetTaskStatusesButton').click(function (e) {
            e.preventDefault();
            getTaskStatuses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTaskStatuses();
		  }
		});
    });
})();