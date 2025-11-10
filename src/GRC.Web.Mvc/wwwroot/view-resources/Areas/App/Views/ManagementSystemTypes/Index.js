ï»¿(function () {
    $(function () {

        var _$managementSystemTypesTable = $('#ManagementSystemTypesTable');
        var _managementSystemTypesService = abp.services.app.managementSystemTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ManagementSystemTypes.Create'),
            edit: abp.auth.hasPermission('Pages.ManagementSystemTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.ManagementSystemTypes.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementSystemTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementSystemTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditManagementSystemTypeModal'
        });       

		 var _viewManagementSystemTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementSystemTypes/ViewmanagementSystemTypeModal',
            modalClass: 'ViewManagementSystemTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$managementSystemTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _managementSystemTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ManagementSystemTypesTableFilter').val(),
					managementSystemNameFilter: $('#ManagementSystemNameFilterId').val(),
					managementSystemShortNameFilter: $('#ManagementSystemShortNameFilterId').val()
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
                                    _viewManagementSystemTypeModal.open({ id: data.record.managementSystemType.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.managementSystemType.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteManagementSystemType(data.record.managementSystemType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "managementSystemType.managementSystemName",
						 name: "managementSystemName"   
					},
					{
						targets: 2,
						 data: "managementSystemType.managementSystemShortName",
						 name: "managementSystemShortName"   
					}
            ]
        });

        function getManagementSystemTypes() {
            dataTable.ajax.reload();
        }

        function deleteManagementSystemType(managementSystemType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _managementSystemTypesService.delete({
                            id: managementSystemType.id
                        }).done(function () {
                            getManagementSystemTypes(true);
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

        $('#CreateNewManagementSystemTypeButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _managementSystemTypesService
                .getManagementSystemTypesToExcel({
				filter : $('#ManagementSystemTypesTableFilter').val(),
					managementSystemNameFilter: $('#ManagementSystemNameFilterId').val(),
					managementSystemShortNameFilter: $('#ManagementSystemShortNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditManagementSystemTypeModalSaved', function () {
            getManagementSystemTypes();
        });

		$('#GetManagementSystemTypesButton').click(function (e) {
            e.preventDefault();
            getManagementSystemTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getManagementSystemTypes();
		  }
		});
    });
})();