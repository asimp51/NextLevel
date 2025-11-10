ï»¿(function () {
    $(function () {

        var _$tblHSEWaterWasteUnitsTable = $('#TblHSEWaterWasteUnitsTable');
        var _tblHSEWaterWasteUnitsService = abp.services.app.tblHSEWaterWasteUnits;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEWaterWasteUnits.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEWaterWasteUnits.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEWaterWasteUnits.Delete')
        };

               

		 var _viewTblHSEWaterWasteUnitModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEWaterWasteUnits/ViewtblHSEWaterWasteUnitModal',
            modalClass: 'ViewTblHSEWaterWasteUnitModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEWaterWasteUnitsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEWaterWasteUnitsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEWaterWasteUnitsTableFilter').val(),
					waterWasteUnitNameFilter: $('#WaterWasteUnitNameFilterId').val()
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
                                    window.location="/App/TblHSEWaterWasteUnits/ViewTblHSEWaterWasteUnit/" + data.record.tblHSEWaterWasteUnit.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEWaterWasteUnits/CreateOrEdit/" + data.record.tblHSEWaterWasteUnit.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEWaterWasteUnit(data.record.tblHSEWaterWasteUnit);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEWaterWasteUnit.waterWasteUnitName",
						 name: "waterWasteUnitName"   
					}
            ]
        });

        function getTblHSEWaterWasteUnits() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEWaterWasteUnit(tblHSEWaterWasteUnit) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEWaterWasteUnitsService.delete({
                            id: tblHSEWaterWasteUnit.id
                        }).done(function () {
                            getTblHSEWaterWasteUnits(true);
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
            _tblHSEWaterWasteUnitsService
                .getTblHSEWaterWasteUnitsToExcel({
				filter : $('#TblHSEWaterWasteUnitsTableFilter').val(),
					waterWasteUnitNameFilter: $('#WaterWasteUnitNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEWaterWasteUnitModalSaved', function () {
            getTblHSEWaterWasteUnits();
        });

		$('#GetTblHSEWaterWasteUnitsButton').click(function (e) {
            e.preventDefault();
            getTblHSEWaterWasteUnits();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEWaterWasteUnits();
		  }
		});
    });
})();