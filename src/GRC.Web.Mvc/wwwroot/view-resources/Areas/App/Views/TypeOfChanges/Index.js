(function () {
    $(function () {

        var _$typeOfChangesTable = $('#TypeOfChangesTable');
        var _typeOfChangesService = abp.services.app.typeOfChanges;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TypeOfChanges.Create'),
            edit: abp.auth.hasPermission('Pages.TypeOfChanges.Edit'),
            'delete': abp.auth.hasPermission('Pages.TypeOfChanges.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/TypeOfChanges/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TypeOfChanges/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditTypeOfChangeModal'
                });
                   

		 var _viewTypeOfChangeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TypeOfChanges/ViewtypeOfChangeModal',
            modalClass: 'ViewTypeOfChangeModal'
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

        var dataTable = _$typeOfChangesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _typeOfChangesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TypeOfChangesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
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
                                    _viewTypeOfChangeModal.open({ id: data.record.typeOfChange.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function (data) {
                                return _permissions.edit && !data.record.typeOfChange.isStatic;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.typeOfChange.id });
                            }
                        },
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function (data) {
                                return _permissions.delete && !data.record.typeOfChange.isStatic;
                            },
                            action: function (data) {
                                deleteTypeOfChange(data.record.typeOfChange);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "typeOfChange.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "typeOfChange.description",
						 name: "description"   
					}
            ]
        });

        function getTypeOfChanges() {
            dataTable.ajax.reload();
        }

        function deleteTypeOfChange(typeOfChange) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _typeOfChangesService.delete({
                            id: typeOfChange.id
                        }).done(function () {
                            getTypeOfChanges(true);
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

        $('#CreateNewTypeOfChangeButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _typeOfChangesService
                .getTypeOfChangesToExcel({
				filter : $('#TypeOfChangesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTypeOfChangeModalSaved', function () {
            getTypeOfChanges();
        });

		$('#GetTypeOfChangesButton').click(function (e) {
            e.preventDefault();
            getTypeOfChanges();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTypeOfChanges();
		  }
		});
		
		
		
    });
})();
