ï»¿(function () {
    $(function () {

        var _$hazardResponsibilitiesTable = $('#HazardResponsibilitiesTable');
        var _hazardResponsibilitiesService = abp.services.app.hazardResponsibilities;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.HazardResponsibilities.Create'),
            edit: abp.auth.hasPermission('Pages.HazardResponsibilities.Edit'),
            'delete': abp.auth.hasPermission('Pages.HazardResponsibilities.Delete')
        };

               

		 var _viewHazardResponsibilityModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HazardResponsibilities/ViewhazardResponsibilityModal',
            modalClass: 'ViewHazardResponsibilityModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$hazardResponsibilitiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _hazardResponsibilitiesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#HazardResponsibilitiesTableFilter').val(),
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
                                    window.location="/App/HazardResponsibilities/ViewHazardResponsibility/" + data.record.hazardResponsibility.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/HazardResponsibilities/CreateOrEdit/" + data.record.hazardResponsibility.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteHazardResponsibility(data.record.hazardResponsibility);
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

        function getHazardResponsibilities() {
            dataTable.ajax.reload();
        }

        function deleteHazardResponsibility(hazardResponsibility) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _hazardResponsibilitiesService.delete({
                            id: hazardResponsibility.id
                        }).done(function () {
                            getHazardResponsibilities(true);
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
            _hazardResponsibilitiesService
                .getHazardResponsibilitiesToExcel({
				filter : $('#HazardResponsibilitiesTableFilter').val(),
					riskHazardDescriptionFilter: $('#RiskHazardDescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditHazardResponsibilityModalSaved', function () {
            getHazardResponsibilities();
        });

		$('#GetHazardResponsibilitiesButton').click(function (e) {
            e.preventDefault();
            getHazardResponsibilities();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getHazardResponsibilities();
		  }
		});
    });
})();