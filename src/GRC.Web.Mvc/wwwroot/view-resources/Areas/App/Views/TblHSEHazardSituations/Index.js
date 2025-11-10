ï»¿(function () {
    $(function () {

        var _$tblHSEHazardSituationsTable = $('#TblHSEHazardSituationsTable');
        var _tblHSEHazardSituationsService = abp.services.app.tblHSEHazardSituations;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEHazardSituations.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEHazardSituations.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEHazardSituations.Delete')
        };

               

		 var _viewTblHSEHazardSituationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEHazardSituations/ViewtblHSEHazardSituationModal',
            modalClass: 'ViewTblHSEHazardSituationModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEHazardSituationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEHazardSituationsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEHazardSituationsTableFilter').val(),
					hazardSituationNameFilter: $('#HazardSituationNameFilterId').val()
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
                                    window.location="/App/TblHSEHazardSituations/ViewTblHSEHazardSituation/" + data.record.tblHSEHazardSituation.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEHazardSituations/CreateOrEdit/" + data.record.tblHSEHazardSituation.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEHazardSituation(data.record.tblHSEHazardSituation);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEHazardSituation.hazardSituationName",
						 name: "hazardSituationName"   
					}
            ]
        });

        function getTblHSEHazardSituations() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEHazardSituation(tblHSEHazardSituation) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEHazardSituationsService.delete({
                            id: tblHSEHazardSituation.id
                        }).done(function () {
                            getTblHSEHazardSituations(true);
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
            _tblHSEHazardSituationsService
                .getTblHSEHazardSituationsToExcel({
				filter : $('#TblHSEHazardSituationsTableFilter').val(),
					hazardSituationNameFilter: $('#HazardSituationNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEHazardSituationModalSaved', function () {
            getTblHSEHazardSituations();
        });

		$('#GetTblHSEHazardSituationsButton').click(function (e) {
            e.preventDefault();
            getTblHSEHazardSituations();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEHazardSituations();
		  }
		});
    });
})();