ï»¿(function () {
    $(function () {

        var _$projectGoalsTable = $('#ProjectGoalsTable');
        var _projectGoalsService = abp.services.app.projectGoals;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectGoals.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectGoals.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectGoals.Delete')
        };

               

		 var _viewProjectGoalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectGoals/ViewprojectGoalModal',
            modalClass: 'ViewProjectGoalModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$projectGoalsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectGoalsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectGoalsTableFilter').val(),
					improvementProjectTitleFilter: $('#ImprovementProjectTitleFilterId').val(),
					goalNameFilter: $('#GoalNameFilterId').val()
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
                                    window.location="/App/ProjectGoals/ViewProjectGoal/" + data.record.projectGoal.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ProjectGoals/CreateOrEdit/" + data.record.projectGoal.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProjectGoal(data.record.projectGoal);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "improvementProjectTitle" ,
						 name: "improvementProjectFk.title" 
					},
					{
						targets: 2,
						 data: "goalName" ,
						 name: "goalFk.name" 
					}
            ]
        });

        function getProjectGoals() {
            dataTable.ajax.reload();
        }

        function deleteProjectGoal(projectGoal) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectGoalsService.delete({
                            id: projectGoal.id
                        }).done(function () {
                            getProjectGoals(true);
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
            _projectGoalsService
                .getProjectGoalsToExcel({
				filter : $('#ProjectGoalsTableFilter').val(),
					improvementProjectTitleFilter: $('#ImprovementProjectTitleFilterId').val(),
					goalNameFilter: $('#GoalNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectGoalModalSaved', function () {
            getProjectGoals();
        });

		$('#GetProjectGoalsButton').click(function (e) {
            e.preventDefault();
            getProjectGoals();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjectGoals();
		  }
		});
    });
})();