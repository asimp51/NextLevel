ï»¿(function () {
    $(function () {

        var _$incidentInjuriesTable = $('#IncidentInjuriesTable');
        var _incidentInjuriesService = abp.services.app.incidentInjuries;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentInjuries.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentInjuries.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentInjuries.Delete')
        };

               

		 var _viewIncidentInjuryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuries/ViewincidentInjuryModal',
            modalClass: 'ViewIncidentInjuryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentInjuriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentInjuriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentInjuriesTableFilter').val(),
					employeeNameFilter: $('#EmployeeNameFilterId').val(),
					minSexFilter: $('#MinSexFilterId').val(),
					maxSexFilter: $('#MaxSexFilterId').val(),
					minAgeFilter: $('#MinAgeFilterId').val(),
					maxAgeFilter: $('#MaxAgeFilterId').val(),
					organizationnameFilter: $('#OrganizationnameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					ltDesignationDesignationTitleFilter: $('#LTDesignationDesignationTitleFilterId').val(),
					bodyPartBodyNameFilter: $('#BodyPartBodyNameFilterId').val(),
					injuryNatureInjuryNatureNameFilter: $('#InjuryNatureInjuryNatureNameFilterId').val(),
					incidentTreatmentNameFilter: $('#IncidentTreatmentNameFilterId').val(),
					injuryClassificationNameFilter: $('#InjuryClassificationNameFilterId').val(),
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
                                    window.location="/App/IncidentInjuries/ViewIncidentInjury/" + data.record.incidentInjury.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentInjuries/CreateOrEdit/" + data.record.incidentInjury.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentInjury(data.record.incidentInjury);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentInjury.employeeName",
						 name: "employeeName"   
					},
					{
						targets: 2,
						 data: "incidentInjury.sex",
						 name: "sex"   
					},
					{
						targets: 3,
						 data: "incidentInjury.age",
						 name: "age"   
					},
					{
						targets: 4,
						 data: "incidentInjury.organizationname",
						 name: "organizationname"   
					},
					{
						targets: 5,
						 data: "incidentInjury.description",
						 name: "description"   
					},
					{
						targets: 6,
						 data: "userName" ,
						 name: "userFk.name" 
					},
					{
						targets: 7,
						 data: "organizationUnitDisplayName" ,
						 name: "organizationUnitFk.displayName" 
					},
					{
						targets: 8,
						 data: "ltDesignationDesignationTitle" ,
						 name: "ltDesignationFk.designationTitle" 
					},
					{
						targets: 9,
						 data: "bodyPartBodyName" ,
						 name: "bodyPartFk.bodyName" 
					},
					{
						targets: 10,
						 data: "injuryNatureInjuryNatureName" ,
						 name: "injuryNatureFk.injuryNatureName" 
					},
					{
						targets: 11,
						 data: "incidentTreatmentName" ,
						 name: "incidentTreatmentFk.name" 
					},
					{
						targets: 12,
						 data: "injuryClassificationName" ,
						 name: "injuryClassificationFk.name" 
					},
					{
						targets: 13,
						 data: "incidentIncidentName" ,
						 name: "incidentFk.incidentName" 
					}
            ]
        });

        function getIncidentInjuries() {
            dataTable.ajax.reload();
        }

        function deleteIncidentInjury(incidentInjury) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentInjuriesService.delete({
                            id: incidentInjury.id
                        }).done(function () {
                            getIncidentInjuries(true);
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
            _incidentInjuriesService
                .getIncidentInjuriesToExcel({
				filter : $('#IncidentInjuriesTableFilter').val(),
					employeeNameFilter: $('#EmployeeNameFilterId').val(),
					minSexFilter: $('#MinSexFilterId').val(),
					maxSexFilter: $('#MaxSexFilterId').val(),
					minAgeFilter: $('#MinAgeFilterId').val(),
					maxAgeFilter: $('#MaxAgeFilterId').val(),
					organizationnameFilter: $('#OrganizationnameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					ltDesignationDesignationTitleFilter: $('#LTDesignationDesignationTitleFilterId').val(),
					bodyPartBodyNameFilter: $('#BodyPartBodyNameFilterId').val(),
					injuryNatureInjuryNatureNameFilter: $('#InjuryNatureInjuryNatureNameFilterId').val(),
					incidentTreatmentNameFilter: $('#IncidentTreatmentNameFilterId').val(),
					injuryClassificationNameFilter: $('#InjuryClassificationNameFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentInjuryModalSaved', function () {
            getIncidentInjuries();
        });

		$('#GetIncidentInjuriesButton').click(function (e) {
            e.preventDefault();
            getIncidentInjuries();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentInjuries();
		  }
		});
    });
})();