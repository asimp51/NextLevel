ï»¿(function () {
    $(function () {

        var _$goalsTable = $('#GoalsTable');
        var _goalsService = abp.services.app.goals;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Goals.Create'),
            edit: abp.auth.hasPermission('Pages.Goals.Edit'),
            'delete': abp.auth.hasPermission('Pages.Goals.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Goals/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Goals/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditGoalModal'
        });       

		 var _viewGoalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Goals/ViewgoalModal',
            modalClass: 'ViewGoalModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$goalsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _goalsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#GoalsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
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
                                    _viewGoalModal.open({ id: data.record.goal.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.goal.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteGoal(data.record.goal);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "goal.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "goal.description",
						 name: "description"   
					}
            ]
        });

        function getGoals() {
            dataTable.ajax.reload();
        }

        function deleteGoal(goal) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _goalsService.delete({
                            id: goal.id
                        }).done(function () {
                            getGoals(true);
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

        $('#CreateNewGoalButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _goalsService
                .getGoalsToExcel({
				filter : $('#GoalsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditGoalModalSaved', function () {
            getGoals();
        });

		$('#GetGoalsButton').click(function (e) {
            e.preventDefault();
            getGoals();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getGoals();
		  }
		});
    });
})();