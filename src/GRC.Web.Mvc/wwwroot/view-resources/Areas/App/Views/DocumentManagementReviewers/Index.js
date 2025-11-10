ï»¿(function () {
    $(function () {

        var _$documentManagementReviewersTable = $('#DocumentManagementReviewersTable');
        var _documentManagementReviewersService = abp.services.app.documentManagementReviewers;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.DocumentManagementReviewers.Create'),
            edit: abp.auth.hasPermission('Pages.DocumentManagementReviewers.Edit'),
            'delete': abp.auth.hasPermission('Pages.DocumentManagementReviewers.Delete')
        };

               

		 var _viewDocumentManagementReviewerModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagementReviewers/ViewdocumentManagementReviewerModal',
            modalClass: 'ViewDocumentManagementReviewerModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$documentManagementReviewersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _documentManagementReviewersService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#DocumentManagementReviewersTableFilter').val()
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
                                    window.location="/App/DocumentManagementReviewers/ViewDocumentManagementReviewer/" + data.record.documentManagementReviewer.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/DocumentManagementReviewers/CreateOrEdit/" + data.record.documentManagementReviewer.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteDocumentManagementReviewer(data.record.documentManagementReviewer);
                            }
                        }]
                    }
                }
            ]
        });

        function getDocumentManagementReviewers() {
            dataTable.ajax.reload();
        }

        function deleteDocumentManagementReviewer(documentManagementReviewer) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _documentManagementReviewersService.delete({
                            id: documentManagementReviewer.id
                        }).done(function () {
                            getDocumentManagementReviewers(true);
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
            _documentManagementReviewersService
                .getDocumentManagementReviewersToExcel({
				filter : $('#DocumentManagementReviewersTableFilter').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditDocumentManagementReviewerModalSaved', function () {
            getDocumentManagementReviewers();
        });

		$('#GetDocumentManagementReviewersButton').click(function (e) {
            e.preventDefault();
            getDocumentManagementReviewers();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getDocumentManagementReviewers();
		  }
		});
    });
})();