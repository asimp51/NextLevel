ï»¿(function () {
    $(function () {

        var _$projectAssigneesTable = $('#ProjectAssigneesTable');
        var _projectAssigneesService = abp.services.app.projectAssignees;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectAssignees.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectAssignees.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectAssignees.Delete')
        };

               

		 var _viewProjectAssigneeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectAssignees/ViewprojectAssigneeModal',
            modalClass: 'ViewProjectAssigneeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$projectAssigneesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectAssigneesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectAssigneesTableFilter').val(),
					projectNameFilter: $('#ProjectNameFilterId').val(),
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
                                    window.location="/App/ProjectAssignees/ViewProjectAssignee/" + data.record.projectAssignee.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ProjectAssignees/CreateOrEdit/" + data.record.projectAssignee.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProjectAssignee(data.record.projectAssignee);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "projectName" ,
						 name: "projectFk.name" 
					},
					{
						targets: 2,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getProjectAssignees() {
            dataTable.ajax.reload();
        }

        function deleteProjectAssignee(projectAssignee) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectAssigneesService.delete({
                            id: projectAssignee.id
                        }).done(function () {
                            getProjectAssignees(true);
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
            _projectAssigneesService
                .getProjectAssigneesToExcel({
				filter : $('#ProjectAssigneesTableFilter').val(),
					projectNameFilter: $('#ProjectNameFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectAssigneeModalSaved', function () {
            getProjectAssignees();
        });

		$('#GetProjectAssigneesButton').click(function (e) {
            e.preventDefault();
            getProjectAssignees();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjectAssignees();
		  }
		});
    });
})();