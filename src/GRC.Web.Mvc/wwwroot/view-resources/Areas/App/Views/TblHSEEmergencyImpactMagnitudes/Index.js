ï»¿(function () {
    $(function () {

        var _$tblHSEEmergencyImpactMagnitudesTable = $('#TblHSEEmergencyImpactMagnitudesTable');
        var _tblHSEEmergencyImpactMagnitudesService = abp.services.app.tblHSEEmergencyImpactMagnitudes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEEmergencyImpactMagnitudes.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEEmergencyImpactMagnitudes.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEEmergencyImpactMagnitudes.Delete')
        };

               

		 var _viewTblHSEEmergencyImpactMagnitudeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEmergencyImpactMagnitudes/ViewtblHSEEmergencyImpactMagnitudeModal',
            modalClass: 'ViewTblHSEEmergencyImpactMagnitudeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEEmergencyImpactMagnitudesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEEmergencyImpactMagnitudesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEEmergencyImpactMagnitudesTableFilter').val(),
					emergencyImpactMagnitudeNameFilter: $('#EmergencyImpactMagnitudeNameFilterId').val()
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
                                    window.location="/App/TblHSEEmergencyImpactMagnitudes/ViewTblHSEEmergencyImpactMagnitude/" + data.record.tblHSEEmergencyImpactMagnitude.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEEmergencyImpactMagnitudes/CreateOrEdit/" + data.record.tblHSEEmergencyImpactMagnitude.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEEmergencyImpactMagnitude(data.record.tblHSEEmergencyImpactMagnitude);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEEmergencyImpactMagnitude.emergencyImpactMagnitudeName",
						 name: "emergencyImpactMagnitudeName"   
					}
            ]
        });

        function getTblHSEEmergencyImpactMagnitudes() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEEmergencyImpactMagnitude(tblHSEEmergencyImpactMagnitude) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEEmergencyImpactMagnitudesService.delete({
                            id: tblHSEEmergencyImpactMagnitude.id
                        }).done(function () {
                            getTblHSEEmergencyImpactMagnitudes(true);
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
            _tblHSEEmergencyImpactMagnitudesService
                .getTblHSEEmergencyImpactMagnitudesToExcel({
				filter : $('#TblHSEEmergencyImpactMagnitudesTableFilter').val(),
					emergencyImpactMagnitudeNameFilter: $('#EmergencyImpactMagnitudeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEEmergencyImpactMagnitudeModalSaved', function () {
            getTblHSEEmergencyImpactMagnitudes();
        });

		$('#GetTblHSEEmergencyImpactMagnitudesButton').click(function (e) {
            e.preventDefault();
            getTblHSEEmergencyImpactMagnitudes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEEmergencyImpactMagnitudes();
		  }
		});
    });
})();