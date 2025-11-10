ï»¿(function () {
    $(function () {

        var _$tblHSEAspectSituationsTable = $('#TblHSEAspectSituationsTable');
        var _tblHSEAspectSituationsService = abp.services.app.tblHSEAspectSituations;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEAspectSituations.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEAspectSituations.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEAspectSituations.Delete')
        };

               

		 var _viewTblHSEAspectSituationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEAspectSituations/ViewtblHSEAspectSituationModal',
            modalClass: 'ViewTblHSEAspectSituationModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEAspectSituationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEAspectSituationsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEAspectSituationsTableFilter').val(),
					aspectSituationNameFilter: $('#AspectSituationNameFilterId').val()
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
                                    window.location="/App/TblHSEAspectSituations/ViewTblHSEAspectSituation/" + data.record.tblHSEAspectSituation.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEAspectSituations/CreateOrEdit/" + data.record.tblHSEAspectSituation.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEAspectSituation(data.record.tblHSEAspectSituation);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEAspectSituation.aspectSituationName",
						 name: "aspectSituationName"   
					}
            ]
        });

        function getTblHSEAspectSituations() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEAspectSituation(tblHSEAspectSituation) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEAspectSituationsService.delete({
                            id: tblHSEAspectSituation.id
                        }).done(function () {
                            getTblHSEAspectSituations(true);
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
            _tblHSEAspectSituationsService
                .getTblHSEAspectSituationsToExcel({
				filter : $('#TblHSEAspectSituationsTableFilter').val(),
					aspectSituationNameFilter: $('#AspectSituationNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEAspectSituationModalSaved', function () {
            getTblHSEAspectSituations();
        });

		$('#GetTblHSEAspectSituationsButton').click(function (e) {
            e.preventDefault();
            getTblHSEAspectSituations();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEAspectSituations();
		  }
		});
    });
})();