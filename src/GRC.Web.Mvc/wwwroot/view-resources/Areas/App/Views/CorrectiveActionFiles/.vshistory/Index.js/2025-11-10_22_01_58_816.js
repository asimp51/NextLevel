ï»¿(function () {
    $(function () {

        var _$correctiveActionFilesTable = $('#CorrectiveActionFilesTable');
        var _correctiveActionFilesService = abp.services.app.correctiveActionFiles;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.CorrectiveActionFiles.Create'),
            edit: abp.auth.hasPermission('Pages.CorrectiveActionFiles.Edit'),
            'delete': abp.auth.hasPermission('Pages.CorrectiveActionFiles.Delete')
        };

               

		 var _viewCorrectiveActionFileModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorrectiveActionFiles/ViewcorrectiveActionFileModal',
            modalClass: 'ViewCorrectiveActionFileModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$correctiveActionFilesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _correctiveActionFilesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#CorrectiveActionFilesTableFilter').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					correctiveActionNCSubjectFilter: $('#CorrectiveActionNCSubjectFilterId').val()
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
                                    window.location="/App/CorrectiveActionFiles/ViewCorrectiveActionFile/" + data.record.correctiveActionFile.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/CorrectiveActionFiles/CreateOrEdit/" + data.record.correctiveActionFile.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteCorrectiveActionFile(data.record.correctiveActionFile);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "correctiveActionFile.filePath",
						 name: "filePath"   
					},
					{
						targets: 2,
						 data: "correctiveActionFile.status",
						 name: "status"   
					},
					{
						targets: 3,
						 data: "correctiveActionNCSubject" ,
						 name: "correctiveActionFk.ncSubject" 
					}
            ]
        });

        function getCorrectiveActionFiles() {
            dataTable.ajax.reload();
        }

        function deleteCorrectiveActionFile(correctiveActionFile) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _correctiveActionFilesService.delete({
                            id: correctiveActionFile.id
                        }).done(function () {
                            getCorrectiveActionFiles(true);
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
            _correctiveActionFilesService
                .getCorrectiveActionFilesToExcel({
				filter : $('#CorrectiveActionFilesTableFilter').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					correctiveActionNCSubjectFilter: $('#CorrectiveActionNCSubjectFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditCorrectiveActionFileModalSaved', function () {
            getCorrectiveActionFiles();
        });

		$('#GetCorrectiveActionFilesButton').click(function (e) {
            e.preventDefault();
            getCorrectiveActionFiles();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getCorrectiveActionFiles();
		  }
		});
    });
})();