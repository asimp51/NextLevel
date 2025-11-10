ï»¿(function () {
    $(function () {

        var _$tblHSEEnvironmentalImpactsTable = $('#TblHSEEnvironmentalImpactsTable');
        var _tblHSEEnvironmentalImpactsService = abp.services.app.tblHSEEnvironmentalImpacts;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEEnvironmentalImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEEnvironmentalImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEEnvironmentalImpacts.Delete')
        };

               

		 var _viewTblHSEEnvironmentalImpactModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEnvironmentalImpacts/ViewtblHSEEnvironmentalImpactModal',
            modalClass: 'ViewTblHSEEnvironmentalImpactModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEEnvironmentalImpactsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEEnvironmentalImpactsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEEnvironmentalImpactsTableFilter').val(),
					environmentalImpactNameFilter: $('#EnvironmentalImpactNameFilterId').val()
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
                                    window.location="/App/TblHSEEnvironmentalImpacts/ViewTblHSEEnvironmentalImpact/" + data.record.tblHSEEnvironmentalImpact.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEEnvironmentalImpacts/CreateOrEdit/" + data.record.tblHSEEnvironmentalImpact.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEEnvironmentalImpact(data.record.tblHSEEnvironmentalImpact);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEEnvironmentalImpact.environmentalImpactName",
						 name: "environmentalImpactName"   
					}
            ]
        });

        function getTblHSEEnvironmentalImpacts() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEEnvironmentalImpact(tblHSEEnvironmentalImpact) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEEnvironmentalImpactsService.delete({
                            id: tblHSEEnvironmentalImpact.id
                        }).done(function () {
                            getTblHSEEnvironmentalImpacts(true);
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
            _tblHSEEnvironmentalImpactsService
                .getTblHSEEnvironmentalImpactsToExcel({
				filter : $('#TblHSEEnvironmentalImpactsTableFilter').val(),
					environmentalImpactNameFilter: $('#EnvironmentalImpactNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEEnvironmentalImpactModalSaved', function () {
            getTblHSEEnvironmentalImpacts();
        });

		$('#GetTblHSEEnvironmentalImpactsButton').click(function (e) {
            e.preventDefault();
            getTblHSEEnvironmentalImpacts();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEEnvironmentalImpacts();
		  }
		});
    });
})();