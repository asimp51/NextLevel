ï»¿(function () {
    $(function () {

        var _$riskMitigationsTable = $('#RiskMitigationsTable');
        var _riskMitigationsService = abp.services.app.riskMitigations;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskMitigations.Create'),
            edit: abp.auth.hasPermission('Pages.RiskMitigations.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskMitigations.Delete')
        };

               

		 var _viewRiskMitigationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskMitigations/ViewriskMitigationModal',
            modalClass: 'ViewRiskMitigationModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$riskMitigationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _riskMitigationsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RiskMitigationsTableFilter').val(),
					minControlIdFilter: $('#MinControlIdFilterId').val(),
					maxControlIdFilter: $('#MaxControlIdFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					riskHazardDescriptionFilter: $('#RiskHazardDescriptionFilterId').val()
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
                                    window.location="/App/RiskMitigations/ViewRiskMitigation/" + data.record.riskMitigation.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/RiskMitigations/CreateOrEdit/" + data.record.riskMitigation.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteRiskMitigation(data.record.riskMitigation);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "riskMitigation.controlId",
						 name: "controlId"   
					},
					{
						targets: 2,
						 data: "riskMitigation.description",
						 name: "description"   
					},
					{
						targets: 3,
						 data: "riskHazardDescription" ,
						 name: "riskHazardFk.description" 
					}
            ]
        });

        function getRiskMitigations() {
            dataTable.ajax.reload();
        }

        function deleteRiskMitigation(riskMitigation) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskMitigationsService.delete({
                            id: riskMitigation.id
                        }).done(function () {
                            getRiskMitigations(true);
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
            _riskMitigationsService
                .getRiskMitigationsToExcel({
				filter : $('#RiskMitigationsTableFilter').val(),
					minControlIdFilter: $('#MinControlIdFilterId').val(),
					maxControlIdFilter: $('#MaxControlIdFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					riskHazardDescriptionFilter: $('#RiskHazardDescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskMitigationModalSaved', function () {
            getRiskMitigations();
        });

		$('#GetRiskMitigationsButton').click(function (e) {
            e.preventDefault();
            getRiskMitigations();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRiskMitigations();
		  }
		});
    });
})();