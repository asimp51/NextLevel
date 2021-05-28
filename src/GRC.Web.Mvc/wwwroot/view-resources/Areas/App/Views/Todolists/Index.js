(function () {
    $(function () {

        var _$todolistsTable = $('#TodolistsTable');
        var _todolistsService = abp.services.app.todolists;
		var _entityTypeFullName = 'GRC.MRM.Todolist';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Todolists.Create'),
            edit: abp.auth.hasPermission('Pages.Todolists.Edit'),
            'delete': abp.auth.hasPermission('Pages.Todolists.Delete')
        };

               

		 var _viewTodolistModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/ViewtodolistModal',
            modalClass: 'ViewTodolistModal'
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

        var dataTable = _$todolistsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _todolistsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TodolistsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minDueDateFilter:  getDateFilter($('#MinDueDateFilterId')),
					maxDueDateFilter:  getDateFilter($('#MaxDueDateFilterId')),
					minTaskIdFilter: $('#MinTaskIdFilterId').val(),
					maxTaskIdFilter: $('#MaxTaskIdFilterId').val(),
					minProgressFilter: $('#MinProgressFilterId').val(),
					maxProgressFilter: $('#MaxProgressFilterId').val(),
					isCompletedFilter: $('#IsCompletedFilterId').val(),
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
                                    window.location="/App/Todolists/ViewTodolist/" + data.record.todolist.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/Todolists/CreateOrEdit/" + data.record.todolist.id;                                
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
                                    entityId: data.record.todolist.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTodolist(data.record.todolist);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "todolist.title",
						 name: "title"   
					},
					{
						targets: 2,
						 data: "todolist.description",
						 name: "description"   
					},
					{
						targets: 3,
						 data: "todolist.dueDate",
						 name: "dueDate" ,
					render: function (dueDate) {
						if (dueDate) {
							return moment(dueDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 4,
						 data: "todolist.taskId",
						 name: "taskId"   
					},
					{
						targets: 5,
						 data: "todolist.progress",
						 name: "progress"   
					},
					{
						targets: 6,
						 data: "todolist.isCompleted",
						 name: "isCompleted"  ,
						render: function (isCompleted) {
							if (isCompleted) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 7,
						 data: "userName" ,
						 name: "assignedToFk.name" 
					}
            ]
        });

        function getTodolists() {
            dataTable.ajax.reload();
        }

        function deleteTodolist(todolist) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _todolistsService.delete({
                            id: todolist.id
                        }).done(function () {
                            getTodolists(true);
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
            _todolistsService
                .getTodolistsToExcel({
				filter : $('#TodolistsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minDueDateFilter:  getDateFilter($('#MinDueDateFilterId')),
					maxDueDateFilter:  getDateFilter($('#MaxDueDateFilterId')),
					minTaskIdFilter: $('#MinTaskIdFilterId').val(),
					maxTaskIdFilter: $('#MaxTaskIdFilterId').val(),
					minProgressFilter: $('#MinProgressFilterId').val(),
					maxProgressFilter: $('#MaxProgressFilterId').val(),
					isCompletedFilter: $('#IsCompletedFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTodolistModalSaved', function () {
            getTodolists();
        });

		$('#GetTodolistsButton').click(function (e) {
            e.preventDefault();
            getTodolists();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTodolists();
		  }
		});
    });
})();