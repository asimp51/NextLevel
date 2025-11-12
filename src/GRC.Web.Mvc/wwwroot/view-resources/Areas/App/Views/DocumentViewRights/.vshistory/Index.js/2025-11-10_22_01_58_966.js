ï»¿(function () {
    $(function () {

        var _$documentViewRightsTable = $('#DocumentViewRightsTable');
        var _documentViewRightsService = abp.services.app.documentViewRights;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.DocumentViewRights.Create'),
            edit: abp.auth.hasPermission('Pages.DocumentViewRights.Edit'),
            'delete': abp.auth.hasPermission('Pages.DocumentViewRights.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentViewRights/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentViewRights/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditDocumentViewRightModal'
        });       

		 var _viewDocumentViewRightModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentViewRights/ViewdocumentViewRightModal',
            modalClass: 'ViewDocumentViewRightModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$documentViewRightsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _documentViewRightsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#DocumentViewRightsTableFilter').val()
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
                                    _viewDocumentViewRightModal.open({ id: data.record.documentViewRight.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.documentViewRight.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteDocumentViewRight(data.record.documentViewRight);
                            }
                        }]
                    }
                }
            ]
        });

        function getDocumentViewRights() {
            dataTable.ajax.reload();
        }

        function deleteDocumentViewRight(documentViewRight) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _documentViewRightsService.delete({
                            id: documentViewRight.id
                        }).done(function () {
                            getDocumentViewRights(true);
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

        $('#CreateNewDocumentViewRightButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _documentViewRightsService
                .getDocumentViewRightsToExcel({
				filter : $('#DocumentViewRightsTableFilter').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditDocumentViewRightModalSaved', function () {
            getDocumentViewRights();
        });

		$('#GetDocumentViewRightsButton').click(function (e) {
            e.preventDefault();
            getDocumentViewRights();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getDocumentViewRights();
		  }
		});
    });
})();