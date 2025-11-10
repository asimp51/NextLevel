ï»¿(function () {
    $(function () {

        var _$documentChangeRightsTable = $('#DocumentChangeRightsTable');
        var _documentChangeRightsService = abp.services.app.documentChangeRights;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.DocumentChangeRights.Create'),
            edit: abp.auth.hasPermission('Pages.DocumentChangeRights.Edit'),
            'delete': abp.auth.hasPermission('Pages.DocumentChangeRights.Delete')
        };

               

		 var _viewDocumentChangeRightModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentChangeRights/ViewdocumentChangeRightModal',
            modalClass: 'ViewDocumentChangeRightModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$documentChangeRightsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _documentChangeRightsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#DocumentChangeRightsTableFilter').val()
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
                                    window.location="/App/DocumentChangeRights/ViewDocumentChangeRight/" + data.record.documentChangeRight.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/DocumentChangeRights/CreateOrEdit/" + data.record.documentChangeRight.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteDocumentChangeRight(data.record.documentChangeRight);
                            }
                        }]
                    }
                }
            ]
        });

        function getDocumentChangeRights() {
            dataTable.ajax.reload();
        }

        function deleteDocumentChangeRight(documentChangeRight) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _documentChangeRightsService.delete({
                            id: documentChangeRight.id
                        }).done(function () {
                            getDocumentChangeRights(true);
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
            _documentChangeRightsService
                .getDocumentChangeRightsToExcel({
				filter : $('#DocumentChangeRightsTableFilter').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditDocumentChangeRightModalSaved', function () {
            getDocumentChangeRights();
        });

		$('#GetDocumentChangeRightsButton').click(function (e) {
            e.preventDefault();
            getDocumentChangeRights();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getDocumentChangeRights();
		  }
		});
    });
})();