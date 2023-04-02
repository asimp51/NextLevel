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

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/ManagementOfChanges/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditManagementOfChangeModal'
                });
                   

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
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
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
					minChangeSourceFilter: $('#MinChangeSourceFilterId').val(),
					maxChangeSourceFilter: $('#MaxChangeSourceFilterId').val(),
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
					minImplementationDateFilter:  getDateFilter($('#MinImplementationDateFilterId')),
					maxImplementationDateFilter:  getMaxDateFilter($('#MaxImplementationDateFilterId')),
					implementeeSignatureFilter: $('#ImplementeeSignatureFilterId').val(),
					mOCCodeFilter: $('#MOCCodeFilterId').val(),
					mitigationActionFilter: $('#MitigationActionFilterId').val(),
					isCustomerFilter: $('#IsCustomerFilterId').val(),
					customerEmailsFilter: $('#CustomerEmailsFilterId').val(),
					isDocumentModifiedFilter: $('#IsDocumentModifiedFilterId').val(),
					isPersonnelTrainedFilter: $('#IsPersonnelTrainedFilterId').val(),
					isCustomerNotifiedFilter: $('#IsCustomerNotifiedFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val(),
					typeOfChangeTitleFilter: $('#TypeOfChangeTitleFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewManagementOfChangeModal.open({ id: data.record.managementOfChange.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.managementOfChange.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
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
						targets: 2,
						 data: "managementOfChange.changeSource",
						 name: "changeSource"   
					},
					{
						targets: 3,
						 data: "managementOfChange.description",
						 name: "description"   
					},
					{
						targets: 4,
						 data: "managementOfChange.isRisk",
						 name: "isRisk"   
					},
					{
						targets: 5,
						 data: "managementOfChange.moduleId",
						 name: "moduleId"   
					},
					{
						targets: 6,
						 data: "managementOfChange.moduleName",
						 name: "moduleName"   
					},
					{
						targets: 7,
						 data: "managementOfChange.recordId",
						 name: "recordId"   
					},
					{
						targets: 8,
						 data: "managementOfChange.isApproved",
						 name: "isApproved"   
					},
					{
						targets: 9,
						 data: "managementOfChange.signature",
						 name: "signature"   
					},
					{
						targets: 10,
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
						targets: 11,
						 data: "managementOfChange.implementeeSignature",
						 name: "implementeeSignature"   
					},
					{
						targets: 12,
						 data: "managementOfChange.mocCode",
						 name: "mocCode"   
					},
					{
						targets: 13,
						 data: "managementOfChange.mitigationAction",
						 name: "mitigationAction"   
					},
					{
						targets: 14,
						 data: "managementOfChange.isCustomer",
						 name: "isCustomer"  ,
						render: function (isCustomer) {
							if (isCustomer) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 15,
						 data: "managementOfChange.customerEmails",
						 name: "customerEmails"   
					},
					{
						targets: 16,
						 data: "managementOfChange.isDocumentModified",
						 name: "isDocumentModified"  ,
						render: function (isDocumentModified) {
							if (isDocumentModified) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 17,
						 data: "managementOfChange.isPersonnelTrained",
						 name: "isPersonnelTrained"  ,
						render: function (isPersonnelTrained) {
							if (isPersonnelTrained) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 18,
						 data: "managementOfChange.isCustomerNotified",
						 name: "isCustomerNotified"  ,
						render: function (isCustomerNotified) {
							if (isCustomerNotified) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 19,
						 data: "userName" ,
						 name: "assignedToFk.name" 
					},
					{
						targets: 20,
						 data: "userName2" ,
						 name: "implementedByFk.name" 
					},
					{
						targets: 21,
						 data: "typeOfChangeTitle" ,
						 name: "typeOfChangeFk.title" 
					},
					{
						targets: 22,
						 data: "organizationUnitDisplayName" ,
						 name: "organizationUnitFk.displayName" 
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

        $('#CreateNewManagementOfChangeButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _managementOfChangesService
                .getManagementOfChangesToExcel({
				filter : $('#ManagementOfChangesTableFilter').val(),
					minChangeSourceFilter: $('#MinChangeSourceFilterId').val(),
					maxChangeSourceFilter: $('#MaxChangeSourceFilterId').val(),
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
					minImplementationDateFilter:  getDateFilter($('#MinImplementationDateFilterId')),
					maxImplementationDateFilter:  getMaxDateFilter($('#MaxImplementationDateFilterId')),
					implementeeSignatureFilter: $('#ImplementeeSignatureFilterId').val(),
					mOCCodeFilter: $('#MOCCodeFilterId').val(),
					mitigationActionFilter: $('#MitigationActionFilterId').val(),
					isCustomerFilter: $('#IsCustomerFilterId').val(),
					customerEmailsFilter: $('#CustomerEmailsFilterId').val(),
					isDocumentModifiedFilter: $('#IsDocumentModifiedFilterId').val(),
					isPersonnelTrainedFilter: $('#IsPersonnelTrainedFilterId').val(),
					isCustomerNotifiedFilter: $('#IsCustomerNotifiedFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val(),
					typeOfChangeTitleFilter: $('#TypeOfChangeTitleFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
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
