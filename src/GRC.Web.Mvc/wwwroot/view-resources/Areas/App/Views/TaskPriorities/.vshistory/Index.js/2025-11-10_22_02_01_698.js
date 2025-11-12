ï»¿(function () {
    $(function () {

        var _$taskPrioritiesTable = $('#TaskPrioritiesTable');
        var _taskPrioritiesService = abp.services.app.taskPriorities;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TaskPriorities.Create'),
            edit: abp.auth.hasPermission('Pages.TaskPriorities.Edit'),
            'delete': abp.auth.hasPermission('Pages.TaskPriorities.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskPriorities/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TaskPriorities/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskPriorityModal'
        });       

		 var _viewTaskPriorityModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskPriorities/ViewtaskPriorityModal',
            modalClass: 'ViewTaskPriorityModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$taskPrioritiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _taskPrioritiesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TaskPrioritiesTableFilter').val(),
					priorityNameFilter: $('#PriorityNameFilterId').val(),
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
                                    _viewTaskPriorityModal.open({ id: data.record.taskPriority.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.taskPriority.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTaskPriority(data.record.taskPriority);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "taskPriority.priorityName",
						 name: "priorityName"   
					},
					{
						targets: 2,
						 data: "taskPriority.color",
						 name: "color"   
					}
            ]
        });

        function getTaskPriorities() {
            dataTable.ajax.reload();
        }

        function deleteTaskPriority(taskPriority) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _taskPrioritiesService.delete({
                            id: taskPriority.id
                        }).done(function () {
                            getTaskPriorities(true);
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

        $('#CreateNewTaskPriorityButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _taskPrioritiesService
                .getTaskPrioritiesToExcel({
				filter : $('#TaskPrioritiesTableFilter').val(),
					priorityNameFilter: $('#PriorityNameFilterId').val(),
					colorFilter: $('#ColorFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTaskPriorityModalSaved', function () {
            getTaskPriorities();
        });

		$('#GetTaskPrioritiesButton').click(function (e) {
            e.preventDefault();
            getTaskPriorities();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTaskPriorities();
		  }
		});
    });
})();