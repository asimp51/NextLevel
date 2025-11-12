ï»¿(function () {
    $(function () {

        var _$projectDependenciesTable = $('#ProjectDependenciesTable');
        var _projectDependenciesService = abp.services.app.projectDependencies;
		var _entityTypeFullName = 'GRC.WorkManagement.ProjectDependency';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectDependencies.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectDependencies.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectDependencies.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectDependencies/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectDependencies/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectDependencyModal'
        });       

		 var _viewProjectDependencyModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectDependencies/ViewprojectDependencyModal',
            modalClass: 'ViewProjectDependencyModal'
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

        var dataTable = _$projectDependenciesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectDependenciesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectDependenciesTableFilter').val(),
					minTypeFilter: $('#MinTypeFilterId').val(),
					maxTypeFilter: $('#MaxTypeFilterId').val(),
					dependencyFilter: $('#DependencyFilterId').val(),
					projectNameFilter: $('#ProjectNameFilterId').val()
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
                                    _viewProjectDependencyModal.open({ id: data.record.projectDependency.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.projectDependency.id });                                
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
                                    entityId: data.record.projectDependency.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProjectDependency(data.record.projectDependency);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "projectDependency.type",
						 name: "type"   
					},
					{
						targets: 2,
						 data: "projectDependency.dependency",
						 name: "dependency"   
					},
					{
						targets: 3,
						 data: "projectName" ,
						 name: "projectFk.name" 
					}
            ]
        });

        function getProjectDependencies() {
            dataTable.ajax.reload();
        }

        function deleteProjectDependency(projectDependency) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectDependenciesService.delete({
                            id: projectDependency.id
                        }).done(function () {
                            getProjectDependencies(true);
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

        $('#CreateNewProjectDependencyButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _projectDependenciesService
                .getProjectDependenciesToExcel({
				filter : $('#ProjectDependenciesTableFilter').val(),
					minTypeFilter: $('#MinTypeFilterId').val(),
					maxTypeFilter: $('#MaxTypeFilterId').val(),
					dependencyFilter: $('#DependencyFilterId').val(),
					projectNameFilter: $('#ProjectNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectDependencyModalSaved', function () {
            getProjectDependencies();
        });

		$('#GetProjectDependenciesButton').click(function (e) {
            e.preventDefault();
            getProjectDependencies();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjectDependencies();
		  }
		});
    });
})();