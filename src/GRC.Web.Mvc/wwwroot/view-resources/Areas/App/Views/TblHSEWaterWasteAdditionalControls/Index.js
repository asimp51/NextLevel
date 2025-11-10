ï»¿(function () {
    $(function () {

        var _$tblHSEWaterWasteAdditionalControlsTable = $('#TblHSEWaterWasteAdditionalControlsTable');
        var _tblHSEWaterWasteAdditionalControlsService = abp.services.app.tblHSEWaterWasteAdditionalControls;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEWaterWasteAdditionalControls.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEWaterWasteAdditionalControls.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEWaterWasteAdditionalControls.Delete')
        };

               

		 var _viewTblHSEWaterWasteAdditionalControlModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEWaterWasteAdditionalControls/ViewtblHSEWaterWasteAdditionalControlModal',
            modalClass: 'ViewTblHSEWaterWasteAdditionalControlModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEWaterWasteAdditionalControlsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEWaterWasteAdditionalControlsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEWaterWasteAdditionalControlsTableFilter').val(),
					waterWasteAdditionalControlNameFilter: $('#WaterWasteAdditionalControlNameFilterId').val()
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
                                    window.location="/App/TblHSEWaterWasteAdditionalControls/ViewTblHSEWaterWasteAdditionalControl/" + data.record.tblHSEWaterWasteAdditionalControl.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEWaterWasteAdditionalControls/CreateOrEdit/" + data.record.tblHSEWaterWasteAdditionalControl.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEWaterWasteAdditionalControl(data.record.tblHSEWaterWasteAdditionalControl);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEWaterWasteAdditionalControl.waterWasteAdditionalControlName",
						 name: "waterWasteAdditionalControlName"   
					}
            ]
        });

        function getTblHSEWaterWasteAdditionalControls() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEWaterWasteAdditionalControl(tblHSEWaterWasteAdditionalControl) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEWaterWasteAdditionalControlsService.delete({
                            id: tblHSEWaterWasteAdditionalControl.id
                        }).done(function () {
                            getTblHSEWaterWasteAdditionalControls(true);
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
            _tblHSEWaterWasteAdditionalControlsService
                .getTblHSEWaterWasteAdditionalControlsToExcel({
				filter : $('#TblHSEWaterWasteAdditionalControlsTableFilter').val(),
					waterWasteAdditionalControlNameFilter: $('#WaterWasteAdditionalControlNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEWaterWasteAdditionalControlModalSaved', function () {
            getTblHSEWaterWasteAdditionalControls();
        });

		$('#GetTblHSEWaterWasteAdditionalControlsButton').click(function (e) {
            e.preventDefault();
            getTblHSEWaterWasteAdditionalControls();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEWaterWasteAdditionalControls();
		  }
		});
    });
})();