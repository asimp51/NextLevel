ï»¿(function () {
    $(function () {

        var _$projectTagsTable = $('#ProjectTagsTable');
        var _projectTagsService = abp.services.app.projectTags;
		var _entityTypeFullName = 'GRC.WorkManagement.ProjectTag';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectTags.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectTags.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectTags.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectTags/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectTags/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectTagModal'
        });       

		 var _viewProjectTagModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectTags/ViewprojectTagModal',
            modalClass: 'ViewProjectTagModal'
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

        var dataTable = _$projectTagsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectTagsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectTagsTableFilter').val(),
					tagFilter: $('#TagFilterId').val(),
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
                                    _viewProjectTagModal.open({ id: data.record.projectTag.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.projectTag.id });                                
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
                                    entityId: data.record.projectTag.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProjectTag(data.record.projectTag);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "projectTag.tag",
						 name: "tag"   
					},
					{
						targets: 2,
						 data: "projectName" ,
						 name: "projectFk.name" 
					}
            ]
        });

        function getProjectTags() {
            dataTable.ajax.reload();
        }

        function deleteProjectTag(projectTag) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectTagsService.delete({
                            id: projectTag.id
                        }).done(function () {
                            getProjectTags(true);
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

        $('#CreateNewProjectTagButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _projectTagsService
                .getProjectTagsToExcel({
				filter : $('#ProjectTagsTableFilter').val(),
					tagFilter: $('#TagFilterId').val(),
					projectNameFilter: $('#ProjectNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectTagModalSaved', function () {
            getProjectTags();
        });

		$('#GetProjectTagsButton').click(function (e) {
            e.preventDefault();
            getProjectTags();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjectTags();
		  }
		});
    });
})();