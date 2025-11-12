ï»¿(function () {
    $(function () {

        var _$projectRisksTable = $('#ProjectRisksTable');
        var _projectRisksService = abp.services.app.projectRisks;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectRisks.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectRisks.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectRisks.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/ProjectRisks/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectRisks/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditProjectRiskModal'
                });
                   

		 var _viewProjectRiskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectRisks/ViewprojectRiskModal',
            modalClass: 'ViewProjectRiskModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
        }

        var dataTable = _$projectRisksTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _projectRisksService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ProjectRisksTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					projectSubTypeTitleFilter: $('#ProjectSubTypeTitleFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewProjectRiskModal.open({ id: data.record.projectRisk.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.projectRisk.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteProjectRisk(data.record.projectRisk);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "projectRisk.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "projectRisk.description",
						 name: "description"   
					},
					{
						targets: 4,
						 data: "projectSubTypeTitle" ,
						 name: "projectSubTypeFk.title" 
					}
            ]
        });

        function getProjectRisks() {
            dataTable.ajax.reload();
        }

        function deleteProjectRisk(projectRisk) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectRisksService.delete({
                            id: projectRisk.id
                        }).done(function () {
                            getProjectRisks(true);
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

        $('#CreateNewProjectRiskButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _projectRisksService
                .getProjectRisksToExcel({
				filter : $('#ProjectRisksTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					projectSubTypeTitleFilter: $('#ProjectSubTypeTitleFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectRiskModalSaved', function () {
            getProjectRisks();
        });

		$('#GetProjectRisksButton').click(function (e) {
            e.preventDefault();
            getProjectRisks();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getProjectRisks();
		  }
		});
		
		
		
    });
})();
