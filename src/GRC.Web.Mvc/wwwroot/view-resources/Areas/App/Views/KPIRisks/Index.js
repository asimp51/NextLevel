ï»¿(function () {
    $(function () {

        var _$kpiRisksTable = $('#KPIRisksTable');
        var _kpiRisksService = abp.services.app.kpiRisks;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.KPIRisks.Create'),
            edit: abp.auth.hasPermission('Pages.KPIRisks.Edit'),
            'delete': abp.auth.hasPermission('Pages.KPIRisks.Delete')
        };

               

		 var _viewKPIRiskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIRisks/ViewkpiRiskModal',
            modalClass: 'ViewKPIRiskModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
        }

        var dataTable = _$kpiRisksTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _kpiRisksService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#KPIRisksTableFilter').val(),
					kpiKPINameFilter: $('#KPIKPINameFilterId').val(),
					riskTitleFilter: $('#RiskTitleFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    window.location="/App/KPIRisks/ViewKPIRisk/" + data.record.kpiRisk.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/KPIRisks/CreateOrEdit/" + data.record.kpiRisk.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteKPIRisk(data.record.kpiRisk);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "kpiKPIName" ,
						 name: "kpiFk.kpiName" 
					},
					{
						targets: 3,
						 data: "riskTitle" ,
						 name: "riskFk.title" 
					}
            ]
        });

        function getKPIRisks() {
            dataTable.ajax.reload();
        }

        function deleteKPIRisk(kpiRisk) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _kpiRisksService.delete({
                            id: kpiRisk.id
                        }).done(function () {
                            getKPIRisks(true);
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
            _kpiRisksService
                .getKPIRisksToExcel({
				filter : $('#KPIRisksTableFilter').val(),
					kpiKPINameFilter: $('#KPIKPINameFilterId').val(),
					riskTitleFilter: $('#RiskTitleFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditKPIRiskModalSaved', function () {
            getKPIRisks();
        });

		$('#GetKPIRisksButton').click(function (e) {
            e.preventDefault();
            getKPIRisks();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getKPIRisks();
		  }
		});
		
		
		
    });
})();
