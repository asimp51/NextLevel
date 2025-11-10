ï»¿(function () {
    $(function () {

        var _$tblHSEHealthRisksTable = $('#TblHSEHealthRisksTable');
        var _tblHSEHealthRisksService = abp.services.app.tblHSEHealthRisks;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEHealthRisks.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEHealthRisks.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEHealthRisks.Delete')
        };

               

		 var _viewTblHSEHealthRiskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEHealthRisks/ViewtblHSEHealthRiskModal',
            modalClass: 'ViewTblHSEHealthRiskModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEHealthRisksTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEHealthRisksService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEHealthRisksTableFilter').val(),
					healthRiskFilter: $('#HealthRiskFilterId').val()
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
                                    window.location="/App/TblHSEHealthRisks/ViewTblHSEHealthRisk/" + data.record.tblHSEHealthRisk.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEHealthRisks/CreateOrEdit/" + data.record.tblHSEHealthRisk.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEHealthRisk(data.record.tblHSEHealthRisk);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEHealthRisk.healthRisk",
						 name: "healthRisk"   
					}
            ]
        });

        function getTblHSEHealthRisks() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEHealthRisk(tblHSEHealthRisk) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEHealthRisksService.delete({
                            id: tblHSEHealthRisk.id
                        }).done(function () {
                            getTblHSEHealthRisks(true);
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
            _tblHSEHealthRisksService
                .getTblHSEHealthRisksToExcel({
				filter : $('#TblHSEHealthRisksTableFilter').val(),
					healthRiskFilter: $('#HealthRiskFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEHealthRiskModalSaved', function () {
            getTblHSEHealthRisks();
        });

		$('#GetTblHSEHealthRisksButton').click(function (e) {
            e.preventDefault();
            getTblHSEHealthRisks();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEHealthRisks();
		  }
		});
    });
})();