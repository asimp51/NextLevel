ï»¿(function () {
    $(function () {

        var _$tblHSEMSDSTypesTable = $('#TblHSEMSDSTypesTable');
        var _tblHSEMSDSTypesService = abp.services.app.tblHSEMSDSTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEMSDSTypes.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEMSDSTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEMSDSTypes.Delete')
        };

               

		 var _viewTblHSEMSDSTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEMSDSTypes/ViewtblHSEMSDSTypeModal',
            modalClass: 'ViewTblHSEMSDSTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEMSDSTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEMSDSTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEMSDSTypesTableFilter').val(),
					mSDSTypeNameFilter: $('#MSDSTypeNameFilterId').val()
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
                                    window.location="/App/TblHSEMSDSTypes/ViewTblHSEMSDSType/" + data.record.tblHSEMSDSType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEMSDSTypes/CreateOrEdit/" + data.record.tblHSEMSDSType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEMSDSType(data.record.tblHSEMSDSType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEMSDSType.msdsTypeName",
						 name: "msdsTypeName"   
					}
            ]
        });

        function getTblHSEMSDSTypes() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEMSDSType(tblHSEMSDSType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEMSDSTypesService.delete({
                            id: tblHSEMSDSType.id
                        }).done(function () {
                            getTblHSEMSDSTypes(true);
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
            _tblHSEMSDSTypesService
                .getTblHSEMSDSTypesToExcel({
				filter : $('#TblHSEMSDSTypesTableFilter').val(),
					mSDSTypeNameFilter: $('#MSDSTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEMSDSTypeModalSaved', function () {
            getTblHSEMSDSTypes();
        });

		$('#GetTblHSEMSDSTypesButton').click(function (e) {
            e.preventDefault();
            getTblHSEMSDSTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEMSDSTypes();
		  }
		});
    });
})();