ï»¿(function () {
    $(function () {

        var _$projectSubTypesTable = $('#ProjectSubTypesTable');
        var _projectSubTypesService = abp.services.app.projectSubTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectSubTypes.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectSubTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectSubTypes.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectSubTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectSubTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectSubTypeModal'
        });       

		 var _viewProjectSubTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectSubTypes/ViewprojectSubTypeModal',
            modalClass: 'ViewProjectSubTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$projectSubTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectSubTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectSubTypesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					projectTypeNameFilter: $('#ProjectTypeNameFilterId').val()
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
                                    _viewProjectSubTypeModal.open({ id: data.record.projectSubType.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.projectSubType.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProjectSubType(data.record.projectSubType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "projectSubType.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "projectTypeName" ,
						 name: "projectTypeFk.name" 
					}
            ]
        });

        function getProjectSubTypes() {
            dataTable.ajax.reload();
        }

        function deleteProjectSubType(projectSubType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectSubTypesService.delete({
                            id: projectSubType.id
                        }).done(function () {
                            getProjectSubTypes(true);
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

        $('#CreateNewProjectSubTypeButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _projectSubTypesService
                .getProjectSubTypesToExcel({
				filter : $('#ProjectSubTypesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					projectTypeNameFilter: $('#ProjectTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectSubTypeModalSaved', function () {
            getProjectSubTypes();
        });

		$('#GetProjectSubTypesButton').click(function (e) {
            e.preventDefault();
            getProjectSubTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjectSubTypes();
		  }
		});
    });
})();