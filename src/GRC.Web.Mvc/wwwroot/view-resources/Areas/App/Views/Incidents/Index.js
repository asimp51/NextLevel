ï»¿(function () {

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


		var _createOrEditModal = new app.ModalManager({
			viewUrl: abp.appPath + 'App/IncidentResponces/CreateOrEditModal',
			scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentResponces/_CreateOrEditModal.js',
			modalClass: 'CreateOrEditIncidentResponceModal'
		});
		var _createOrEditModal1 = new app.XLModalManager({
			viewUrl: abp.appPath + 'App/Incidents/CreateOrEditModal',
			scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_CreateModal.js',
			modalClass: 'CreateIncidentModal'
		});
		var _sendEmailModal = new app.ModalManager({
			viewUrl: abp.appPath + 'App/Incidents/SendEmail',
			scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviews/MinutesView.js',
			modalClass: 'SendEmailModal'
		});
		abp.event.on('app.SendEmail', function () {
			debugger
			_sendEmailModal.open();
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
			bFilter: false,

			listAction: {
				ajaxFunction: _incidentsService.getAll,
				inputFilter: function () {
					return {
						filter: $('#IncidentsTableFilter').val(),
						minPriorityFilter: $('#MinPriorityFilterId').val(),
						maxPriorityFilter: $('#MaxPriorityFilterId').val(),
						minStatusFilter: $('#MinStatusFilterId').val(),
						maxStatusFilter: $('#MaxStatusFilterId').val(),
						//minDueDateFilter:  getDateFilter($('#MinDueDateFilterId')),
						//maxDueDateFilter:  getDateFilter($('#MaxDueDateFilterId')),
						incidentNameFilter: $('#IncidentNameFilterId').val(),
						incidentDescriptionFilter: $('#IncidentDescriptionFilterId').val(),
						nameReportedbyFilter: $('#NameReportedbyFilterId').val(),
						locationFilter: $('#LocationFilterId').val(),
						latitudeFilter: $('#LatitudeFilterId').val(),
						longitudeFilter: $('#LongitudeFilterId').val(),
						//minIncidentDateFilter:  getDateFilter($('#MinIncidentDateFilterId')),
						//maxIncidentDateFilter:  getDateFilter($('#MaxIncidentDateFilterId')),
						shiftFilter: $('#ShiftFilterId').val(),
						isEmployeeFilter: $('#IsEmployeeFilterId').val(),
						employeeNameFilter: $('#EmployeeNameFilterId').val(),
						detailInformationFilter: $('#DetailInformationFilterId').val(),
						siteFilter: $('#SiteFilterId').val(),
						minClassificationFilter: $('#MinClassificationFilterId').val(),
						maxClassificationFilter: $('#MaxClassificationFilterId').val(),
						minIsSafeFilter: $('#MinIsSafeFilterId').val(),
						maxIsSafeFilter: $('#MaxIsSafeFilterId').val(),
						observationSituationFilter: $('#ObservationSituationFilterId').val(),
						observationInvolvedFilter: $('#ObservationInvolvedFilterId').val(),
						observationLocationFilter: $('#ObservationLocationFilterId').val(),
						observationShiftFilter: $('#ObservationShiftFilterId').val(),
						minObservationWitnessFilter: $('#MinObservationWitnessFilterId').val(),
						maxObservationWitnessFilter: $('#MaxObservationWitnessFilterId').val(),
						observationWintnessNameFilter: $('#ObservationWintnessNameFilterId').val(),
						minObservationNotificationFilter: $('#MinObservationNotificationFilterId').val(),
						maxObservationNotificationFilter: $('#MaxObservationNotificationFilterId').val(),
						activitiesFilter: $('#ActivitiesFilterId').val(),
						equipmentFilter: $('#EquipmentFilterId').val(),
						whatHappendFilter: $('#WhatHappendFilterId').val(),
						minEquipSpecifiedFilter: $('#MinEquipSpecifiedFilterId').val(),
						maxEquipSpecifiedFilter: $('#MaxEquipSpecifiedFilterId').val(),
						minEquipAvailableFilter: $('#MinEquipAvailableFilterId').val(),
						maxEquipAvailableFilter: $('#MaxEquipAvailableFilterId').val(),
						minEquipUsedFilter: $('#MinEquipUsedFilterId').val(),
						maxEquipUsedFilter: $('#MaxEquipUsedFilterId').val(),
						minIncidentNotifiedFilter: $('#MinIncidentNotifiedFilterId').val(),
						maxIncidentNotifiedFilter: $('#MaxIncidentNotifiedFilterId').val(),
						incidentNotifiedNameFilter: $('#IncidentNotifiedNameFilterId').val(),
						minIncidentAnyWitnessFilter: $('#MinIncidentAnyWitnessFilterId').val(),
						maxIncidentAnyWitnessFilter: $('#MaxIncidentAnyWitnessFilterId').val(),
						incidentWitnessNameFilter: $('#IncidentWitnessNameFilterId').val(),
						minWeatherConditionFilter: $('#MinWeatherConditionFilterId').val(),
						maxWeatherConditionFilter: $('#MaxWeatherConditionFilterId').val(),
						minPoliceCalledFilter: $('#MinPoliceCalledFilterId').val(),
						maxPoliceCalledFilter: $('#MaxPoliceCalledFilterId').val(),
						policeDescriptionFilter: $('#PoliceDescriptionFilterId').val(),
						possibleCauseFilter: $('#PossibleCauseFilterId').val(),
						possibleActionFilter: $('#PossibleActionFilterId').val(),
						userNameFilter: $('#UserNameFilterId').val(),
						incidentCategoryCategoryNameFilter: $('#IncidentCategoryCategoryNameFilterId').val(),
						incidentSubCategoryNameFilter: $('#IncidentSubCategoryNameFilterId').val(),
						userName2Filter: $('#UserName2FilterId').val(),
						userName3Filter: $('#UserName3FilterId').val(),
						incidentAnalysisNameFilter: $('#IncidentAnalysisNameFilterId').val(),
						incidentTreatmentNameFilter: $('#IncidentTreatmentNameFilterId').val(),
						userName4Filter: $('#UserName4FilterId').val(),
						organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
						incidentUnsafeConditionNameFilter: $('#IncidentUnsafeConditionNameFilterId').val(),
						incidentUnsafePeopleNameFilter: $('#IncidentUnsafePeopleNameFilterId').val(),
						incidentPreventionNameFilter: $('#IncidentPreventionNameFilterId').val()
					};
				}
			},
			columnDefs: [
				{
					//width: 120,
					targets: 7,
					data: null,
					orderable: false,
					autoWidth: false,
					defaultContent: '',
					rowAction: {
						cssClass: '',
						text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
						items: [
							{
								text: app.localize('Response'),
								visible: function (data) {
									debugger
									return data.record.incident.isSubmit && (data.record.incident.status != 4) && data.record.isReviewer && _permissions.edit;
								},
								action: function (data) {
									window.location = "/App/Incidents/CreateOrEdit/" + data.record.incident.id;

									//	_createOrEditModal.open({ Incidentid: data.record.incident.id });
								}
							},
							//{
							//	text: app.localize('Report'),
							//	//visible: function (data) {
							//	//	debugger;
							//	//	if (data.record.incident.reportable!=null)
							//	//		return data.record.incident.reportable;
							//	//},
							//	action: function (data) {
							//		_createOrEditModal1.open({ id: data.record.incident.id });
							//	}
							//},
							{
								text: app.localize('Edit'),
								visible: function (data) {
									return !data.record.incident.isSubmit && _permissions.edit && data.record.incident.creatorUserId == abp.session.userId;
								},
								action: function (data) {
									window.location = "/App/Incidents/CreateOrEdit/" + data.record.incident.id;
								}
							},
							{
								text: app.localize('View'),
								visible: function (data) {
									return data.record.incident.isSubmit && (data.record.incident.status == 4) && data.record.isReviewer && _permissions.edit || data.record.incident.creatorUserId == abp.session.userId;
								},
								action: function (data) {
									window.location = "/App/Incidents/CreateOrEdit/" + data.record.incident.id;
								}
							},
							{
								text: app.localize('Report'),
								//visible: function (data) {
								//	return;
								//},
								action: function (data) {
									//window.location = "/App/Incidents/CreateOrEdit/" + data.record.incident.id;
									window.open("/App/Incidents/Report/" + data.record.incident.id, '_blank');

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
					targets: 0,
					data: "incident.autoCode",
					name: "id",
					render: function (id, type, row, meta) {
						debugger
						if (row.taskCount > 0) {
							return id + "<span style='font-size: 1em; color: #f10909;' id=" + id + "><i class='fas fa-flag ml-2'></i></span>";
							//   return Status + " %";
						}

						return id;
					}
				},
				{
					targets: 1,
					data: "organizationUnitDisplayName",
					name: "organizationUnitDisplayName"
				},
				{
					targets: 2,
					data: "incident.incidentCategoryId",
					name: "incidentCategoryId",
					render: (data, type, row, meta) => {
						var Category = {
							1:
							{
								'title': 'Accident',
								'class': 'badge-warning'
							},
							2:
							{
								'title': 'Near Miss',
								'class': 'badge-success'
							},
							3:
							{
								'title': 'Observation',
								'class': 'badge-warning'
							},


						};
						if (typeof Category[data] === 'undefined') {
							return data;
						}
						return '<span>' + Category[data].title + '</span>';


					}

				},
				//{
				//	targets: 3,
				//	data: "incidentSubCategoryName",
				//	name: "incidentSubCategoryName",

				//},
				{
					targets: 3,
					data: "incident.incidentDate",
					name: "incidentDate",
					render: function (incidentDate) {
						if (incidentDate) {
							return moment.utc(incidentDate).format('L LT');
						}
						return "";
					}

				},
				{
					targets: 4,
					"sortable": false,
					data: "userName4",
					name: "userFk.FullName",

					render: function (userName2, type, row, meta) {
						var $container = $("<span/>");
						var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.incident.creatorUserId;

						if (profilePicture) {
							var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
							var $img = $("<img/>")
								.addClass("profile-image-sm rounded-circle mr-2")
								.attr("src", profilePicture);

							$link.append($img);
							$container.append($link);
						}

						$container.append(userName2);
						return $container[0].outerHTML;
					}
				},
				{
					targets: 5,
					data: "incident.status",
					name: "status",
					render: (data, type, row, meta) => {
						var Type = {
							1:
							{
								'title': 'Initiated (Not Submitted)',
								'class': 'label kt-badge kt-badge--danger kt-badge--inline'
							},
							2:
							{
								'title': 'QHSE Review',
								'class': 'label kt-badge kt-badge--info kt-badge--inline'
							},
							3:
							{
								'title': 'In Process',
								'class': 'label kt-badge kt-badge--warning kt-badge--inline'
							},
							4:
							{
								'title': 'Closed',
								'class': 'label kt-badge kt-badge--success kt-badge--inline'
							},
							//5:
							//{
							//	'title': 'In Process',
							//	'class': 'label kt-badge kt-badge--secondary kt-badge--inline'
							//},


						};
						if (typeof Type[data] === 'undefined') {
							return '';
						}
						return '<span style="white-space: nowrap;" class="' + Type[data].class + '">' + Type[data].title + '</span>';


					}

				},
				//{
				//	targets: 6,
				//	 data: "incident.nameReportedby",
				//	 name: "nameReportedby"   
				//},
				//{
				//	targets: 7,
				//	 data: "incident.location",
				//	 name: "location"   
				//},
				//{
				//	targets: 8,
				//	 data: "incident.latitude",
				//	 name: "latitude"   
				//},
				//{
				//	targets: 9,
				//	 data: "incident.longitude",
				//	 name: "longitude"   
				//},
				//{
				//	targets: 10,
				//	 data: "incident.incidentDate",
				//	 name: "incidentDate" ,
				//render: function (incidentDate) {
				//	if (incidentDate) {
				//		return moment(incidentDate).format('L');
				//	}
				//	return "";
				//}

				//},
				//{
				//	targets: 11,
				//	 data: "incident.shift",
				//	 name: "shift"   
				//},
				//{
				//	targets: 12,
				//	 data: "incident.isEmployee",
				//	 name: "isEmployee"  ,
				//	render: function (isEmployee) {
				//		if (isEmployee) {
				//			return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
				//		}
				//		return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
				//}

				//},
				//{
				//	targets: 13,
				//	 data: "incident.employeeName",
				//	 name: "employeeName"   
				//},
				//{
				//	targets: 14,
				//	 data: "incident.detailInformation",
				//	 name: "detailInformation"   
				//},
				//{
				//	targets: 15,
				//	 data: "incident.site",
				//	 name: "site"   
				//},
				//{
				//	targets: 16,
				//	 data: "incident.classification",
				//	 name: "classification"   
				//},
				//{
				//	targets: 17,
				//	 data: "incident.isSafe",
				//	 name: "isSafe"   
				//},
				//{
				//	targets: 18,
				//	 data: "incident.observationSituation",
				//	 name: "observationSituation"   
				//},
				//{
				//	targets: 19,
				//	 data: "incident.observationInvolved",
				//	 name: "observationInvolved"   
				//},
				//{
				//	targets: 20,
				//	 data: "incident.observationLocation",
				//	 name: "observationLocation"   
				//},
				//{
				//	targets: 21,
				//	 data: "incident.observationShift",
				//	 name: "observationShift"   
				//},
				//{
				//	targets: 22,
				//	 data: "incident.observationWitness",
				//	 name: "observationWitness"   
				//},
				//{
				//	targets: 23,
				//	 data: "incident.observationWintnessName",
				//	 name: "observationWintnessName"   
				//},
				//{
				//	targets: 24,
				//	 data: "incident.observationNotification",
				//	 name: "observationNotification"   
				//},
				//{
				//	targets: 25,
				//	 data: "incident.activities",
				//	 name: "activities"   
				//},
				//{
				//	targets: 26,
				//	 data: "incident.equipment",
				//	 name: "equipment"   
				//},
				//{
				//	targets: 27,
				//	 data: "incident.whatHappend",
				//	 name: "whatHappend"   
				//},
				//{
				//	targets: 28,
				//	 data: "incident.equipSpecified",
				//	 name: "equipSpecified"   
				//},
				//{
				//	targets: 29,
				//	 data: "incident.equipAvailable",
				//	 name: "equipAvailable"   
				//},
				//{
				//	targets: 30,
				//	 data: "incident.equipUsed",
				//	 name: "equipUsed"   
				//},
				//{
				//	targets: 31,
				//	 data: "incident.incidentNotified",
				//	 name: "incidentNotified"   
				//},
				//{
				//	targets: 32,
				//	 data: "incident.incidentNotifiedName",
				//	 name: "incidentNotifiedName"   
				//},
				//{
				//	targets: 33,
				//	 data: "incident.incidentAnyWitness",
				//	 name: "incidentAnyWitness"   
				//},
				//{
				//	targets: 34,
				//	 data: "incident.incidentWitnessName",
				//	 name: "incidentWitnessName"   
				//},
				//{
				//	targets: 35,
				//	 data: "incident.weatherCondition",
				//	 name: "weatherCondition"   
				//},
				//{
				//	targets: 36,
				//	 data: "incident.policeCalled",
				//	 name: "policeCalled"   
				//},
				//{
				//	targets: 37,
				//	 data: "incident.policeDescription",
				//	 name: "policeDescription"   
				//},
				//{
				//	targets: 38,
				//	 data: "incident.possibleCause",
				//	 name: "possibleCause"   
				//},
				//{
				//	targets: 39,
				//	 data: "incident.possibleAction",
				//	 name: "possibleAction"   
				//},
				//{
				//	targets: 40,
				//	 data: "userName" ,
				//	 name: "assigneeFk.name" 
				//},
				//{
				//	targets: 41,
				//	 data: "incidentCategoryCategoryName" ,
				//	 name: "incidentCategoryFk.categoryName" 
				//},
				//{
				//	targets: 42,
				//	 data: "incidentSubCategoryName" ,
				//	 name: "incidentSubCategoryFk.name" 
				//},
				//{
				//	targets: 43,
				//	 data: "userName2" ,
				//	 name: "reportedByFk.name" 
				//},
				//{
				//	targets: 44,
				//	 data: "userName3" ,
				//	 name: "employeeFk.name" 
				//},
				//{
				//	targets: 45,
				//	 data: "incidentAnalysisName" ,
				//	 name: "incidentAnalysisFk.name" 
				//},
				//{
				//	targets: 46,
				//	 data: "incidentTreatmentName" ,
				//	 name: "incidentTreatmentFk.name" 
				//},
				//{
				//	targets: 47,
				//	 data: "userName4" ,
				//	 name: "assaultUserFk.name" 
				//},
				//{
				//	targets: 48,
				//	 data: "organizationUnitDisplayName" ,
				//	 name: "assaultDepartmentFk.displayName" 
				//},
				//{
				//	targets: 49,
				//	 data: "incidentUnsafeConditionName" ,
				//	 name: "incidentUnsafeConditionFk.name" 
				//},
				//{
				//	targets: 50,
				//	 data: "incidentUnsafePeopleName" ,
				//	 name: "incidentUnsafePeopleFk.name" 
				//},
				{
					targets: 6,
					data: "taskCount",
					name: "taskCount",
					render: function (taskCount) {
						return "<span class='badge1 bg-danger-500 ml-2'>" + taskCount + " </span>";
					}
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
					filter: $('#IncidentsTableFilter').val(),
					minPriorityFilter: $('#MinPriorityFilterId').val(),
					maxPriorityFilter: $('#MaxPriorityFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					minDueDateFilter: getDateFilter($('#MinDueDateFilterId')),
					maxDueDateFilter: getDateFilter($('#MaxDueDateFilterId')),
					incidentNameFilter: $('#IncidentNameFilterId').val(),
					incidentDescriptionFilter: $('#IncidentDescriptionFilterId').val(),
					nameReportedbyFilter: $('#NameReportedbyFilterId').val(),
					locationFilter: $('#LocationFilterId').val(),
					latitudeFilter: $('#LatitudeFilterId').val(),
					longitudeFilter: $('#LongitudeFilterId').val(),
					minIncidentDateFilter: getDateFilter($('#MinIncidentDateFilterId')),
					maxIncidentDateFilter: getDateFilter($('#MaxIncidentDateFilterId')),
					shiftFilter: $('#ShiftFilterId').val(),
					isEmployeeFilter: $('#IsEmployeeFilterId').val(),
					employeeNameFilter: $('#EmployeeNameFilterId').val(),
					detailInformationFilter: $('#DetailInformationFilterId').val(),
					siteFilter: $('#SiteFilterId').val(),
					minClassificationFilter: $('#MinClassificationFilterId').val(),
					maxClassificationFilter: $('#MaxClassificationFilterId').val(),
					minIsSafeFilter: $('#MinIsSafeFilterId').val(),
					maxIsSafeFilter: $('#MaxIsSafeFilterId').val(),
					observationSituationFilter: $('#ObservationSituationFilterId').val(),
					observationInvolvedFilter: $('#ObservationInvolvedFilterId').val(),
					observationLocationFilter: $('#ObservationLocationFilterId').val(),
					observationShiftFilter: $('#ObservationShiftFilterId').val(),
					minObservationWitnessFilter: $('#MinObservationWitnessFilterId').val(),
					maxObservationWitnessFilter: $('#MaxObservationWitnessFilterId').val(),
					observationWintnessNameFilter: $('#ObservationWintnessNameFilterId').val(),
					minObservationNotificationFilter: $('#MinObservationNotificationFilterId').val(),
					maxObservationNotificationFilter: $('#MaxObservationNotificationFilterId').val(),
					activitiesFilter: $('#ActivitiesFilterId').val(),
					equipmentFilter: $('#EquipmentFilterId').val(),
					whatHappendFilter: $('#WhatHappendFilterId').val(),
					minEquipSpecifiedFilter: $('#MinEquipSpecifiedFilterId').val(),
					maxEquipSpecifiedFilter: $('#MaxEquipSpecifiedFilterId').val(),
					minEquipAvailableFilter: $('#MinEquipAvailableFilterId').val(),
					maxEquipAvailableFilter: $('#MaxEquipAvailableFilterId').val(),
					minEquipUsedFilter: $('#MinEquipUsedFilterId').val(),
					maxEquipUsedFilter: $('#MaxEquipUsedFilterId').val(),
					minIncidentNotifiedFilter: $('#MinIncidentNotifiedFilterId').val(),
					maxIncidentNotifiedFilter: $('#MaxIncidentNotifiedFilterId').val(),
					incidentNotifiedNameFilter: $('#IncidentNotifiedNameFilterId').val(),
					minIncidentAnyWitnessFilter: $('#MinIncidentAnyWitnessFilterId').val(),
					maxIncidentAnyWitnessFilter: $('#MaxIncidentAnyWitnessFilterId').val(),
					incidentWitnessNameFilter: $('#IncidentWitnessNameFilterId').val(),
					minWeatherConditionFilter: $('#MinWeatherConditionFilterId').val(),
					maxWeatherConditionFilter: $('#MaxWeatherConditionFilterId').val(),
					minPoliceCalledFilter: $('#MinPoliceCalledFilterId').val(),
					maxPoliceCalledFilter: $('#MaxPoliceCalledFilterId').val(),
					policeDescriptionFilter: $('#PoliceDescriptionFilterId').val(),
					possibleCauseFilter: $('#PossibleCauseFilterId').val(),
					possibleActionFilter: $('#PossibleActionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					incidentCategoryCategoryNameFilter: $('#IncidentCategoryCategoryNameFilterId').val(),
					incidentSubCategoryNameFilter: $('#IncidentSubCategoryNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val(),
					userName3Filter: $('#UserName3FilterId').val(),
					incidentAnalysisNameFilter: $('#IncidentAnalysisNameFilterId').val(),
					incidentTreatmentNameFilter: $('#IncidentTreatmentNameFilterId').val(),
					userName4Filter: $('#UserName4FilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					incidentUnsafeConditionNameFilter: $('#IncidentUnsafeConditionNameFilterId').val(),
					incidentUnsafePeopleNameFilter: $('#IncidentUnsafePeopleNameFilterId').val(),
					incidentPreventionNameFilter: $('#IncidentPreventionNameFilterId').val()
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

		$(document).keypress(function (e) {
			if (e.which === 13) {
				getIncidents();
			}
		});
	});
})();