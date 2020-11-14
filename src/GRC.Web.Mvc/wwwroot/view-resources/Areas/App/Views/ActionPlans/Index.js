(function () {
    $(function () {

        var _$actionPlansTable = $('#ActionPlansTable');
        var _actionPlansService = abp.services.app.actionPlans;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ActionPlans.Create'),
            edit: abp.auth.hasPermission('Pages.ActionPlans.Edit'),
            'delete': abp.auth.hasPermission('Pages.ActionPlans.Delete')
        };

               

		 var _viewActionPlanModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ActionPlans/ViewactionPlanModal',
            modalClass: 'ViewActionPlanModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$actionPlansTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _actionPlansService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ActionPlansTableFilter').val(),
					minObjectiveIdFilter: $('#MinObjectiveIdFilterId').val(),
					maxObjectiveIdFilter: $('#MaxObjectiveIdFilterId').val(),
					planDescriptionFilter: $('#PlanDescriptionFilterId').val(),
					minTargetDateFilter:  getDateFilter($('#MinTargetDateFilterId')),
					maxTargetDateFilter:  getDateFilter($('#MaxTargetDateFilterId')),
					requiredResourceFilter: $('#RequiredResourceFilterId').val(),
					evaluationMethodFilter: $('#EvaluationMethodFilterId').val()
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
                                    window.location="/App/ActionPlans/ViewActionPlan/" + data.record.actionPlan.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ActionPlans/CreateOrEdit/" + data.record.actionPlan.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteActionPlan(data.record.actionPlan);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "actionPlan.objectiveId",
						 name: "objectiveId"   
					},
					{
						targets: 2,
						 data: "actionPlan.planDescription",
						 name: "planDescription"   
					},
					{
						targets: 3,
						 data: "actionPlan.targetDate",
						 name: "targetDate" ,
					render: function (targetDate) {
						if (targetDate) {
							return moment(targetDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 4,
						 data: "actionPlan.requiredResource",
						 name: "requiredResource"   
					},
					{
						targets: 5,
						 data: "actionPlan.evaluationMethod",
						 name: "evaluationMethod"   
					}
            ]
        });

        function getActionPlans() {
            dataTable.ajax.reload();
        }

        function deleteActionPlan(actionPlan) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _actionPlansService.delete({
                            id: actionPlan.id
                        }).done(function () {
                            getActionPlans(true);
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
            _actionPlansService
                .getActionPlansToExcel({
				filter : $('#ActionPlansTableFilter').val(),
					minObjectiveIdFilter: $('#MinObjectiveIdFilterId').val(),
					maxObjectiveIdFilter: $('#MaxObjectiveIdFilterId').val(),
					planDescriptionFilter: $('#PlanDescriptionFilterId').val(),
					minTargetDateFilter:  getDateFilter($('#MinTargetDateFilterId')),
					maxTargetDateFilter:  getDateFilter($('#MaxTargetDateFilterId')),
					requiredResourceFilter: $('#RequiredResourceFilterId').val(),
					evaluationMethodFilter: $('#EvaluationMethodFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditActionPlanModalSaved', function () {
            getActionPlans();
        });

		$('#GetActionPlansButton').click(function (e) {
            e.preventDefault();
            getActionPlans();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getActionPlans();
		  }
		});
    });
})();