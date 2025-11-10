ï»¿(function () {
    $(function () {

        var _$tblHSEHazardSourcesTable = $('#TblHSEHazardSourcesTable');
        var _tblHSEHazardSourcesService = abp.services.app.tblHSEHazardSources;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEHazardSources.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEHazardSources.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEHazardSources.Delete')
        };

               

		 var _viewTblHSEHazardSourceModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEHazardSources/ViewtblHSEHazardSourceModal',
            modalClass: 'ViewTblHSEHazardSourceModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEHazardSourcesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEHazardSourcesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEHazardSourcesTableFilter').val(),
					hazardSourceNameFilter: $('#HazardSourceNameFilterId').val()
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
                                    window.location="/App/TblHSEHazardSources/ViewTblHSEHazardSource/" + data.record.tblHSEHazardSource.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEHazardSources/CreateOrEdit/" + data.record.tblHSEHazardSource.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEHazardSource(data.record.tblHSEHazardSource);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEHazardSource.hazardSourceName",
						 name: "hazardSourceName"   
					}
            ]
        });

        function getTblHSEHazardSources() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEHazardSource(tblHSEHazardSource) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEHazardSourcesService.delete({
                            id: tblHSEHazardSource.id
                        }).done(function () {
                            getTblHSEHazardSources(true);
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
            _tblHSEHazardSourcesService
                .getTblHSEHazardSourcesToExcel({
				filter : $('#TblHSEHazardSourcesTableFilter').val(),
					hazardSourceNameFilter: $('#HazardSourceNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEHazardSourceModalSaved', function () {
            getTblHSEHazardSources();
        });

		$('#GetTblHSEHazardSourcesButton').click(function (e) {
            e.preventDefault();
            getTblHSEHazardSources();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEHazardSources();
		  }
		});
    });
})();