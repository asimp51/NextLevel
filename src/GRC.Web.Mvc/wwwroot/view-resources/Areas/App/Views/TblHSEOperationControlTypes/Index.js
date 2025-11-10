ï»¿(function () {
    $(function () {

        var _$tblHSEOperationControlTypesTable = $('#TblHSEOperationControlTypesTable');
        var _tblHSEOperationControlTypesService = abp.services.app.tblHSEOperationControlTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEOperationControlTypes.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEOperationControlTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEOperationControlTypes.Delete')
        };

               

		 var _viewTblHSEOperationControlTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEOperationControlTypes/ViewtblHSEOperationControlTypeModal',
            modalClass: 'ViewTblHSEOperationControlTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEOperationControlTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEOperationControlTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEOperationControlTypesTableFilter').val(),
					operationControlTypeNameFilter: $('#OperationControlTypeNameFilterId').val()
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
                                    window.location="/App/TblHSEOperationControlTypes/ViewTblHSEOperationControlType/" + data.record.tblHSEOperationControlType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEOperationControlTypes/CreateOrEdit/" + data.record.tblHSEOperationControlType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEOperationControlType(data.record.tblHSEOperationControlType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEOperationControlType.operationControlTypeName",
						 name: "operationControlTypeName"   
					}
            ]
        });

        function getTblHSEOperationControlTypes() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEOperationControlType(tblHSEOperationControlType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEOperationControlTypesService.delete({
                            id: tblHSEOperationControlType.id
                        }).done(function () {
                            getTblHSEOperationControlTypes(true);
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
            _tblHSEOperationControlTypesService
                .getTblHSEOperationControlTypesToExcel({
				filter : $('#TblHSEOperationControlTypesTableFilter').val(),
					operationControlTypeNameFilter: $('#OperationControlTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEOperationControlTypeModalSaved', function () {
            getTblHSEOperationControlTypes();
        });

		$('#GetTblHSEOperationControlTypesButton').click(function (e) {
            e.preventDefault();
            getTblHSEOperationControlTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEOperationControlTypes();
		  }
		});
    });
})();