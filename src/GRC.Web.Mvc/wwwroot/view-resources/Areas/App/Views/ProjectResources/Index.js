ï»¿(function () {
    $(function () {

        var _$projectResourcesTable = $('#ProjectResourcesTable');
        var _projectResourcesService = abp.services.app.projectResources;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectResources.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectResources.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectResources.Delete')
        };

               

		 var _viewProjectResourceModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectResources/ViewprojectResourceModal',
            modalClass: 'ViewProjectResourceModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$projectResourcesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectResourcesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectResourcesTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					improvementProjectTitleFilter: $('#ImprovementProjectTitleFilterId').val(),
					requiredResouseTitleFilter: $('#RequiredResouseTitleFilterId').val()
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
                                    window.location="/App/ProjectResources/ViewProjectResource/" + data.record.projectResource.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/ProjectResources/CreateOrEdit/" + data.record.projectResource.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProjectResource(data.record.projectResource);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "projectResource.description",
						 name: "description"   
					},
					{
						targets: 2,
						 data: "improvementProjectTitle" ,
						 name: "improvementProjectFk.title" 
					},
					{
						targets: 3,
						 data: "requiredResouseTitle" ,
						 name: "requiredResouseFk.title" 
					}
            ]
        });

        function getProjectResources() {
            dataTable.ajax.reload();
        }

        function deleteProjectResource(projectResource) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectResourcesService.delete({
                            id: projectResource.id
                        }).done(function () {
                            getProjectResources(true);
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
            _projectResourcesService
                .getProjectResourcesToExcel({
				filter : $('#ProjectResourcesTableFilter').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					improvementProjectTitleFilter: $('#ImprovementProjectTitleFilterId').val(),
					requiredResouseTitleFilter: $('#RequiredResouseTitleFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectResourceModalSaved', function () {
            getProjectResources();
        });

		$('#GetProjectResourcesButton').click(function (e) {
            e.preventDefault();
            getProjectResources();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjectResources();
		  }
		});
    });
})();