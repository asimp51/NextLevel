ï»¿(function () {
    $(function () {

        var _$formFilesTable = $('#FormFilesTable');
        var _formFilesService = abp.services.app.formFiles;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.FormFiles.Create'),
            edit: abp.auth.hasPermission('Pages.FormFiles.Edit'),
            'delete': abp.auth.hasPermission('Pages.FormFiles.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/FormFiles/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormFiles/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditFormFileModal'
                });
                   

		 var _viewFormFileModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FormFiles/ViewformFileModal',
            modalClass: 'ViewFormFileModal'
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

        var dataTable = _$formFilesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _formFilesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#FormFilesTableFilter').val(),
					fileExtensionFilter: $('#FileExtensionFilterId').val(),
					fileNameFilter: $('#FileNameFilterId').val(),
					minFileSizeFilter: $('#MinFileSizeFilterId').val(),
					maxFileSizeFilter: $('#MaxFileSizeFilterId').val(),
					minBytesFilter: $('#MinBytesFilterId').val(),
					maxBytesFilter: $('#MaxBytesFilterId').val(),
					contentTypeFilter: $('#ContentTypeFilterId').val(),
					formEntryFormNameFilter: $('#FormEntryFormNameFilterId').val()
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
                                    _viewFormFileModal.open({ id: data.record.formFile.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.formFile.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteFormFile(data.record.formFile);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "formFile.fileExtension",
						 name: "fileExtension"   
					},
					{
						targets: 3,
						 data: "formFile.fileName",
						 name: "fileName"   
					},
					{
						targets: 4,
						 data: "formFile.fileSize",
						 name: "fileSize"   
					},
					{
						targets: 5,
						 data: "formFile.bytes",
						 name: "bytes"   
					},
					{
						targets: 6,
						 data: "formFile.contentType",
						 name: "contentType"   
					},
					{
						targets: 7,
						 data: "formEntryFormName" ,
						 name: "formEntryFk.formName" 
					}
            ]
        });

        function getFormFiles() {
            dataTable.ajax.reload();
        }

        function deleteFormFile(formFile) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _formFilesService.delete({
                            id: formFile.id
                        }).done(function () {
                            getFormFiles(true);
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

        $('#CreateNewFormFileButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _formFilesService
                .getFormFilesToExcel({
				filter : $('#FormFilesTableFilter').val(),
					fileExtensionFilter: $('#FileExtensionFilterId').val(),
					fileNameFilter: $('#FileNameFilterId').val(),
					minFileSizeFilter: $('#MinFileSizeFilterId').val(),
					maxFileSizeFilter: $('#MaxFileSizeFilterId').val(),
					minBytesFilter: $('#MinBytesFilterId').val(),
					maxBytesFilter: $('#MaxBytesFilterId').val(),
					contentTypeFilter: $('#ContentTypeFilterId').val(),
					formEntryFormNameFilter: $('#FormEntryFormNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditFormFileModalSaved', function () {
            getFormFiles();
        });

		$('#GetFormFilesButton').click(function (e) {
            e.preventDefault();
            getFormFiles();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getFormFiles();
		  }
		});
		
		
		
    });
})();
