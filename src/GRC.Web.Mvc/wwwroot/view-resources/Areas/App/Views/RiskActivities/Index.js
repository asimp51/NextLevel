ï»¿(function () {
    $(function () {

        var _$riskActivitiesTable = $('#RiskActivitiesTable');
        var _riskActivitiesService = abp.services.app.riskActivities;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskActivities.Create'),
            edit: abp.auth.hasPermission('Pages.RiskActivities.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskActivities.Delete')
        };

               

		 var _viewRiskActivityModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskActivities/ViewriskActivityModal',
            modalClass: 'ViewRiskActivityModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$riskActivitiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _riskActivitiesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RiskActivitiesTableFilter').val(),
					activityFilter: $('#ActivityFilterId').val(),
					minActiviyTypeFilter: $('#MinActiviyTypeFilterId').val(),
					maxActiviyTypeFilter: $('#MaxActiviyTypeFilterId').val(),
					impactFilter: $('#ImpactFilterId').val(),
					riskTitleFilter: $('#RiskTitleFilterId').val()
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
                                    window.location="/App/RiskActivities/ViewRiskActivity/" + data.record.riskActivity.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/RiskActivities/CreateOrEdit/" + data.record.riskActivity.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteRiskActivity(data.record.riskActivity);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "riskActivity.activity",
						 name: "activity"   
					},
					{
						targets: 2,
						 data: "riskActivity.activiyType",
						 name: "activiyType"   
					},
					{
						targets: 3,
						 data: "riskActivity.impact",
						 name: "impact"   
					},
					{
						targets: 4,
						 data: "riskTitle" ,
						 name: "riskFk.title" 
					}
            ]
        });

        function getRiskActivities() {
            dataTable.ajax.reload();
        }

        function deleteRiskActivity(riskActivity) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskActivitiesService.delete({
                            id: riskActivity.id
                        }).done(function () {
                            getRiskActivities(true);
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
            _riskActivitiesService
                .getRiskActivitiesToExcel({
				filter : $('#RiskActivitiesTableFilter').val(),
					activityFilter: $('#ActivityFilterId').val(),
					minActiviyTypeFilter: $('#MinActiviyTypeFilterId').val(),
					maxActiviyTypeFilter: $('#MaxActiviyTypeFilterId').val(),
					impactFilter: $('#ImpactFilterId').val(),
					riskTitleFilter: $('#RiskTitleFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskActivityModalSaved', function () {
            getRiskActivities();
        });

		$('#GetRiskActivitiesButton').click(function (e) {
            e.preventDefault();
            getRiskActivities();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRiskActivities();
		  }
		});
    });
})();