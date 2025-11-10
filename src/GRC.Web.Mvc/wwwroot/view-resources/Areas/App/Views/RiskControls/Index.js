ï»¿(function () {
    $(function () {

        var _$riskControlsTable = $('#RiskControlsTable');
        var _riskControlsService = abp.services.app.riskControls;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskControls.Create'),
            edit: abp.auth.hasPermission('Pages.RiskControls.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskControls.Delete')
        };

               

		 var _viewRiskControlModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskControls/ViewriskControlModal',
            modalClass: 'ViewRiskControlModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$riskControlsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _riskControlsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RiskControlsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					colorFilter: $('#ColorFilterId').val(),
					minControlLimitFilter: $('#MinControlLimitFilterId').val(),
					maxControlLimitFilter: $('#MaxControlLimitFilterId').val(),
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
                                    window.location="/App/RiskControls/ViewRiskControl/" + data.record.riskControl.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/RiskControls/CreateOrEdit/" + data.record.riskControl.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteRiskControl(data.record.riskControl);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "riskControl.description",
						 name: "description"   
					},
					{
						targets: 2,
						 data: "riskControl.color",
						 name: "color"   
					},
					{
						targets: 3,
						 data: "riskControl.controlLimit",
						 name: "controlLimit"   
					},
					{
						targets: 4,
						 data: "riskHazardDescription" ,
						 name: "riskHazardFk.description" 
					}
            ]
        });

        function getRiskControls() {
            dataTable.ajax.reload();
        }

        function deleteRiskControl(riskControl) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskControlsService.delete({
                            id: riskControl.id
                        }).done(function () {
                            getRiskControls(true);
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
            _riskControlsService
                .getRiskControlsToExcel({
				filter : $('#RiskControlsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					colorFilter: $('#ColorFilterId').val(),
					minControlLimitFilter: $('#MinControlLimitFilterId').val(),
					maxControlLimitFilter: $('#MaxControlLimitFilterId').val(),
					riskHazardDescriptionFilter: $('#RiskHazardDescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskControlModalSaved', function () {
            getRiskControls();
        });

		$('#GetRiskControlsButton').click(function (e) {
            e.preventDefault();
            getRiskControls();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRiskControls();
		  }
		});
    });
})();