ï»¿(function () {
    $(function () {

        var _$tblQMSChangeTypesTable = $('#TblQMSChangeTypesTable');
        var _tblQMSChangeTypesService = abp.services.app.tblQMSChangeTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblQMSChangeTypes.Create'),
            edit: abp.auth.hasPermission('Pages.TblQMSChangeTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblQMSChangeTypes.Delete')
        };

               

		 var _viewTblQMSChangeTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSChangeTypes/ViewtblQMSChangeTypeModal',
            modalClass: 'ViewTblQMSChangeTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSChangeTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSChangeTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSChangeTypesTableFilter').val(),
					changeTypeNameFilter: $('#ChangeTypeNameFilterId').val()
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
                                    window.location="/App/TblQMSChangeTypes/ViewTblQMSChangeType/" + data.record.tblQMSChangeType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblQMSChangeTypes/CreateOrEdit/" + data.record.tblQMSChangeType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSChangeType(data.record.tblQMSChangeType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSChangeType.changeTypeName",
						 name: "changeTypeName"   
					}
            ]
        });

        function getTblQMSChangeTypes() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSChangeType(tblQMSChangeType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSChangeTypesService.delete({
                            id: tblQMSChangeType.id
                        }).done(function () {
                            getTblQMSChangeTypes(true);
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
            _tblQMSChangeTypesService
                .getTblQMSChangeTypesToExcel({
				filter : $('#TblQMSChangeTypesTableFilter').val(),
					changeTypeNameFilter: $('#ChangeTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSChangeTypeModalSaved', function () {
            getTblQMSChangeTypes();
        });

		$('#GetTblQMSChangeTypesButton').click(function (e) {
            e.preventDefault();
            getTblQMSChangeTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSChangeTypes();
		  }
		});
    });
})();