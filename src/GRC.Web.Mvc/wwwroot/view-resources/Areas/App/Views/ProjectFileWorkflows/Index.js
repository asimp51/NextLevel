ï»¿(function () {
    $(function () {

        var _$projectFileWorkflowsTable = $('#ProjectFileWorkflowsTable');
        var _projectFileWorkflowsService = abp.services.app.projectFileWorkflows;
		var _entityTypeFullName = 'GRC.WorkManagement.ProjectFileWorkflow';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectFileWorkflows.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectFileWorkflows.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectFileWorkflows.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFileWorkflows/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFileWorkflows/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectFileWorkflowModal'
        });       

		 var _viewProjectFileWorkflowModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFileWorkflows/ViewprojectFileWorkflowModal',
            modalClass: 'ViewProjectFileWorkflowModal'
        });

		        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
		        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$projectFileWorkflowsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectFileWorkflowsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectFileWorkflowsTableFilter').val(),
					commentFilter: $('#CommentFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					projectFileFileNameFilter: $('#ProjectFileFileNameFilterId').val()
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
                                    _viewProjectFileWorkflowModal.open({ id: data.record.projectFileWorkflow.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.projectFileWorkflow.id });                                
                            }
                        },
                        {
                            text: app.localize('History'),
                            visible: function () {
                                return entityHistoryIsEnabled();
                            },
                            action: function (data) {
                                _entityTypeHistoryModal.open({
                                    entityTypeFullName: _entityTypeFullName,
                                    entityId: data.record.projectFileWorkflow.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProjectFileWorkflow(data.record.projectFileWorkflow);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "projectFileWorkflow.comment",
						 name: "comment"   
					},
					{
						targets: 2,
						 data: "projectFileWorkflow.status",
						 name: "status"   
					},
					{
						targets: 3,
						 data: "userName" ,
						 name: "userFk.name" 
					},
					{
						targets: 4,
						 data: "projectFileFileName" ,
						 name: "projectFileFk.fileName" 
					}
            ]
        });

        function getProjectFileWorkflows() {
            dataTable.ajax.reload();
        }

        function deleteProjectFileWorkflow(projectFileWorkflow) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectFileWorkflowsService.delete({
                            id: projectFileWorkflow.id
                        }).done(function () {
                            getProjectFileWorkflows(true);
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

        $('#CreateNewProjectFileWorkflowButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _projectFileWorkflowsService
                .getProjectFileWorkflowsToExcel({
				filter : $('#ProjectFileWorkflowsTableFilter').val(),
					commentFilter: $('#CommentFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					projectFileFileNameFilter: $('#ProjectFileFileNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectFileWorkflowModalSaved', function () {
            getProjectFileWorkflows();
        });

		$('#GetProjectFileWorkflowsButton').click(function (e) {
            e.preventDefault();
            getProjectFileWorkflows();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjectFileWorkflows();
		  }
		});
    });
})();