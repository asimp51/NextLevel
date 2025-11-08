(function () {
    $(function () {

        var _$auditFindingsTable = $('#AuditFindingsTable');
        var _auditFindingsService = abp.services.app.auditFindings;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AuditFindings.Create'),
            edit: abp.auth.hasPermission('Pages.AuditFindings.Edit'),
            'delete': abp.auth.hasPermission('Pages.AuditFindings.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAuditFindingModal'
        });       

		 var _viewAuditFindingModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/ViewauditFindingModal',
            modalClass: 'ViewAuditFindingModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$auditFindingsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _auditFindingsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#AuditFindingsTableFilter').val(),
					minStandardFilter: $('#MinStandardFilterId').val(),
					maxStandardFilter: $('#MaxStandardFilterId').val(),
					requirementFilter: $('#RequirementFilterId').val(),
					findingFilter: $('#FindingFilterId').val(),
					evidenceFilter: $('#EvidenceFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					minClassificationFilter: $('#MinClassificationFilterId').val(),
					maxClassificationFilter: $('#MaxClassificationFilterId').val(),
					minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
					maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val(),
					checklistQuestionQuestionFilter: $('#ChecklistQuestionQuestionFilterId').val(),
					organizationProcessOrganizationProcessNameFilter: $('#OrganizationProcessOrganizationProcessNameFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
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
                                    _viewAuditFindingModal.open({ id: data.record.auditFinding.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.auditFinding.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteAuditFinding(data.record.auditFinding);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "auditFinding.standard",
						 name: "standard"   
					},
					{
						targets: 2,
						 data: "auditFinding.requirement",
						 name: "requirement"   
					},
					{
						targets: 3,
						 data: "auditFinding.finding",
						 name: "finding"   
					},
					{
						targets: 4,
						 data: "auditFinding.evidence",
						 name: "evidence"   
					},
					{
						targets: 5,
						 data: "auditFinding.filePath",
						 name: "filePath"   
					},
					{
						targets: 6,
						 data: "auditFinding.classification",
						 name: "classification"   
					},
					{
						targets: 7,
						 data: "auditFinding.internalAuditPlanId",
						 name: "internalAuditPlanId"   
					},
					{
						targets: 8,
						 data: "checklistQuestionQuestion" ,
						 name: "checklistQuestionFk.question" 
					},
					{
						targets: 9,
						 data: "organizationProcessOrganizationProcessName" ,
						 name: "organizationProcessFk.organizationProcessName" 
					},
					{
						targets: 10,
						 data: "organizationUnitDisplayName" ,
						 name: "organizationUnitFk.displayName" 
					}
            ]
        });

        function getAuditFindings() {
            dataTable.ajax.reload();
        }

        function deleteAuditFinding(auditFinding) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _auditFindingsService.delete({
                            id: auditFinding.id
                        }).done(function () {
                            getAuditFindings(true);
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

        $('#CreateNewAuditFindingButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _auditFindingsService
                .getAuditFindingsToExcel({
				filter : $('#AuditFindingsTableFilter').val(),
					minStandardFilter: $('#MinStandardFilterId').val(),
					maxStandardFilter: $('#MaxStandardFilterId').val(),
					requirementFilter: $('#RequirementFilterId').val(),
					findingFilter: $('#FindingFilterId').val(),
					evidenceFilter: $('#EvidenceFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					minClassificationFilter: $('#MinClassificationFilterId').val(),
					maxClassificationFilter: $('#MaxClassificationFilterId').val(),
					minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
					maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val(),
					checklistQuestionQuestionFilter: $('#ChecklistQuestionQuestionFilterId').val(),
					organizationProcessOrganizationProcessNameFilter: $('#OrganizationProcessOrganizationProcessNameFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAuditFindingModalSaved', function () {
            getAuditFindings();
        });

		$('#GetAuditFindingsButton').click(function (e) {
            e.preventDefault();
            getAuditFindings();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getAuditFindings();
		  }
		});
    });
})();