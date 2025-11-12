ï»¿(function () {
    $(function () {

        var _$todoStatusesTable = $('#TodoStatusesTable');
        var _todoStatusesService = abp.services.app.todoStatuses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.TodoStatuses.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.TodoStatuses.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.TodoStatuses.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TodoStatuses/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TodoStatuses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTodoStatusModal'
        });       

		 var _viewTodoStatusModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TodoStatuses/ViewtodoStatusModal',
            modalClass: 'ViewTodoStatusModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$todoStatusesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _todoStatusesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TodoStatusesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					colorFilter: $('#ColorFilterId').val(),
					iconFilter: $('#IconFilterId').val()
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
                                    _viewTodoStatusModal.open({ id: data.record.todoStatus.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.todoStatus.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTodoStatus(data.record.todoStatus);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "todoStatus.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "todoStatus.color",
						 name: "color"   
					},
					{
						targets: 3,
						 data: "todoStatus.icon",
						 name: "icon"   
					}
            ]
        });

        function getTodoStatuses() {
            dataTable.ajax.reload();
        }

        function deleteTodoStatus(todoStatus) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _todoStatusesService.delete({
                            id: todoStatus.id
                        }).done(function () {
                            getTodoStatuses(true);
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

        $('#CreateNewTodoStatusButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _todoStatusesService
                .getTodoStatusesToExcel({
				filter : $('#TodoStatusesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					colorFilter: $('#ColorFilterId').val(),
					iconFilter: $('#IconFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTodoStatusModalSaved', function () {
            getTodoStatuses();
        });

		$('#GetTodoStatusesButton').click(function (e) {
            e.preventDefault();
            getTodoStatuses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTodoStatuses();
		  }
		});
    });
})();