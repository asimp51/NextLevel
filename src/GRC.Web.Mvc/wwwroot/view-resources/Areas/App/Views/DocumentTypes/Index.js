ï»¿(function () {
    $(function () {

        var _$documentTypesTable = $('#DocumentTypesTable');
        var _documentTypesService = abp.services.app.documentTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.DocumentTypes.Create'),
            edit: abp.auth.hasPermission('Pages.DocumentTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.DocumentTypes.Delete')
        };

               

		 var _viewDocumentTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentTypes/ViewdocumentTypeModal',
            modalClass: 'ViewDocumentTypeModal'
        });

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditDocumentTypeModal'
        });
        $('#CreateNewLTAuditCriteriaButton').click(function () {
            _createOrEditModal.open();
        });

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$documentTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _documentTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#DocumentTypesTableFilter').val(),
					documentTypeNameFilter: $('#DocumentTypeNameFilterId').val()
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
                                    window.location="/App/DocumentTypes/ViewDocumentType/" + data.record.documentType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/DocumentTypes/CreateOrEdit/" + data.record.documentType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteDocumentType(data.record.documentType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "documentType.documentTypeName",
						 name: "documentTypeName"   
					}
            ]
        });

        function getDocumentTypes() {
            dataTable.ajax.reload();
        }

        function deleteDocumentType(documentType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _documentTypesService.delete({
                            id: documentType.id
                        }).done(function () {
                            getDocumentTypes(true);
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
            _documentTypesService
                .getDocumentTypesToExcel({
				filter : $('#DocumentTypesTableFilter').val(),
					documentTypeNameFilter: $('#DocumentTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditDocumentTypeModalSaved', function () {
            getDocumentTypes();
        });

		$('#GetDocumentTypesButton').click(function (e) {
            e.preventDefault();
            getDocumentTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getDocumentTypes();
		  }
		});
    });
})();