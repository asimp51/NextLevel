(function () {
    $(function () {

        var _$managementOfChangesTable = $('#ManagementOfChangesTable');
        var _managementOfChangesService = abp.services.app.managementOfChanges;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ManagementOfChanges.Create'),
            edit: abp.auth.hasPermission('Pages.ManagementOfChanges.Edit'),
            'delete': abp.auth.hasPermission('Pages.ManagementOfChanges.Delete')
        };

               

		 var _viewManagementOfChangeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/ViewmanagementOfChangeModal',
            modalClass: 'ViewManagementOfChangeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$managementOfChangesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _managementOfChangesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ManagementOfChangesTableFilter').val(),
					minChangeTypeFilter: $('#MinChangeTypeFilterId').val(),
					maxChangeTypeFilter: $('#MaxChangeTypeFilterId').val(),
					minChangeSourceFilter: $('#MinChangeSourceFilterId').val(),
					maxChangeSourceFilter: $('#MaxChangeSourceFilterId').val(),
					otherChangeFilter: $('#OtherChangeFilterId').val(),
					otherSourceFilter: $('#OtherSourceFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minIsRiskFilter: $('#MinIsRiskFilterId').val(),
					maxIsRiskFilter: $('#MaxIsRiskFilterId').val(),
					minModuleIdFilter: $('#MinModuleIdFilterId').val(),
					maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
					moduleNameFilter: $('#ModuleNameFilterId').val(),
					minRecordIdFilter: $('#MinRecordIdFilterId').val(),
					maxRecordIdFilter: $('#MaxRecordIdFilterId').val(),
					minIsApprovedFilter: $('#MinIsApprovedFilterId').val(),
					maxIsApprovedFilter: $('#MaxIsApprovedFilterId').val(),
					signatureFilter: $('#SignatureFilterId').val(),
					minIsImplementedFilter: $('#MinIsImplementedFilterId').val(),
					maxIsImplementedFilter: $('#MaxIsImplementedFilterId').val(),
					minImplementationDateFilter:  getDateFilter($('#MinImplementationDateFilterId')),
					maxImplementationDateFilter:  getDateFilter($('#MaxImplementationDateFilterId')),
					implementeeSignatureFilter: $('#ImplementeeSignatureFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val()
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
                                    window.location="/App/ManagementOfChanges/ViewManagementOfChange/" + data.record.managementOfChange.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ManagementOfChanges/CreateOrEdit/" + data.record.managementOfChange.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteManagementOfChange(data.record.managementOfChange);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "managementOfChange.changeType",
						 name: "changeType"   
					},
					{
						targets: 2,
						 data: "managementOfChange.changeSource",
						 name: "changeSource"   
					},
					{
						targets: 3,
						 data: "managementOfChange.otherChange",
						 name: "otherChange"   
					},
					{
						targets: 4,
						 data: "managementOfChange.otherSource",
						 name: "otherSource"   
					},
					{
						targets: 5,
						 data: "managementOfChange.description",
						 name: "description"   
					},
					{
						targets: 6,
						 data: "managementOfChange.isRisk",
						 name: "isRisk"   
					},
					{
						targets: 7,
						 data: "managementOfChange.moduleId",
						 name: "moduleId"   
					},
					{
						targets: 8,
						 data: "managementOfChange.moduleName",
						 name: "moduleName"   
					},
					{
						targets: 9,
						 data: "managementOfChange.recordId",
						 name: "recordId"   
					},
					{
						targets: 10,
						 data: "managementOfChange.isApproved",
						 name: "isApproved"   
					},
					{
						targets: 11,
						 data: "managementOfChange.signature",
						 name: "signature"   
					},
					{
						targets: 12,
						 data: "managementOfChange.isImplemented",
						 name: "isImplemented"   
					},
					{
						targets: 13,
						 data: "managementOfChange.implementationDate",
						 name: "implementationDate" ,
					render: function (implementationDate) {
						if (implementationDate) {
							return moment(implementationDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 14,
						 data: "managementOfChange.implementeeSignature",
						 name: "implementeeSignature"   
					},
					{
						targets: 15,
						 data: "organizationUnitDisplayName" ,
						 name: "organizationUnitFk.displayName" 
					},
					{
						targets: 16,
						 data: "userName" ,
						 name: "assignedToFk.name" 
					},
					{
						targets: 17,
						 data: "userName2" ,
						 name: "implementedByFk.name" 
					}
            ]
        });

        function getManagementOfChanges() {
            dataTable.ajax.reload();
        }

        function deleteManagementOfChange(managementOfChange) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _managementOfChangesService.delete({
                            id: managementOfChange.id
                        }).done(function () {
                            getManagementOfChanges(true);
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
            _managementOfChangesService
                .getManagementOfChangesToExcel({
				filter : $('#ManagementOfChangesTableFilter').val(),
					minChangeTypeFilter: $('#MinChangeTypeFilterId').val(),
					maxChangeTypeFilter: $('#MaxChangeTypeFilterId').val(),
					minChangeSourceFilter: $('#MinChangeSourceFilterId').val(),
					maxChangeSourceFilter: $('#MaxChangeSourceFilterId').val(),
					otherChangeFilter: $('#OtherChangeFilterId').val(),
					otherSourceFilter: $('#OtherSourceFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minIsRiskFilter: $('#MinIsRiskFilterId').val(),
					maxIsRiskFilter: $('#MaxIsRiskFilterId').val(),
					minModuleIdFilter: $('#MinModuleIdFilterId').val(),
					maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
					moduleNameFilter: $('#ModuleNameFilterId').val(),
					minRecordIdFilter: $('#MinRecordIdFilterId').val(),
					maxRecordIdFilter: $('#MaxRecordIdFilterId').val(),
					minIsApprovedFilter: $('#MinIsApprovedFilterId').val(),
					maxIsApprovedFilter: $('#MaxIsApprovedFilterId').val(),
					signatureFilter: $('#SignatureFilterId').val(),
					minIsImplementedFilter: $('#MinIsImplementedFilterId').val(),
					maxIsImplementedFilter: $('#MaxIsImplementedFilterId').val(),
					minImplementationDateFilter:  getDateFilter($('#MinImplementationDateFilterId')),
					maxImplementationDateFilter:  getDateFilter($('#MaxImplementationDateFilterId')),
					implementeeSignatureFilter: $('#ImplementeeSignatureFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditManagementOfChangeModalSaved', function () {
            getManagementOfChanges();
        });

		$('#GetManagementOfChangesButton').click(function (e) {
            e.preventDefault();
            getManagementOfChanges();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getManagementOfChanges();
		  }
		});
    });
})();