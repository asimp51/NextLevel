ï»¿(function () {
    $(function () {

        var _$tblFSUnitsTable = $('#TblFSUnitsTable');
        var _tblFSUnitsService = abp.services.app.tblFSUnits;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblFSUnits.Create'),
            edit: abp.auth.hasPermission('Pages.TblFSUnits.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblFSUnits.Delete')
        };

               

		 var _viewTblFSUnitModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblFSUnits/ViewtblFSUnitModal',
            modalClass: 'ViewTblFSUnitModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblFSUnitsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblFSUnitsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblFSUnitsTableFilter').val(),
					unitFilter: $('#UnitFilterId').val()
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
                                    window.location="/App/TblFSUnits/ViewTblFSUnit/" + data.record.tblFSUnit.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblFSUnits/CreateOrEdit/" + data.record.tblFSUnit.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblFSUnit(data.record.tblFSUnit);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblFSUnit.unit",
						 name: "unit"   
					}
            ]
        });

        function getTblFSUnits() {
            dataTable.ajax.reload();
        }

        function deleteTblFSUnit(tblFSUnit) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblFSUnitsService.delete({
                            id: tblFSUnit.id
                        }).done(function () {
                            getTblFSUnits(true);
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
            _tblFSUnitsService
                .getTblFSUnitsToExcel({
				filter : $('#TblFSUnitsTableFilter').val(),
					unitFilter: $('#UnitFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblFSUnitModalSaved', function () {
            getTblFSUnits();
        });

		$('#GetTblFSUnitsButton').click(function (e) {
            e.preventDefault();
            getTblFSUnits();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblFSUnits();
		  }
		});
    });
})();