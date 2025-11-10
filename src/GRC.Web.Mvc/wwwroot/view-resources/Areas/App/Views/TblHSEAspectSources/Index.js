ï»¿(function () {
    $(function () {

        var _$tblHSEAspectSourcesTable = $('#TblHSEAspectSourcesTable');
        var _tblHSEAspectSourcesService = abp.services.app.tblHSEAspectSources;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEAspectSources.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEAspectSources.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEAspectSources.Delete')
        };

               

		 var _viewTblHSEAspectSourceModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEAspectSources/ViewtblHSEAspectSourceModal',
            modalClass: 'ViewTblHSEAspectSourceModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEAspectSourcesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEAspectSourcesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEAspectSourcesTableFilter').val(),
					aspectSourceNameFilter: $('#AspectSourceNameFilterId').val()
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
                                    window.location="/App/TblHSEAspectSources/ViewTblHSEAspectSource/" + data.record.tblHSEAspectSource.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEAspectSources/CreateOrEdit/" + data.record.tblHSEAspectSource.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEAspectSource(data.record.tblHSEAspectSource);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEAspectSource.aspectSourceName",
						 name: "aspectSourceName"   
					}
            ]
        });

        function getTblHSEAspectSources() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEAspectSource(tblHSEAspectSource) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEAspectSourcesService.delete({
                            id: tblHSEAspectSource.id
                        }).done(function () {
                            getTblHSEAspectSources(true);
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
            _tblHSEAspectSourcesService
                .getTblHSEAspectSourcesToExcel({
				filter : $('#TblHSEAspectSourcesTableFilter').val(),
					aspectSourceNameFilter: $('#AspectSourceNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEAspectSourceModalSaved', function () {
            getTblHSEAspectSources();
        });

		$('#GetTblHSEAspectSourcesButton').click(function (e) {
            e.preventDefault();
            getTblHSEAspectSources();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEAspectSources();
		  }
		});
    });
})();