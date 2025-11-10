ï»¿(function () {
    $(function () {

        var _$tblFSCompositionUnitsTable = $('#TblFSCompositionUnitsTable');
        var _tblFSCompositionUnitsService = abp.services.app.tblFSCompositionUnits;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblFSCompositionUnits.Create'),
            edit: abp.auth.hasPermission('Pages.TblFSCompositionUnits.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblFSCompositionUnits.Delete')
        };

               

		 var _viewTblFSCompositionUnitModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblFSCompositionUnits/ViewtblFSCompositionUnitModal',
            modalClass: 'ViewTblFSCompositionUnitModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblFSCompositionUnitsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblFSCompositionUnitsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblFSCompositionUnitsTableFilter').val(),
					compositionUnitNameFilter: $('#CompositionUnitNameFilterId').val()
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
                                    window.location="/App/TblFSCompositionUnits/ViewTblFSCompositionUnit/" + data.record.tblFSCompositionUnit.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblFSCompositionUnits/CreateOrEdit/" + data.record.tblFSCompositionUnit.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblFSCompositionUnit(data.record.tblFSCompositionUnit);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblFSCompositionUnit.compositionUnitName",
						 name: "compositionUnitName"   
					}
            ]
        });

        function getTblFSCompositionUnits() {
            dataTable.ajax.reload();
        }

        function deleteTblFSCompositionUnit(tblFSCompositionUnit) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblFSCompositionUnitsService.delete({
                            id: tblFSCompositionUnit.id
                        }).done(function () {
                            getTblFSCompositionUnits(true);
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
            _tblFSCompositionUnitsService
                .getTblFSCompositionUnitsToExcel({
				filter : $('#TblFSCompositionUnitsTableFilter').val(),
					compositionUnitNameFilter: $('#CompositionUnitNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblFSCompositionUnitModalSaved', function () {
            getTblFSCompositionUnits();
        });

		$('#GetTblFSCompositionUnitsButton').click(function (e) {
            e.preventDefault();
            getTblFSCompositionUnits();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblFSCompositionUnits();
		  }
		});
    });
})();