ï»¿(function () {
    $(function () {

        var _$tblHSESolidWasteTypesTable = $('#TblHSESolidWasteTypesTable');
        var _tblHSESolidWasteTypesService = abp.services.app.tblHSESolidWasteTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSESolidWasteTypes.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSESolidWasteTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSESolidWasteTypes.Delete')
        };

               

		 var _viewTblHSESolidWasteTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSESolidWasteTypes/ViewtblHSESolidWasteTypeModal',
            modalClass: 'ViewTblHSESolidWasteTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSESolidWasteTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSESolidWasteTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSESolidWasteTypesTableFilter').val(),
					solidWasteTypeNameFilter: $('#SolidWasteTypeNameFilterId').val()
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
                                    window.location="/App/TblHSESolidWasteTypes/ViewTblHSESolidWasteType/" + data.record.tblHSESolidWasteType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSESolidWasteTypes/CreateOrEdit/" + data.record.tblHSESolidWasteType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSESolidWasteType(data.record.tblHSESolidWasteType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSESolidWasteType.solidWasteTypeName",
						 name: "solidWasteTypeName"   
					}
            ]
        });

        function getTblHSESolidWasteTypes() {
            dataTable.ajax.reload();
        }

        function deleteTblHSESolidWasteType(tblHSESolidWasteType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSESolidWasteTypesService.delete({
                            id: tblHSESolidWasteType.id
                        }).done(function () {
                            getTblHSESolidWasteTypes(true);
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
            _tblHSESolidWasteTypesService
                .getTblHSESolidWasteTypesToExcel({
				filter : $('#TblHSESolidWasteTypesTableFilter').val(),
					solidWasteTypeNameFilter: $('#SolidWasteTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSESolidWasteTypeModalSaved', function () {
            getTblHSESolidWasteTypes();
        });

		$('#GetTblHSESolidWasteTypesButton').click(function (e) {
            e.preventDefault();
            getTblHSESolidWasteTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSESolidWasteTypes();
		  }
		});
    });
})();