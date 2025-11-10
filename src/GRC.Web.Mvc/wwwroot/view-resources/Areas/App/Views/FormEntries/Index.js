ï»¿(function () {
    $(function () {

        var _$formEntriesTable = $('#FormEntriesTable');
        var _formEntriesService = abp.services.app.formEntries;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.FormEntries.Create'),
            edit: abp.auth.hasPermission('Pages.FormEntries.Edit'),
            'delete': abp.auth.hasPermission('Pages.FormEntries.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/FormEntries/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormEntries/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditFormEntryModal'
                });
                   

		 var _viewFormEntryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FormEntries/ViewformEntryModal',
            modalClass: 'ViewFormEntryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
        }

        var dataTable = _$formEntriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _formEntriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#FormEntriesTableFilter').val(),
					jsonDataFilter: $('#JsonDataFilterId').val(),
					formBuilderFormNameFilter: $('#FormBuilderFormNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewFormEntryModal.open({ id: data.record.formEntry.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.formEntry.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteFormEntry(data.record.formEntry);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "formEntry.jsonData",
						 name: "jsonData"   
					},
					{
						targets: 3,
						 data: "formBuilderFormName" ,
						 name: "formBuilderFk.formName" 
					}
            ]
        });

        function getFormEntries() {
            dataTable.ajax.reload();
        }

        function deleteFormEntry(formEntry) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _formEntriesService.delete({
                            id: formEntry.id
                        }).done(function () {
                            getFormEntries(true);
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

        $('#CreateNewFormEntryButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _formEntriesService
                .getFormEntriesToExcel({
				filter : $('#FormEntriesTableFilter').val(),
					jsonDataFilter: $('#JsonDataFilterId').val(),
					formBuilderFormNameFilter: $('#FormBuilderFormNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditFormEntryModalSaved', function () {
            getFormEntries();
        });

		$('#GetFormEntriesButton').click(function (e) {
            e.preventDefault();
            getFormEntries();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getFormEntries();
		  }
		});
		
		
		
    });
})();
