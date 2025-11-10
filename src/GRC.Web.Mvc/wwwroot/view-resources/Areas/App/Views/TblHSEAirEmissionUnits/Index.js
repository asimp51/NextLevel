ï»¿(function () {
    $(function () {

        var _$tblHSEAirEmissionUnitsTable = $('#TblHSEAirEmissionUnitsTable');
        var _tblHSEAirEmissionUnitsService = abp.services.app.tblHSEAirEmissionUnits;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEAirEmissionUnits.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEAirEmissionUnits.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEAirEmissionUnits.Delete')
        };

               

		 var _viewTblHSEAirEmissionUnitModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEAirEmissionUnits/ViewtblHSEAirEmissionUnitModal',
            modalClass: 'ViewTblHSEAirEmissionUnitModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEAirEmissionUnitsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEAirEmissionUnitsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEAirEmissionUnitsTableFilter').val(),
					airEmissionUnitNameFilter: $('#AirEmissionUnitNameFilterId').val()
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
                                    window.location="/App/TblHSEAirEmissionUnits/ViewTblHSEAirEmissionUnit/" + data.record.tblHSEAirEmissionUnit.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEAirEmissionUnits/CreateOrEdit/" + data.record.tblHSEAirEmissionUnit.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEAirEmissionUnit(data.record.tblHSEAirEmissionUnit);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEAirEmissionUnit.airEmissionUnitName",
						 name: "airEmissionUnitName"   
					}
            ]
        });

        function getTblHSEAirEmissionUnits() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEAirEmissionUnit(tblHSEAirEmissionUnit) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEAirEmissionUnitsService.delete({
                            id: tblHSEAirEmissionUnit.id
                        }).done(function () {
                            getTblHSEAirEmissionUnits(true);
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
            _tblHSEAirEmissionUnitsService
                .getTblHSEAirEmissionUnitsToExcel({
				filter : $('#TblHSEAirEmissionUnitsTableFilter').val(),
					airEmissionUnitNameFilter: $('#AirEmissionUnitNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEAirEmissionUnitModalSaved', function () {
            getTblHSEAirEmissionUnits();
        });

		$('#GetTblHSEAirEmissionUnitsButton').click(function (e) {
            e.preventDefault();
            getTblHSEAirEmissionUnits();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEAirEmissionUnits();
		  }
		});
    });
})();