ï»¿(function () {
    $(function () {

        var _$tblQMSDocumentTypesTable = $('#TblQMSDocumentTypesTable');
        var _tblQMSDocumentTypesService = abp.services.app.tblQMSDocumentTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblQMSDocumentTypes.Create'),
            edit: abp.auth.hasPermission('Pages.TblQMSDocumentTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblQMSDocumentTypes.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSDocumentTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblQMSDocumentTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblQMSDocumentTypeModal'
        });       

		 var _viewTblQMSDocumentTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSDocumentTypes/ViewtblQMSDocumentTypeModal',
            modalClass: 'ViewTblQMSDocumentTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSDocumentTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSDocumentTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSDocumentTypesTableFilter').val(),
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
                                    _viewTblQMSDocumentTypeModal.open({ id: data.record.tblQMSDocumentType.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.tblQMSDocumentType.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSDocumentType(data.record.tblQMSDocumentType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSDocumentType.documentTypeName",
						 name: "documentTypeName"   
					}
            ]
        });

        function getTblQMSDocumentTypes() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSDocumentType(tblQMSDocumentType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSDocumentTypesService.delete({
                            id: tblQMSDocumentType.id
                        }).done(function () {
                            getTblQMSDocumentTypes(true);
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

        $('#CreateNewTblQMSDocumentTypeButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _tblQMSDocumentTypesService
                .getTblQMSDocumentTypesToExcel({
				filter : $('#TblQMSDocumentTypesTableFilter').val(),
					documentTypeNameFilter: $('#DocumentTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSDocumentTypeModalSaved', function () {
            getTblQMSDocumentTypes();
        });

		$('#GetTblQMSDocumentTypesButton').click(function (e) {
            e.preventDefault();
            getTblQMSDocumentTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSDocumentTypes();
		  }
		});
    });
})();