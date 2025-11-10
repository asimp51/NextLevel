ï»¿(function () {
    $(function () {

        var _$todoPrioritiesTable = $('#TodoPrioritiesTable');
        var _todoPrioritiesService = abp.services.app.todoPriorities;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.TodoPriorities.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.TodoPriorities.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.TodoPriorities.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TodoPriorities/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TodoPriorities/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTodoPriorityModal'
        });       

		 var _viewTodoPriorityModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TodoPriorities/ViewtodoPriorityModal',
            modalClass: 'ViewTodoPriorityModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$todoPrioritiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _todoPrioritiesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TodoPrioritiesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					iconFilter: $('#IconFilterId').val(),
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
                                    _viewTodoPriorityModal.open({ id: data.record.todoPriority.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.todoPriority.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTodoPriority(data.record.todoPriority);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "todoPriority.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "todoPriority.icon",
						 name: "icon"   
					},
					{
						targets: 3,
						 data: "todoPriority.color",
						 name: "color"   
					}
            ]
        });

        function getTodoPriorities() {
            dataTable.ajax.reload();
        }

        function deleteTodoPriority(todoPriority) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _todoPrioritiesService.delete({
                            id: todoPriority.id
                        }).done(function () {
                            getTodoPriorities(true);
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

        $('#CreateNewTodoPriorityButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _todoPrioritiesService
                .getTodoPrioritiesToExcel({
				filter : $('#TodoPrioritiesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					iconFilter: $('#IconFilterId').val(),
					colorFilter: $('#ColorFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTodoPriorityModalSaved', function () {
            getTodoPriorities();
        });

		$('#GetTodoPrioritiesButton').click(function (e) {
            e.preventDefault();
            getTodoPriorities();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTodoPriorities();
		  }
		});
    });
})();