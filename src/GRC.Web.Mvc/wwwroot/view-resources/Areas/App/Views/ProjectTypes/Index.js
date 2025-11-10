ï»¿(function () {
    $(function () {

        var _$projectTypesTable = $('#ProjectTypesTable');
        var _projectTypesService = abp.services.app.projectTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectTypes.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectTypes.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectTypeModal'
        });       

		 var _viewProjectTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectTypes/ViewprojectTypeModal',
            modalClass: 'ViewProjectTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$projectTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectTypesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					iconFilter: $('#IconFilterId').val()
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
                                    _viewProjectTypeModal.open({ id: data.record.projectType.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.projectType.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProjectType(data.record.projectType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "projectType.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "projectType.icon",
						 name: "icon"   
					}
            ]
        });

        function getProjectTypes() {
            dataTable.ajax.reload();
        }

        function deleteProjectType(projectType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectTypesService.delete({
                            id: projectType.id
                        }).done(function () {
                            getProjectTypes(true);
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

        $('#CreateNewProjectTypeButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _projectTypesService
                .getProjectTypesToExcel({
				filter : $('#ProjectTypesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					iconFilter: $('#IconFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectTypeModalSaved', function () {
            getProjectTypes();
        });

		$('#GetProjectTypesButton').click(function (e) {
            e.preventDefault();
            getProjectTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjectTypes();
		  }
		});
    });
})();