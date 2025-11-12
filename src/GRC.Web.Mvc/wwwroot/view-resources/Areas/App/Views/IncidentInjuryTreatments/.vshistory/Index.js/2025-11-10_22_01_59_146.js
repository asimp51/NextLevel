ï»¿(function () {
    $(function () {

        var _$incidentInjuryTreatmentsTable = $('#IncidentInjuryTreatmentsTable');
        var _incidentInjuryTreatmentsService = abp.services.app.incidentInjuryTreatments;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentInjuryTreatments.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentInjuryTreatments.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentInjuryTreatments.Delete')
        };

               

		 var _viewIncidentInjuryTreatmentModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuryTreatments/ViewincidentInjuryTreatmentModal',
            modalClass: 'ViewIncidentInjuryTreatmentModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentInjuryTreatmentsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentInjuryTreatmentsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentInjuryTreatmentsTableFilter').val(),
					incidentInjuryEmployeeNameFilter: $('#IncidentInjuryEmployeeNameFilterId').val(),
					incidentTreatmentNameFilter: $('#IncidentTreatmentNameFilterId').val()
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
                                    window.location="/App/IncidentInjuryTreatments/ViewIncidentInjuryTreatment/" + data.record.incidentInjuryTreatment.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentInjuryTreatments/CreateOrEdit/" + data.record.incidentInjuryTreatment.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentInjuryTreatment(data.record.incidentInjuryTreatment);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentInjuryEmployeeName" ,
						 name: "incidentInjuryFk.employeeName" 
					},
					{
						targets: 2,
						 data: "incidentTreatmentName" ,
						 name: "incidentTreatmentFk.name" 
					}
            ]
        });

        function getIncidentInjuryTreatments() {
            dataTable.ajax.reload();
        }

        function deleteIncidentInjuryTreatment(incidentInjuryTreatment) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentInjuryTreatmentsService.delete({
                            id: incidentInjuryTreatment.id
                        }).done(function () {
                            getIncidentInjuryTreatments(true);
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
            _incidentInjuryTreatmentsService
                .getIncidentInjuryTreatmentsToExcel({
				filter : $('#IncidentInjuryTreatmentsTableFilter').val(),
					incidentInjuryEmployeeNameFilter: $('#IncidentInjuryEmployeeNameFilterId').val(),
					incidentTreatmentNameFilter: $('#IncidentTreatmentNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentInjuryTreatmentModalSaved', function () {
            getIncidentInjuryTreatments();
        });

		$('#GetIncidentInjuryTreatmentsButton').click(function (e) {
            e.preventDefault();
            getIncidentInjuryTreatments();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentInjuryTreatments();
		  }
		});
    });
})();