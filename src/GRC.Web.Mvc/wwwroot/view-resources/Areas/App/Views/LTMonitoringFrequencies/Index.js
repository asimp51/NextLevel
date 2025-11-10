ï»¿(function () {
    $(function () {

        var _$ltMonitoringFrequenciesTable = $('#LTMonitoringFrequenciesTable');
        var _ltMonitoringFrequenciesService = abp.services.app.lTMonitoringFrequencies;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.LTMonitoringFrequencies.Create'),
            edit: abp.auth.hasPermission('Pages.LTMonitoringFrequencies.Edit'),
            'delete': abp.auth.hasPermission('Pages.LTMonitoringFrequencies.Delete')
        };

               

		 var _viewLTMonitoringFrequencyModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTMonitoringFrequencies/ViewltMonitoringFrequencyModal',
            modalClass: 'ViewLTMonitoringFrequencyModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$ltMonitoringFrequenciesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _ltMonitoringFrequenciesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#LTMonitoringFrequenciesTableFilter').val(),
					frequencyNameFilter: $('#FrequencyNameFilterId').val()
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
                                    window.location="/App/LTMonitoringFrequencies/ViewLTMonitoringFrequency/" + data.record.ltMonitoringFrequency.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/LTMonitoringFrequencies/CreateOrEdit/" + data.record.ltMonitoringFrequency.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteLTMonitoringFrequency(data.record.ltMonitoringFrequency);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "ltMonitoringFrequency.frequencyName",
						 name: "frequencyName"   
					}
            ]
        });

        function getLTMonitoringFrequencies() {
            dataTable.ajax.reload();
        }

        function deleteLTMonitoringFrequency(ltMonitoringFrequency) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _ltMonitoringFrequenciesService.delete({
                            id: ltMonitoringFrequency.id
                        }).done(function () {
                            getLTMonitoringFrequencies(true);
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
            _ltMonitoringFrequenciesService
                .getLTMonitoringFrequenciesToExcel({
				filter : $('#LTMonitoringFrequenciesTableFilter').val(),
					frequencyNameFilter: $('#FrequencyNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLTMonitoringFrequencyModalSaved', function () {
            getLTMonitoringFrequencies();
        });

		$('#GetLTMonitoringFrequenciesButton').click(function (e) {
            e.preventDefault();
            getLTMonitoringFrequencies();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getLTMonitoringFrequencies();
		  }
		});
    });
})();