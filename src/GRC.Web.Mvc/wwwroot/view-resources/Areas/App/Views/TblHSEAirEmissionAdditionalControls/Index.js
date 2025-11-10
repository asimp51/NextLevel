ï»¿(function () {
    $(function () {

        var _$tblHSEAirEmissionAdditionalControlsTable = $('#TblHSEAirEmissionAdditionalControlsTable');
        var _tblHSEAirEmissionAdditionalControlsService = abp.services.app.tblHSEAirEmissionAdditionalControls;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEAirEmissionAdditionalControls.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEAirEmissionAdditionalControls.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEAirEmissionAdditionalControls.Delete')
        };

               

		 var _viewTblHSEAirEmissionAdditionalControlModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEAirEmissionAdditionalControls/ViewtblHSEAirEmissionAdditionalControlModal',
            modalClass: 'ViewTblHSEAirEmissionAdditionalControlModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEAirEmissionAdditionalControlsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEAirEmissionAdditionalControlsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEAirEmissionAdditionalControlsTableFilter').val(),
					airEmissionAdditionalControlNameFilter: $('#AirEmissionAdditionalControlNameFilterId').val()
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
                                    window.location="/App/TblHSEAirEmissionAdditionalControls/ViewTblHSEAirEmissionAdditionalControl/" + data.record.tblHSEAirEmissionAdditionalControl.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEAirEmissionAdditionalControls/CreateOrEdit/" + data.record.tblHSEAirEmissionAdditionalControl.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEAirEmissionAdditionalControl(data.record.tblHSEAirEmissionAdditionalControl);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEAirEmissionAdditionalControl.airEmissionAdditionalControlName",
						 name: "airEmissionAdditionalControlName"   
					}
            ]
        });

        function getTblHSEAirEmissionAdditionalControls() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEAirEmissionAdditionalControl(tblHSEAirEmissionAdditionalControl) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEAirEmissionAdditionalControlsService.delete({
                            id: tblHSEAirEmissionAdditionalControl.id
                        }).done(function () {
                            getTblHSEAirEmissionAdditionalControls(true);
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
            _tblHSEAirEmissionAdditionalControlsService
                .getTblHSEAirEmissionAdditionalControlsToExcel({
				filter : $('#TblHSEAirEmissionAdditionalControlsTableFilter').val(),
					airEmissionAdditionalControlNameFilter: $('#AirEmissionAdditionalControlNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEAirEmissionAdditionalControlModalSaved', function () {
            getTblHSEAirEmissionAdditionalControls();
        });

		$('#GetTblHSEAirEmissionAdditionalControlsButton').click(function (e) {
            e.preventDefault();
            getTblHSEAirEmissionAdditionalControls();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEAirEmissionAdditionalControls();
		  }
		});
    });
})();