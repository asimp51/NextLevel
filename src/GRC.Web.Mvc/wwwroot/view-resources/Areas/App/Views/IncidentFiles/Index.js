ï»¿(function () {
    $(function () {

        var _$incidentFilesTable = $('#IncidentFilesTable');
        var _incidentFilesService = abp.services.app.incidentFiles;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentFiles.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentFiles.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentFiles.Delete')
        };

               

		 var _viewIncidentFileModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentFiles/ViewincidentFileModal',
            modalClass: 'ViewIncidentFileModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentFilesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentFilesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentFilesTableFilter').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					fileExtensionFilter: $('#FileExtensionFilterId').val(),
					fileNameFilter: $('#FileNameFilterId').val(),
					minFileSizeFilter: $('#MinFileSizeFilterId').val(),
					maxFileSizeFilter: $('#MaxFileSizeFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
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
                                    window.location="/App/IncidentFiles/ViewIncidentFile/" + data.record.incidentFile.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentFiles/CreateOrEdit/" + data.record.incidentFile.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentFile(data.record.incidentFile);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentFile.filePath",
						 name: "filePath"   
					},
					{
						targets: 2,
						 data: "incidentFile.status",
						 name: "status"   
					},
					{
						targets: 3,
						 data: "incidentFile.fileExtension",
						 name: "fileExtension"   
					},
					{
						targets: 4,
						 data: "incidentFile.fileName",
						 name: "fileName"   
					},
					{
						targets: 5,
						 data: "incidentFile.fileSize",
						 name: "fileSize"   
					},
					{
						targets: 6,
						 data: "incidentIncidentName" ,
						 name: "incidentFk.incidentName" 
					}
            ]
        });

        function getIncidentFiles() {
            dataTable.ajax.reload();
        }

        function deleteIncidentFile(incidentFile) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentFilesService.delete({
                            id: incidentFile.id
                        }).done(function () {
                            getIncidentFiles(true);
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
            _incidentFilesService
                .getIncidentFilesToExcel({
				filter : $('#IncidentFilesTableFilter').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					fileExtensionFilter: $('#FileExtensionFilterId').val(),
					fileNameFilter: $('#FileNameFilterId').val(),
					minFileSizeFilter: $('#MinFileSizeFilterId').val(),
					maxFileSizeFilter: $('#MaxFileSizeFilterId').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentFileModalSaved', function () {
            getIncidentFiles();
        });

		$('#GetIncidentFilesButton').click(function (e) {
            e.preventDefault();
            getIncidentFiles();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentFiles();
		  }
		});
    });
})();