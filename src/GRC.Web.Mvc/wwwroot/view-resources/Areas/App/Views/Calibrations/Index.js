(function () {
    $(function () {

        var _$calibrationsTable = $('#CalibrationsTable');
        var _calibrationsService = abp.services.app.calibrations;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Calibrations.Create'),
            edit: abp.auth.hasPermission('Pages.Calibrations.Edit'),
            'delete': abp.auth.hasPermission('Pages.Calibrations.Delete')
        };

               

		 var _viewCalibrationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Calibrations/ViewcalibrationModal',
            modalClass: 'ViewCalibrationModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$calibrationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _calibrationsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#CalibrationsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					modelNoFilter: $('#ModelNoFilterId').val(),
					manufacturerFilter: $('#ManufacturerFilterId').val(),
					manufacturerSerialFilter: $('#ManufacturerSerialFilterId').val(),
					minDateReceivedFilter:  getDateFilter($('#MinDateReceivedFilterId')),
					maxDateReceivedFilter:  getDateFilter($('#MaxDateReceivedFilterId')),
					minCurrentLocationFilter: $('#MinCurrentLocationFilterId').val(),
					maxCurrentLocationFilter: $('#MaxCurrentLocationFilterId').val(),
					minUsageFrequencyFilter: $('#MinUsageFrequencyFilterId').val(),
					maxUsageFrequencyFilter: $('#MaxUsageFrequencyFilterId').val(),
					calibrationFrequencyFilter: $('#CalibrationFrequencyFilterId').val(),
					calibrationMethodFilter: $('#CalibrationMethodFilterId').val(),
					minVerificationDateFilter:  getDateFilter($('#MinVerificationDateFilterId')),
					maxVerificationDateFilter:  getDateFilter($('#MaxVerificationDateFilterId')),
					minVerificationDoneByFilter: $('#MinVerificationDoneByFilterId').val(),
					maxVerificationDoneByFilter: $('#MaxVerificationDoneByFilterId').val(),
					minResultFilter: $('#MinResultFilterId').val(),
					maxResultFilter: $('#MaxResultFilterId').val(),
					minCurrentStatusFilter: $('#MinCurrentStatusFilterId').val(),
					maxCurrentStatusFilter: $('#MaxCurrentStatusFilterId').val(),
					commentsFilter: $('#CommentsFilterId').val(),
					minNextCalibrationDateFilter:  getDateFilter($('#MinNextCalibrationDateFilterId')),
					maxNextCalibrationDateFilter:  getDateFilter($('#MaxNextCalibrationDateFilterId'))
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
                                    window.location="/App/Calibrations/ViewCalibration/" + data.record.calibration.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/Calibrations/CreateOrEdit/" + data.record.calibration.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteCalibration(data.record.calibration);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "calibration.description",
						 name: "description"   
					},
					{
						targets: 2,
						 data: "calibration.modelNo",
						 name: "modelNo"   
					},
					{
						targets: 3,
						 data: "calibration.manufacturer",
						 name: "manufacturer"   
					},
					{
						targets: 4,
						 data: "calibration.manufacturerSerial",
						 name: "manufacturerSerial"   
					},
					{
						targets: 5,
						 data: "calibration.dateReceived",
						 name: "dateReceived" ,
					render: function (dateReceived) {
						if (dateReceived) {
							return moment(dateReceived).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 6,
						 data: "calibration.currentLocation",
						 name: "currentLocation"   
					},
					{
						targets: 7,
						 data: "calibration.usageFrequency",
						 name: "usageFrequency"   
					},
					{
						targets: 8,
						 data: "calibration.calibrationFrequency",
						 name: "calibrationFrequency"   
					},
					{
						targets: 9,
						 data: "calibration.calibrationMethod",
						 name: "calibrationMethod"   
					},
					{
						targets: 10,
						 data: "calibration.verificationDate",
						 name: "verificationDate" ,
					render: function (verificationDate) {
						if (verificationDate) {
							return moment(verificationDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 11,
						 data: "calibration.verificationDoneBy",
						 name: "verificationDoneBy"   
					},
					{
						targets: 12,
						 data: "calibration.result",
						 name: "result"   
					},
					{
						targets: 13,
						 data: "calibration.currentStatus",
						 name: "currentStatus"   
					},
					{
						targets: 14,
						 data: "calibration.comments",
						 name: "comments"   
					},
					{
						targets: 15,
						 data: "calibration.nextCalibrationDate",
						 name: "nextCalibrationDate" ,
					render: function (nextCalibrationDate) {
						if (nextCalibrationDate) {
							return moment(nextCalibrationDate).format('L');
						}
						return "";
					}
			  
					}
            ]
        });

        function getCalibrations() {
            dataTable.ajax.reload();
        }

        function deleteCalibration(calibration) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _calibrationsService.delete({
                            id: calibration.id
                        }).done(function () {
                            getCalibrations(true);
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
            _calibrationsService
                .getCalibrationsToExcel({
				filter : $('#CalibrationsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					modelNoFilter: $('#ModelNoFilterId').val(),
					manufacturerFilter: $('#ManufacturerFilterId').val(),
					manufacturerSerialFilter: $('#ManufacturerSerialFilterId').val(),
					minDateReceivedFilter:  getDateFilter($('#MinDateReceivedFilterId')),
					maxDateReceivedFilter:  getDateFilter($('#MaxDateReceivedFilterId')),
					minCurrentLocationFilter: $('#MinCurrentLocationFilterId').val(),
					maxCurrentLocationFilter: $('#MaxCurrentLocationFilterId').val(),
					minUsageFrequencyFilter: $('#MinUsageFrequencyFilterId').val(),
					maxUsageFrequencyFilter: $('#MaxUsageFrequencyFilterId').val(),
					calibrationFrequencyFilter: $('#CalibrationFrequencyFilterId').val(),
					calibrationMethodFilter: $('#CalibrationMethodFilterId').val(),
					minVerificationDateFilter:  getDateFilter($('#MinVerificationDateFilterId')),
					maxVerificationDateFilter:  getDateFilter($('#MaxVerificationDateFilterId')),
					minVerificationDoneByFilter: $('#MinVerificationDoneByFilterId').val(),
					maxVerificationDoneByFilter: $('#MaxVerificationDoneByFilterId').val(),
					minResultFilter: $('#MinResultFilterId').val(),
					maxResultFilter: $('#MaxResultFilterId').val(),
					minCurrentStatusFilter: $('#MinCurrentStatusFilterId').val(),
					maxCurrentStatusFilter: $('#MaxCurrentStatusFilterId').val(),
					commentsFilter: $('#CommentsFilterId').val(),
					minNextCalibrationDateFilter:  getDateFilter($('#MinNextCalibrationDateFilterId')),
					maxNextCalibrationDateFilter:  getDateFilter($('#MaxNextCalibrationDateFilterId'))
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditCalibrationModalSaved', function () {
            getCalibrations();
        });

		$('#GetCalibrationsButton').click(function (e) {
            e.preventDefault();
            getCalibrations();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getCalibrations();
		  }
		});
    });
})();