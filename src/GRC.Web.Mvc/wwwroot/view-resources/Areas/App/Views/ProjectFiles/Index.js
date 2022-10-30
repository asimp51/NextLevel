(function () {
    $(function () {

        var _$projectFilesTable = $('#ProjectFilesTable');
        var _projectFilesService = abp.services.app.projectFiles;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectFiles.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectFiles.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectFiles.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectFileModal'
        });       

		 var _viewProjectFileModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/ViewprojectFileModal',
            modalClass: 'ViewProjectFileModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$projectFilesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectFilesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectFilesTableFilter').val(),
					minBytesFilter: $('#MinBytesFilterId').val(),
					maxBytesFilter: $('#MaxBytesFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					fileExtensionFilter: $('#FileExtensionFilterId').val(),
					fileNameFilter: $('#FileNameFilterId').val(),
					fileSizeFilter: $('#FileSizeFilterId').val(),
					projectNameFilter: $('#ProjectNameFilterId').val()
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
                                    _viewProjectFileModal.open({ id: data.record.projectFile.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.projectFile.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProjectFile(data.record.projectFile);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "projectFile.bytes",
						 name: "bytes"   
					},
					{
						targets: 2,
						 data: "projectFile.filePath",
						 name: "filePath"   
					},
					{
						targets: 3,
						 data: "projectFile.fileExtension",
						 name: "fileExtension"   
					},
					{
						targets: 4,
						 data: "projectFile.fileName",
						 name: "fileName"   
					},
					{
						targets: 5,
						 data: "projectFile.fileSize",
						 name: "fileSize"   
					},
					{
						targets: 6,
						 data: "projectName" ,
						 name: "projectFk.name" 
					}
            ]
        });

        function getProjectFiles() {
            dataTable.ajax.reload();
        }

        function deleteProjectFile(projectFile) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectFilesService.delete({
                            id: projectFile.id
                        }).done(function () {
                            getProjectFiles(true);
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

        $('#CreateNewProjectFileButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _projectFilesService
                .getProjectFilesToExcel({
				filter : $('#ProjectFilesTableFilter').val(),
					minBytesFilter: $('#MinBytesFilterId').val(),
					maxBytesFilter: $('#MaxBytesFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					fileExtensionFilter: $('#FileExtensionFilterId').val(),
					fileNameFilter: $('#FileNameFilterId').val(),
					fileSizeFilter: $('#FileSizeFilterId').val(),
					projectNameFilter: $('#ProjectNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectFileModalSaved', function () {
            getProjectFiles();
        });

		$('#GetProjectFilesButton').click(function (e) {
            e.preventDefault();
            getProjectFiles();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjectFiles();
		  }
		});
    });
})();