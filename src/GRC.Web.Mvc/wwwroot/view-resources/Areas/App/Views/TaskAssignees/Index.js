ï»¿(function () {
    $(function () {

        var _$taskAssigneesTable = $('#TaskAssigneesTable');
        var _taskAssigneesService = abp.services.app.taskAssignees;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TaskAssignees.Create'),
            edit: abp.auth.hasPermission('Pages.TaskAssignees.Edit'),
            'delete': abp.auth.hasPermission('Pages.TaskAssignees.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskAssignees/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TaskAssignees/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskAssigneeModal'
        });       

		 var _viewTaskAssigneeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskAssignees/ViewtaskAssigneeModal',
            modalClass: 'ViewTaskAssigneeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$taskAssigneesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _taskAssigneesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TaskAssigneesTableFilter').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					agendaTaskTaskTitleFilter: $('#AgendaTaskTaskTitleFilterId').val()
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
                                    _viewTaskAssigneeModal.open({ id: data.record.taskAssignee.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.taskAssignee.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTaskAssignee(data.record.taskAssignee);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "userName" ,
						 name: "assignedToFk.name" 
					},
					{
						targets: 2,
						 data: "agendaTaskTaskTitle" ,
						 name: "agendaTaskFk.taskTitle" 
					}
            ]
        });

        function getTaskAssignees() {
            dataTable.ajax.reload();
        }

        function deleteTaskAssignee(taskAssignee) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _taskAssigneesService.delete({
                            id: taskAssignee.id
                        }).done(function () {
                            getTaskAssignees(true);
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

        $('#CreateNewTaskAssigneeButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _taskAssigneesService
                .getTaskAssigneesToExcel({
				filter : $('#TaskAssigneesTableFilter').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					agendaTaskTaskTitleFilter: $('#AgendaTaskTaskTitleFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTaskAssigneeModalSaved', function () {
            getTaskAssignees();
        });

		$('#GetTaskAssigneesButton').click(function (e) {
            e.preventDefault();
            getTaskAssignees();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTaskAssignees();
		  }
		});
    });
})();