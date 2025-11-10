ï»¿(function () {
    $(function () {

        var _$documentProcessesTable = $('#DocumentProcessesTable');
        var _documentProcessesService = abp.services.app.documentProcesses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.DocumentProcesses.Create'),
            edit: abp.auth.hasPermission('Pages.DocumentProcesses.Edit'),
            'delete': abp.auth.hasPermission('Pages.DocumentProcesses.Delete')
        };

               

		 var _viewDocumentProcessModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentProcesses/ViewdocumentProcessModal',
            modalClass: 'ViewDocumentProcessModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$documentProcessesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _documentProcessesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#DocumentProcessesTableFilter').val(),
					processNameFilter: $('#ProcessNameFilterId').val(),
					sectionNoFilter: $('#SectionNoFilterId').val(),
					documentManagementDocumentNameFilter: $('#DocumentManagementDocumentNameFilterId').val()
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
                                    window.location="/App/DocumentProcesses/ViewDocumentProcess/" + data.record.documentProcess.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/DocumentProcesses/CreateOrEdit/" + data.record.documentProcess.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteDocumentProcess(data.record.documentProcess);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "documentProcess.processName",
						 name: "processName"   
					},
					{
						targets: 2,
						 data: "documentProcess.sectionNo",
						 name: "sectionNo"   
					},
					{
						targets: 3,
						 data: "documentManagementDocumentName" ,
						 name: "documentManagementFk.documentName" 
					}
            ]
        });

        function getDocumentProcesses() {
            dataTable.ajax.reload();
        }

        function deleteDocumentProcess(documentProcess) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _documentProcessesService.delete({
                            id: documentProcess.id
                        }).done(function () {
                            getDocumentProcesses(true);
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
            _documentProcessesService
                .getDocumentProcessesToExcel({
				filter : $('#DocumentProcessesTableFilter').val(),
					processNameFilter: $('#ProcessNameFilterId').val(),
					sectionNoFilter: $('#SectionNoFilterId').val(),
					documentManagementDocumentNameFilter: $('#DocumentManagementDocumentNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditDocumentProcessModalSaved', function () {
            getDocumentProcesses();
        });

		$('#GetDocumentProcessesButton').click(function (e) {
            e.preventDefault();
            getDocumentProcesses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getDocumentProcesses();
		  }
		});
    });
})();