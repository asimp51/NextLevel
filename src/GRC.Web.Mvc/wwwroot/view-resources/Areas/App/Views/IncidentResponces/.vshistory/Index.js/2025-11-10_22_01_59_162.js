ï»¿(function () {
    $(function () {

        var _$incidentResponcesTable = $('#IncidentResponcesTable');
        var _incidentResponcesService = abp.services.app.incidentResponces;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentResponces.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentResponces.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentResponces.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentResponces/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentResponces/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentResponceModal'
        });       

		 var _viewIncidentResponceModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentResponces/ViewincidentResponceModal',
            modalClass: 'ViewIncidentResponceModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentResponcesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentResponcesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentResponcesTableFilter').val(),
					minReportableFilter: $('#MinReportableFilterId').val(),
					maxReportableFilter: $('#MaxReportableFilterId').val(),
					externalOrganizationFilter: $('#ExternalOrganizationFilterId').val(),
					minWhoNoifiedFilter: $('#MinWhoNoifiedFilterId').val(),
					maxWhoNoifiedFilter: $('#MaxWhoNoifiedFilterId').val(),
					minNotifiedDateFilter:  getDateFilter($('#MinNotifiedDateFilterId')),
					maxNotifiedDateFilter:  getDateFilter($('#MaxNotifiedDateFilterId')),
					minPriorIncidentFilter: $('#MinPriorIncidentFilterId').val(),
					maxPriorIncidentFilter: $('#MaxPriorIncidentFilterId').val(),
					minIncidentConditionFilter: $('#MinIncidentConditionFilterId').val(),
					maxIncidentConditionFilter: $('#MaxIncidentConditionFilterId').val(),
					minIncidentRiskFilter: $('#MinIncidentRiskFilterId').val(),
					maxIncidentRiskFilter: $('#MaxIncidentRiskFilterId').val(),
					minDirectCauseFilter: $('#MinDirectCauseFilterId').val(),
					maxDirectCauseFilter: $('#MaxDirectCauseFilterId').val(),
					minRCAFilter: $('#MinRCAFilterId').val(),
					maxRCAFilter: $('#MaxRCAFilterId').val(),
					rCADescriptionFilter: $('#RCADescriptionFilterId').val(),
					minLWDFilter: $('#MinLWDFilterId').val(),
					maxLWDFilter: $('#MaxLWDFilterId').val(),
					minIncidentCostIdFilter: $('#MinIncidentCostIdFilterId').val(),
					maxIncidentCostIdFilter: $('#MaxIncidentCostIdFilterId').val(),
					minInvestigationRequiredFilter: $('#MinInvestigationRequiredFilterId').val(),
					maxInvestigationRequiredFilter: $('#MaxInvestigationRequiredFilterId').val(),
					minTargetDateFilter:  getDateFilter($('#MinTargetDateFilterId')),
					maxTargetDateFilter:  getDateFilter($('#MaxTargetDateFilterId')),
					minIncidentCalculatorIdFilter: $('#MinIncidentCalculatorIdFilterId').val(),
					maxIncidentCalculatorIdFilter: $('#MaxIncidentCalculatorIdFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					incidentIncidentCodeFilter: $('#IncidentIncidentCodeFilterId').val()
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
                                    _viewIncidentResponceModal.open({ id: data.record.incidentResponce.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.incidentResponce.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentResponce(data.record.incidentResponce);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentResponce.reportable",
						 name: "reportable"   
					},
					{
						targets: 2,
						 data: "incidentResponce.externalOrganization",
						 name: "externalOrganization"   
					},
					{
						targets: 3,
						 data: "incidentResponce.whoNoified",
						 name: "whoNoified"   
					},
					{
						targets: 4,
						 data: "incidentResponce.notifiedDate",
						 name: "notifiedDate" ,
					render: function (notifiedDate) {
						if (notifiedDate) {
							return moment(notifiedDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 5,
						 data: "incidentResponce.priorIncident",
						 name: "priorIncident"   
					},
					{
						targets: 6,
						 data: "incidentResponce.incidentCondition",
						 name: "incidentCondition"   
					},
					{
						targets: 7,
						 data: "incidentResponce.incidentRisk",
						 name: "incidentRisk"   
					},
					{
						targets: 8,
						 data: "incidentResponce.directCause",
						 name: "directCause"   
					},
					{
						targets: 9,
						 data: "incidentResponce.rca",
						 name: "rca"   
					},
					{
						targets: 10,
						 data: "incidentResponce.rcaDescription",
						 name: "rcaDescription"   
					},
					{
						targets: 11,
						 data: "incidentResponce.lwd",
						 name: "lwd"   
					},
					{
						targets: 12,
						 data: "incidentResponce.incidentCostId",
						 name: "incidentCostId"   
					},
					{
						targets: 13,
						 data: "incidentResponce.investigationRequired",
						 name: "investigationRequired"   
					},
					{
						targets: 14,
						 data: "incidentResponce.targetDate",
						 name: "targetDate" ,
					render: function (targetDate) {
						if (targetDate) {
							return moment(targetDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 15,
						 data: "incidentResponce.incidentCalculatorId",
						 name: "incidentCalculatorId"   
					},
					{
						targets: 16,
						 data: "userName" ,
						 name: "assignedToFk.name" 
					},
					{
						targets: 17,
						 data: "incidentIncidentCode" ,
						 name: "incidentFk.incidentCode" 
					}
            ]
        });

        function getIncidentResponces() {
            dataTable.ajax.reload();
        }

        function deleteIncidentResponce(incidentResponce) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentResponcesService.delete({
                            id: incidentResponce.id
                        }).done(function () {
                            getIncidentResponces(true);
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

        $('#CreateNewIncidentResponceButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _incidentResponcesService
                .getIncidentResponcesToExcel({
				filter : $('#IncidentResponcesTableFilter').val(),
					minReportableFilter: $('#MinReportableFilterId').val(),
					maxReportableFilter: $('#MaxReportableFilterId').val(),
					externalOrganizationFilter: $('#ExternalOrganizationFilterId').val(),
					minWhoNoifiedFilter: $('#MinWhoNoifiedFilterId').val(),
					maxWhoNoifiedFilter: $('#MaxWhoNoifiedFilterId').val(),
					minNotifiedDateFilter:  getDateFilter($('#MinNotifiedDateFilterId')),
					maxNotifiedDateFilter:  getDateFilter($('#MaxNotifiedDateFilterId')),
					minPriorIncidentFilter: $('#MinPriorIncidentFilterId').val(),
					maxPriorIncidentFilter: $('#MaxPriorIncidentFilterId').val(),
					minIncidentConditionFilter: $('#MinIncidentConditionFilterId').val(),
					maxIncidentConditionFilter: $('#MaxIncidentConditionFilterId').val(),
					minIncidentRiskFilter: $('#MinIncidentRiskFilterId').val(),
					maxIncidentRiskFilter: $('#MaxIncidentRiskFilterId').val(),
					minDirectCauseFilter: $('#MinDirectCauseFilterId').val(),
					maxDirectCauseFilter: $('#MaxDirectCauseFilterId').val(),
					minRCAFilter: $('#MinRCAFilterId').val(),
					maxRCAFilter: $('#MaxRCAFilterId').val(),
					rCADescriptionFilter: $('#RCADescriptionFilterId').val(),
					minLWDFilter: $('#MinLWDFilterId').val(),
					maxLWDFilter: $('#MaxLWDFilterId').val(),
					minIncidentCostIdFilter: $('#MinIncidentCostIdFilterId').val(),
					maxIncidentCostIdFilter: $('#MaxIncidentCostIdFilterId').val(),
					minInvestigationRequiredFilter: $('#MinInvestigationRequiredFilterId').val(),
					maxInvestigationRequiredFilter: $('#MaxInvestigationRequiredFilterId').val(),
					minTargetDateFilter:  getDateFilter($('#MinTargetDateFilterId')),
					maxTargetDateFilter:  getDateFilter($('#MaxTargetDateFilterId')),
					minIncidentCalculatorIdFilter: $('#MinIncidentCalculatorIdFilterId').val(),
					maxIncidentCalculatorIdFilter: $('#MaxIncidentCalculatorIdFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					incidentIncidentCodeFilter: $('#IncidentIncidentCodeFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentResponceModalSaved', function () {
            getIncidentResponces();
        });

		$('#GetIncidentResponcesButton').click(function (e) {
            e.preventDefault();
            getIncidentResponces();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentResponces();
		  }
		});
    });
})();