ï»¿(function () {
    $(function () {

        var _$projectBudgetsTable = $('#ProjectBudgetsTable');
        var _projectBudgetsService = abp.services.app.projectBudgets;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectBudgets.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectBudgets.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectBudgets.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectBudgets/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectBudgets/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectBudgetModal'
        });       

		 var _viewProjectBudgetModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectBudgets/ViewprojectBudgetModal',
            modalClass: 'ViewProjectBudgetModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$projectBudgetsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectBudgetsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectBudgetsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minBudgetedAmountFilter: $('#MinBudgetedAmountFilterId').val(),
					maxBudgetedAmountFilter: $('#MaxBudgetedAmountFilterId').val(),
					minActualAmountFilter: $('#MinActualAmountFilterId').val(),
					maxActualAmountFilter: $('#MaxActualAmountFilterId').val(),
					minBalancedAmountFilter: $('#MinBalancedAmountFilterId').val(),
					maxBalancedAmountFilter: $('#MaxBalancedAmountFilterId').val(),
					minCurrencyFilter: $('#MinCurrencyFilterId').val(),
					maxCurrencyFilter: $('#MaxCurrencyFilterId').val(),
					currencyNameFilter: $('#CurrencyNameFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					commentsFilter: $('#CommentsFilterId').val(),
					improvementProjectTitleFilter: $('#ImprovementProjectTitleFilterId').val()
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
                                    _viewProjectBudgetModal.open({ id: data.record.projectBudget.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.projectBudget.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProjectBudget(data.record.projectBudget);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "projectBudget.description",
						 name: "description"   
					},
					{
						targets: 2,
						 data: "projectBudget.budgetedAmount",
						 name: "budgetedAmount"   
					},
					{
						targets: 3,
						 data: "projectBudget.actualAmount",
						 name: "actualAmount"   
					},
					{
						targets: 4,
						 data: "projectBudget.balancedAmount",
						 name: "balancedAmount"   
					},
					{
						targets: 5,
						 data: "projectBudget.currency",
						 name: "currency"   
					},
					{
						targets: 6,
						 data: "projectBudget.currencyName",
						 name: "currencyName"   
					},
					{
						targets: 7,
						 data: "projectBudget.filePath",
						 name: "filePath"   
					},
					{
						targets: 8,
						 data: "projectBudget.comments",
						 name: "comments"   
					},
					{
						targets: 9,
						 data: "improvementProjectTitle" ,
						 name: "improvementProjectFk.title" 
					}
            ]
        });

        function getProjectBudgets() {
            dataTable.ajax.reload();
        }

        function deleteProjectBudget(projectBudget) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectBudgetsService.delete({
                            id: projectBudget.id
                        }).done(function () {
                            getProjectBudgets(true);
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

        $('#CreateNewProjectBudgetButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _projectBudgetsService
                .getProjectBudgetsToExcel({
				filter : $('#ProjectBudgetsTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minBudgetedAmountFilter: $('#MinBudgetedAmountFilterId').val(),
					maxBudgetedAmountFilter: $('#MaxBudgetedAmountFilterId').val(),
					minActualAmountFilter: $('#MinActualAmountFilterId').val(),
					maxActualAmountFilter: $('#MaxActualAmountFilterId').val(),
					minBalancedAmountFilter: $('#MinBalancedAmountFilterId').val(),
					maxBalancedAmountFilter: $('#MaxBalancedAmountFilterId').val(),
					minCurrencyFilter: $('#MinCurrencyFilterId').val(),
					maxCurrencyFilter: $('#MaxCurrencyFilterId').val(),
					currencyNameFilter: $('#CurrencyNameFilterId').val(),
					filePathFilter: $('#FilePathFilterId').val(),
					commentsFilter: $('#CommentsFilterId').val(),
					improvementProjectTitleFilter: $('#ImprovementProjectTitleFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectBudgetModalSaved', function () {
            getProjectBudgets();
        });

		$('#GetProjectBudgetsButton').click(function (e) {
            e.preventDefault();
            getProjectBudgets();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjectBudgets();
		  }
		});
    });
})();