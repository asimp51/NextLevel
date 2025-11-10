ï»¿(function () {
    $(function () {

        var _$incidentVehicleDamagesTable = $('#IncidentVehicleDamagesTable');
        var _incidentVehicleDamagesService = abp.services.app.incidentVehicleDamages;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentVehicleDamages.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentVehicleDamages.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentVehicleDamages.Delete')
        };

               

		 var _viewIncidentVehicleDamageModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentVehicleDamages/ViewincidentVehicleDamageModal',
            modalClass: 'ViewIncidentVehicleDamageModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentVehicleDamagesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentVehicleDamagesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentVehicleDamagesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					minPartIdFilter: $('#MinPartIdFilterId').val(),
					maxPartIdFilter: $('#MaxPartIdFilterId').val(),
					incidentVehicleVehicleModelFilter: $('#IncidentVehicleVehicleModelFilterId').val()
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
                                    window.location="/App/IncidentVehicleDamages/ViewIncidentVehicleDamage/" + data.record.incidentVehicleDamage.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentVehicleDamages/CreateOrEdit/" + data.record.incidentVehicleDamage.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentVehicleDamage(data.record.incidentVehicleDamage);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentVehicleDamage.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "incidentVehicleDamage.partId",
						 name: "partId"   
					},
					{
						targets: 3,
						 data: "incidentVehicleVehicleModel" ,
						 name: "incidentVehicleFk.vehicleModel" 
					}
            ]
        });

        function getIncidentVehicleDamages() {
            dataTable.ajax.reload();
        }

        function deleteIncidentVehicleDamage(incidentVehicleDamage) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentVehicleDamagesService.delete({
                            id: incidentVehicleDamage.id
                        }).done(function () {
                            getIncidentVehicleDamages(true);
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
            _incidentVehicleDamagesService
                .getIncidentVehicleDamagesToExcel({
				filter : $('#IncidentVehicleDamagesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					minPartIdFilter: $('#MinPartIdFilterId').val(),
					maxPartIdFilter: $('#MaxPartIdFilterId').val(),
					incidentVehicleVehicleModelFilter: $('#IncidentVehicleVehicleModelFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentVehicleDamageModalSaved', function () {
            getIncidentVehicleDamages();
        });

		$('#GetIncidentVehicleDamagesButton').click(function (e) {
            e.preventDefault();
            getIncidentVehicleDamages();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentVehicleDamages();
		  }
		});
    });
})();