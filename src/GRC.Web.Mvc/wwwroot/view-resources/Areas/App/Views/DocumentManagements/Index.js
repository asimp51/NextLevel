(function () {
    $(function () {

        var _$documentManagementsTable = $('#DocumentManagementsTable');
        var _documentManagementsService = abp.services.app.documentManagements;
		var _entityTypeFullName = 'GRC.DocumentControl.DocumentManagement';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.DocumentManagements.Create'),
            edit: abp.auth.hasPermission('Pages.DocumentManagements.Edit'),
            'delete': abp.auth.hasPermission('Pages.DocumentManagements.Delete')
        };

               

		 var _viewDocumentManagementModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/ViewdocumentManagementModal',
            modalClass: 'ViewDocumentManagementModal'
        });

		        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
		        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$documentManagementsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _documentManagementsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#DocumentManagementsTableFilter').val(),
					documentNameFilter: $('#DocumentNameFilterId').val(),
					documentFreeStyleFilter: $('#DocumentFreeStyleFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					recordLocationFilter: $('#RecordLocationFilterId').val(),
					minRetentionFilter:  getDateFilter($('#MinRetentionFilterId')),
					maxRetentionFilter:  getDateFilter($('#MaxRetentionFilterId')),
					minMediaTypeIdFilter: $('#MinMediaTypeIdFilterId').val(),
					maxMediaTypeIdFilter: $('#MaxMediaTypeIdFilterId').val(),
					disposalMethodDisposalMethodNameFilter: $('#DisposalMethodDisposalMethodNameFilterId').val(),
					documentTypeDocumentTypeNameFilter: $('#DocumentTypeDocumentTypeNameFilterId').val(),
					documentCategoryDocumentCategoryNameFilter: $('#DocumentCategoryDocumentCategoryNameFilterId').val(),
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
                                    window.location="/App/DocumentManagements/ViewDocumentManagement/" + data.record.documentManagement.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/DocumentManagements/CreateOrEdit/" + data.record.documentManagement.id;                                
                            }
                        },
                        {
                            text: app.localize('History'),
                            visible: function () {
                                return entityHistoryIsEnabled();
                            },
                            action: function (data) {
                                _entityTypeHistoryModal.open({
                                    entityTypeFullName: _entityTypeFullName,
                                    entityId: data.record.documentManagement.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteDocumentManagement(data.record.documentManagement);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "documentManagement.documentName",
						 name: "documentName"   
					},
					{
						targets: 2,
						 data: "documentManagement.documentFreeStyle",
						 name: "documentFreeStyle"   
					},
					{
						targets: 3,
						 data: "documentManagement.filePath",
						 name: "filePath"   
					},
					{
						targets: 4,
						 data: "documentManagement.recordLocation",
						 name: "recordLocation"   
					},
					{
						targets: 5,
						 data: "documentManagement.retention",
						 name: "retention" ,
					render: function (retention) {
						if (retention) {
							return moment(retention).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 6,
						 data: "documentManagement.mediaTypeId",
						 name: "mediaTypeId"   
					},
					{
						targets: 7,
						 data: "disposalMethodDisposalMethodName" ,
						 name: "disposalMethodFk.disposalMethodName" 
					},
					{
						targets: 8,
						 data: "documentTypeDocumentTypeName" ,
						 name: "documentTypeFk.documentTypeName" 
					},
					{
						targets: 9,
						 data: "documentCategoryDocumentCategoryName" ,
						 name: "documentCategoryFk.documentCategoryName" 
					},
					{
						targets: 10,
						 data: "organizationUnitDisplayName" ,
						 name: "departmentFk.displayName" 
					},
					{
						targets: 11,
						 data: "userName" ,
						 name: "authorFk.name" 
					},
					{
						targets: 12,
						 data: "userName2" ,
						 name: "approverFk.name" 
					}
            ]
        });

        function getDocumentManagements() {
            dataTable.ajax.reload();
        }

        function deleteDocumentManagement(documentManagement) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _documentManagementsService.delete({
                            id: documentManagement.id
                        }).done(function () {
                            getDocumentManagements(true);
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
            _documentManagementsService
                .getDocumentManagementsToExcel({
				filter : $('#DocumentManagementsTableFilter').val(),
					documentNameFilter: $('#DocumentNameFilterId').val(),
					documentFreeStyleFilter: $('#DocumentFreeStyleFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					recordLocationFilter: $('#RecordLocationFilterId').val(),
					minRetentionFilter:  getDateFilter($('#MinRetentionFilterId')),
					maxRetentionFilter:  getDateFilter($('#MaxRetentionFilterId')),
					minMediaTypeIdFilter: $('#MinMediaTypeIdFilterId').val(),
					maxMediaTypeIdFilter: $('#MaxMediaTypeIdFilterId').val(),
					disposalMethodDisposalMethodNameFilter: $('#DisposalMethodDisposalMethodNameFilterId').val(),
					documentTypeDocumentTypeNameFilter: $('#DocumentTypeDocumentTypeNameFilterId').val(),
					documentCategoryDocumentCategoryNameFilter: $('#DocumentCategoryDocumentCategoryNameFilterId').val(),
					organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					userName2Filter: $('#UserName2FilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditDocumentManagementModalSaved', function () {
            getDocumentManagements();
        });

		$('#GetDocumentManagementsButton').click(function (e) {
            e.preventDefault();
            getDocumentManagements();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getDocumentManagements();
		  }
		});
    });
})();