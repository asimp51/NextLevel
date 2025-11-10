ï»¿(function () {
    $(function () {

        var _$recordGroupTypesTable = $('#RecordGroupTypesTable');
        var _recordGroupTypesService = abp.services.app.recordGroupTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RecordGroupTypes.Create'),
            edit: abp.auth.hasPermission('Pages.RecordGroupTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.RecordGroupTypes.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/RecordGroupTypes/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RecordGroupTypes/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditRecordGroupTypeModal'
                });
                   

		 var _viewRecordGroupTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RecordGroupTypes/ViewrecordGroupTypeModal',
            modalClass: 'ViewRecordGroupTypeModal'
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

        var dataTable = _$recordGroupTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _recordGroupTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RecordGroupTypesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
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
                                    _viewRecordGroupTypeModal.open({ id: data.record.recordGroupType.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.recordGroupType.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteRecordGroupType(data.record.recordGroupType);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "recordGroupType.name",
						 name: "name"   
					},
					{
						targets: 3,
						 data: "recordGroupType.description",
						 name: "description"   
					}
            ]
        });

        function getRecordGroupTypes() {
            dataTable.ajax.reload();
        }

        function deleteRecordGroupType(recordGroupType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _recordGroupTypesService.delete({
                            id: recordGroupType.id
                        }).done(function () {
                            getRecordGroupTypes(true);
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

        $('#CreateNewRecordGroupTypeButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _recordGroupTypesService
                .getRecordGroupTypesToExcel({
				filter : $('#RecordGroupTypesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRecordGroupTypeModalSaved', function () {
            getRecordGroupTypes();
        });

		$('#GetRecordGroupTypesButton').click(function (e) {
            e.preventDefault();
            getRecordGroupTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRecordGroupTypes();
		  }
		});
		
		
		
    });
})();
