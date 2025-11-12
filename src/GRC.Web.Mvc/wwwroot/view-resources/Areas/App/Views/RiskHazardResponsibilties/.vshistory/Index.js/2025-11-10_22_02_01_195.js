ï»¿(function () {
    $(function () {

        var _$riskHazardResponsibiltiesTable = $('#RiskHazardResponsibiltiesTable');
        var _riskHazardResponsibiltiesService = abp.services.app.riskHazardResponsibilties;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskHazardResponsibilties.Create'),
            edit: abp.auth.hasPermission('Pages.RiskHazardResponsibilties.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskHazardResponsibilties.Delete')
        };

               

		 var _viewRiskHazardResponsibiltyModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazardResponsibilties/ViewriskHazardResponsibiltyModal',
            modalClass: 'ViewRiskHazardResponsibiltyModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$riskHazardResponsibiltiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _riskHazardResponsibiltiesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RiskHazardResponsibiltiesTableFilter').val(),
					riskHazardDescriptionFilter: $('#RiskHazardDescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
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
                                    window.location="/App/RiskHazardResponsibilties/ViewRiskHazardResponsibilty/" + data.record.riskHazardResponsibilty.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/RiskHazardResponsibilties/CreateOrEdit/" + data.record.riskHazardResponsibilty.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteRiskHazardResponsibilty(data.record.riskHazardResponsibilty);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "riskHazardDescription" ,
						 name: "riskHazardFk.description" 
					},
					{
						targets: 2,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getRiskHazardResponsibilties() {
            dataTable.ajax.reload();
        }

        function deleteRiskHazardResponsibilty(riskHazardResponsibilty) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskHazardResponsibiltiesService.delete({
                            id: riskHazardResponsibilty.id
                        }).done(function () {
                            getRiskHazardResponsibilties(true);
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
            _riskHazardResponsibiltiesService
                .getRiskHazardResponsibiltiesToExcel({
				filter : $('#RiskHazardResponsibiltiesTableFilter').val(),
					riskHazardDescriptionFilter: $('#RiskHazardDescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskHazardResponsibiltyModalSaved', function () {
            getRiskHazardResponsibilties();
        });

		$('#GetRiskHazardResponsibiltiesButton').click(function (e) {
            e.preventDefault();
            getRiskHazardResponsibilties();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRiskHazardResponsibilties();
		  }
		});
    });
})();