ï»¿(function () {
    $(function () {

        var _$hseSitesTable = $('#HSESitesTable');
        var _hseSitesService = abp.services.app.hSESites;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.HSESites.Create'),
            edit: abp.auth.hasPermission('Pages.HSESites.Edit'),
            'delete': abp.auth.hasPermission('Pages.HSESites.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSESites/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/HSESites/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditHSESiteModal'
        });       

		 var _viewHSESiteModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSESites/ViewhseSiteModal',
            modalClass: 'ViewHSESiteModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$hseSitesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _hseSitesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#HSESitesTableFilter').val(),
					siteNameFilter: $('#SiteNameFilterId').val(),
					locationFilter: $('#LocationFilterId').val(),
					fileNameFilter: $('#FileNameFilterId').val(),
					fileExtensionFilter: $('#FileExtensionFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					minFileSizeFilter: $('#MinFileSizeFilterId').val(),
					maxFileSizeFilter: $('#MaxFileSizeFilterId').val()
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
                                    _viewHSESiteModal.open({ id: data.record.hseSite.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.hseSite.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteHSESite(data.record.hseSite);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "hseSite.siteName",
						 name: "siteName"   
					},
					{
						targets: 2,
						 data: "hseSite.location",
						 name: "location"   
					},
					{
						targets: 3,
						 data: "hseSite.fileName",
						 name: "fileName"   
					},
					{
						targets: 4,
						 data: "hseSite.fileExtension",
						 name: "fileExtension"   
					},
					{
						targets: 5,
						 data: "hseSite.filePath",
						 name: "filePath"   
					},
					{
						targets: 6,
						 data: "hseSite.fileSize",
						 name: "fileSize"   
					}
            ]
        });

        function getHSESites() {
            dataTable.ajax.reload();
        }

        function deleteHSESite(hseSite) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _hseSitesService.delete({
                            id: hseSite.id
                        }).done(function () {
                            getHSESites(true);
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

        $('#CreateNewHSESiteButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _hseSitesService
                .getHSESitesToExcel({
				filter : $('#HSESitesTableFilter').val(),
					siteNameFilter: $('#SiteNameFilterId').val(),
					locationFilter: $('#LocationFilterId').val(),
					fileNameFilter: $('#FileNameFilterId').val(),
					fileExtensionFilter: $('#FileExtensionFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					minFileSizeFilter: $('#MinFileSizeFilterId').val(),
					maxFileSizeFilter: $('#MaxFileSizeFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditHSESiteModalSaved', function () {
            getHSESites();
        });

		$('#GetHSESitesButton').click(function (e) {
            e.preventDefault();
            getHSESites();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getHSESites();
		  }
		});
    });
})();