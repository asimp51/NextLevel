(function () {
    $(function () {

        var _$projectsTable = $('#ProjectsTable');
        var _projectsService = abp.services.app.projects;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Projects.Create'),
            edit: abp.auth.hasPermission('Pages.Projects.Edit'),
            'delete': abp.auth.hasPermission('Pages.Projects.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectModal'
        });       

		 var _viewProjectModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/ViewprojectModal',
            modalClass: 'ViewProjectModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$projectsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minAccessTypeFilter: $('#MinAccessTypeFilterId').val(),
					maxAccessTypeFilter: $('#MaxAccessTypeFilterId').val(),
					iconFilter: $('#IconFilterId').val(),
					colorFilter: $('#ColorFilterId').val(),
					minStartdateFilter:  getDateFilter($('#MinStartdateFilterId')),
					maxStartdateFilter:  getDateFilter($('#MaxStartdateFilterId')),
					minEnddateFilter:  getDateFilter($('#MinEnddateFilterId')),
					maxEnddateFilter:  getDateFilter($('#MaxEnddateFilterId'))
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
                                    _viewProjectModal.open({ id: data.record.project.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.project.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProject(data.record.project);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "project.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "project.description",
						 name: "description"   
					},
					{
						targets: 3,
						 data: "project.accessType",
						 name: "accessType"   
					},
					{
						targets: 4,
						 data: "project.icon",
						 name: "icon"   
					},
					{
						targets: 5,
						 data: "project.color",
						 name: "color"   
					},
					{
						targets: 6,
						 data: "project.startdate",
						 name: "startdate" ,
					render: function (startdate) {
						if (startdate) {
							return moment(startdate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 7,
						 data: "project.enddate",
						 name: "enddate" ,
					render: function (enddate) {
						if (enddate) {
							return moment(enddate).format('L');
						}
						return "";
					}
			  
					}
            ]
        });

        function getProjects() {
            dataTable.ajax.reload();
        }

        function deleteProject(project) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectsService.delete({
                            id: project.id
                        }).done(function () {
                            getProjects(true);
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

        $('#CreateNewProjectButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _projectsService
                .getProjectsToExcel({
				filter : $('#ProjectsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					minAccessTypeFilter: $('#MinAccessTypeFilterId').val(),
					maxAccessTypeFilter: $('#MaxAccessTypeFilterId').val(),
					iconFilter: $('#IconFilterId').val(),
					colorFilter: $('#ColorFilterId').val(),
					minStartdateFilter:  getDateFilter($('#MinStartdateFilterId')),
					maxStartdateFilter:  getDateFilter($('#MaxStartdateFilterId')),
					minEnddateFilter:  getDateFilter($('#MinEnddateFilterId')),
					maxEnddateFilter:  getDateFilter($('#MaxEnddateFilterId'))
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectModalSaved', function () {
            getProjects();
        });

		$('#GetProjectsButton').click(function (e) {
            e.preventDefault();
            getProjects();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjects();
		  }
		});
    });
})();