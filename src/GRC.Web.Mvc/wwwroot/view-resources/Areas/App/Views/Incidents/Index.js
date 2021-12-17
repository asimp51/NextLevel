(function () {
    $(function () {

        var _$incidentsTable = $('#IncidentsTable');
        var _incidentsService = abp.services.app.incidents;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Incidents.Create'),
            edit: abp.auth.hasPermission('Pages.Incidents.Edit'),
            'delete': abp.auth.hasPermission('Pages.Incidents.Delete')
        };

               

		 var _viewIncidentModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/ViewincidentModal',
            modalClass: 'ViewIncidentModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentsTableFilter').val(),
					minPriorityFilter: $('#MinPriorityFilterId').val(),
					maxPriorityFilter: $('#MaxPriorityFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					minDueDateFilter:  getDateFilter($('#MinDueDateFilterId')),
					maxDueDateFilter:  getDateFilter($('#MaxDueDateFilterId')),
					incidentNameFilter: $('#IncidentNameFilterId').val(),
					incidentDescriptionFilter: $('#IncidentDescriptionFilterId').val(),
					nameReportedbyFilter: $('#NameReportedbyFilterId').val(),
					locationFilter: $('#LocationFilterId').val(),
					latitudeFilter: $('#LatitudeFilterId').val(),
					longitudeFilter: $('#LongitudeFilterId').val(),
					minIncidentDateFilter:  getDateFilter($('#MinIncidentDateFilterId')),
					maxIncidentDateFilter:  getDateFilter($('#MaxIncidentDateFilterId')),
					shiftFilter: $('#ShiftFilterId').val(),
					isEmployeeFilter: $('#IsEmployeeFilterId').val(),
					employeeNameFilter: $('#EmployeeNameFilterId').val(),
					detailInformationFilter: $('#DetailInformationFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					incidentCategoryCategoryNameFilter: $('#IncidentCategoryCategoryNameFilterId').val(),
					incidentSubCategoryNameFilter: $('#IncidentSubCategoryNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val(),
					userName3Filter: $('#UserName3FilterId').val(),
					incidentAnalysisNameFilter: $('#IncidentAnalysisNameFilterId').val(),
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
                                    window.location="/App/Incidents/ViewIncident/" + data.record.incident.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/Incidents/CreateOrEdit/" + data.record.incident.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncident(data.record.incident);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incident.priority",
						 name: "priority"   
					},
					{
						targets: 2,
						 data: "incident.status",
						 name: "status"   
					},
					{
						targets: 3,
						 data: "incident.dueDate",
						 name: "dueDate" ,
					render: function (dueDate) {
						if (dueDate) {
							return moment(dueDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 4,
						 data: "incident.incidentName",
						 name: "incidentName"   
					},
					{
						targets: 5,
						 data: "incident.incidentDescription",
						 name: "incidentDescription"   
					},
					{
						targets: 6,
						 data: "incident.nameReportedby",
						 name: "nameReportedby"   
					},
					{
						targets: 7,
						 data: "incident.location",
						 name: "location"   
					},
					{
						targets: 8,
						 data: "incident.latitude",
						 name: "latitude"   
					},
					{
						targets: 9,
						 data: "incident.longitude",
						 name: "longitude"   
					},
					{
						targets: 10,
						 data: "incident.incidentDate",
						 name: "incidentDate" ,
					render: function (incidentDate) {
						if (incidentDate) {
							return moment(incidentDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 11,
						 data: "incident.shift",
						 name: "shift"   
					},
					{
						targets: 12,
						 data: "incident.isEmployee",
						 name: "isEmployee"  ,
						render: function (isEmployee) {
							if (isEmployee) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 13,
						 data: "incident.employeeName",
						 name: "employeeName"   
					},
					{
						targets: 14,
						 data: "incident.detailInformation",
						 name: "detailInformation"   
					},
					{
						targets: 15,
						 data: "userName" ,
						 name: "assigneeFk.name" 
					},
					{
						targets: 16,
						 data: "incidentCategoryCategoryName" ,
						 name: "incidentCategoryFk.categoryName" 
					},
					{
						targets: 17,
						 data: "incidentSubCategoryName" ,
						 name: "incidentSubCategoryFk.name" 
					},
					{
						targets: 18,
						 data: "userName2" ,
						 name: "reportedByFk.name" 
					},
					{
						targets: 19,
						 data: "userName3" ,
						 name: "employeeFk.name" 
					},
					{
						targets: 20,
						 data: "incidentAnalysisName" ,
						 name: "incidentAnalysisFk.name" 
					},
					{
						targets: 21,
						 data: "incidentTreatmentName" ,
						 name: "incidentTreatmentFk.name" 
					}
            ]
        });

        function getIncidents() {
            dataTable.ajax.reload();
        }

        function deleteIncident(incident) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentsService.delete({
                            id: incident.id
                        }).done(function () {
                            getIncidents(true);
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
            _incidentsService
                .getIncidentsToExcel({
				filter : $('#IncidentsTableFilter').val(),
					minPriorityFilter: $('#MinPriorityFilterId').val(),
					maxPriorityFilter: $('#MaxPriorityFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					minDueDateFilter:  getDateFilter($('#MinDueDateFilterId')),
					maxDueDateFilter:  getDateFilter($('#MaxDueDateFilterId')),
					incidentNameFilter: $('#IncidentNameFilterId').val(),
					incidentDescriptionFilter: $('#IncidentDescriptionFilterId').val(),
					nameReportedbyFilter: $('#NameReportedbyFilterId').val(),
					locationFilter: $('#LocationFilterId').val(),
					latitudeFilter: $('#LatitudeFilterId').val(),
					longitudeFilter: $('#LongitudeFilterId').val(),
					minIncidentDateFilter:  getDateFilter($('#MinIncidentDateFilterId')),
					maxIncidentDateFilter:  getDateFilter($('#MaxIncidentDateFilterId')),
					shiftFilter: $('#ShiftFilterId').val(),
					isEmployeeFilter: $('#IsEmployeeFilterId').val(),
					employeeNameFilter: $('#EmployeeNameFilterId').val(),
					detailInformationFilter: $('#DetailInformationFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					incidentCategoryCategoryNameFilter: $('#IncidentCategoryCategoryNameFilterId').val(),
					incidentSubCategoryNameFilter: $('#IncidentSubCategoryNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val(),
					userName3Filter: $('#UserName3FilterId').val(),
					incidentAnalysisNameFilter: $('#IncidentAnalysisNameFilterId').val(),
					incidentTreatmentNameFilter: $('#IncidentTreatmentNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentModalSaved', function () {
            getIncidents();
        });

		$('#GetIncidentsButton').click(function (e) {
            e.preventDefault();
            getIncidents();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidents();
		  }
		});
    });
})();