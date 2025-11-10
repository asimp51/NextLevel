ï»¿(function () {
    $(function () {

        var _$ncSourcesTable = $('#NCSourcesTable');
        var _ncSourcesService = abp.services.app.nCSources;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.NCSources.Create'),
            edit: abp.auth.hasPermission('Pages.NCSources.Edit'),
            'delete': abp.auth.hasPermission('Pages.NCSources.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/NCSources/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/NCSources/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditNCSourceModal'
        });       

		 var _viewNCSourceModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/NCSources/ViewncSourceModal',
            modalClass: 'ViewNCSourceModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$ncSourcesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _ncSourcesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#NCSourcesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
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
                                    _viewNCSourceModal.open({ id: data.record.ncSource.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.ncSource.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteNCSource(data.record.ncSource);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "ncSource.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "ncSource.description",
						 name: "description"   
					}
            ]
        });

        function getNCSources() {
            dataTable.ajax.reload();
        }

        function deleteNCSource(ncSource) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _ncSourcesService.delete({
                            id: ncSource.id
                        }).done(function () {
                            getNCSources(true);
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

        $('#CreateNewNCSourceButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _ncSourcesService
                .getNCSourcesToExcel({
				filter : $('#NCSourcesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditNCSourceModalSaved', function () {
            getNCSources();
        });

		$('#GetNCSourcesButton').click(function (e) {
            e.preventDefault();
            getNCSources();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getNCSources();
		  }
		});
    });
})();