ï»¿(function () {
    $(function () {

        var _$incidentVehiclesTable = $('#IncidentVehiclesTable');
        var _incidentVehiclesService = abp.services.app.incidentVehicles;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentVehicles.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentVehicles.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentVehicles.Delete')
        };

               

		 var _viewIncidentVehicleModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentVehicles/ViewincidentVehicleModal',
            modalClass: 'ViewIncidentVehicleModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentVehiclesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentVehiclesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentVehiclesTableFilter').val(),
					vehicleMakeFilter: $('#VehicleMakeFilterId').val(),
					vehicleModelFilter: $('#VehicleModelFilterId').val(),
					vehicleRegistrationFilter: $('#VehicleRegistrationFilterId').val(),
					vehicleColorFilter: $('#VehicleColorFilterId').val(),
					vehicleVINFilter: $('#VehicleVINFilterId').val(),
					driverNameFilter: $('#DriverNameFilterId').val(),
					licenseNoFilter: $('#LicenseNoFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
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
                                    window.location="/App/IncidentVehicles/ViewIncidentVehicle/" + data.record.incidentVehicle.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentVehicles/CreateOrEdit/" + data.record.incidentVehicle.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentVehicle(data.record.incidentVehicle);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentVehicle.vehicleMake",
						 name: "vehicleMake"   
					},
					{
						targets: 2,
						 data: "incidentVehicle.vehicleModel",
						 name: "vehicleModel"   
					},
					{
						targets: 3,
						 data: "incidentVehicle.vehicleRegistration",
						 name: "vehicleRegistration"   
					},
					{
						targets: 4,
						 data: "incidentVehicle.vehicleColor",
						 name: "vehicleColor"   
					},
					{
						targets: 5,
						 data: "incidentVehicle.vehicleVIN",
						 name: "vehicleVIN"   
					},
					{
						targets: 6,
						 data: "incidentVehicle.driverName",
						 name: "driverName"   
					},
					{
						targets: 7,
						 data: "incidentVehicle.licenseNo",
						 name: "licenseNo"   
					},
					{
						targets: 8,
						 data: "incidentIncidentName" ,
						 name: "incidentFk.incidentName" 
					}
            ]
        });

        function getIncidentVehicles() {
            dataTable.ajax.reload();
        }

        function deleteIncidentVehicle(incidentVehicle) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentVehiclesService.delete({
                            id: incidentVehicle.id
                        }).done(function () {
                            getIncidentVehicles(true);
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
            _incidentVehiclesService
                .getIncidentVehiclesToExcel({
				filter : $('#IncidentVehiclesTableFilter').val(),
					vehicleMakeFilter: $('#VehicleMakeFilterId').val(),
					vehicleModelFilter: $('#VehicleModelFilterId').val(),
					vehicleRegistrationFilter: $('#VehicleRegistrationFilterId').val(),
					vehicleColorFilter: $('#VehicleColorFilterId').val(),
					vehicleVINFilter: $('#VehicleVINFilterId').val(),
					driverNameFilter: $('#DriverNameFilterId').val(),
					licenseNoFilter: $('#LicenseNoFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentVehicleModalSaved', function () {
            getIncidentVehicles();
        });

		$('#GetIncidentVehiclesButton').click(function (e) {
            e.preventDefault();
            getIncidentVehicles();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentVehicles();
		  }
		});
    });
})();