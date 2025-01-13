(function () {
    $(function () {

        var _$bcDependenciesTable = $('#BCDependenciesTable');
        var _bcDependenciesService = abp.services.app.bcDependencies;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCDependencies.Create'),
            edit: abp.auth.hasPermission('Pages.BCDependencies.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCDependencies.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/BCDependencies/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCDependencies/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditBCDependencyModal'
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

        var dataTable = _$bcDependenciesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _bcDependenciesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#BCDependenciesTableFilter').val(),
					dependencyTypeFilter: $('#DependencyTypeFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					commentsFilter: $('#CommentsFilterId').val(),
					processesFilter: $('#ProcessesFilterId').val(),
					activityFilter: $('#ActivityFilterId').val(),
					vendorsFilter: $('#VendorsFilterId').val(),
					upDepartmentsFilter: $('#UpDepartmentsFilterId').val(),
					dNDepartmentsFilter: $('#DNDepartmentsFilterId').val(),
					eActivityFilter: $('#EActivityFilterId').val(),
					uActivityFilter: $('#UActivityFilterId').val(),
					dActivityFilter: $('#DActivityFilterId').val(),
					eCommentsFilter: $('#ECommentsFilterId').val(),
					dCommentsFilter: $('#DCommentsFilterId').val(),
					uCommentsFilter: $('#UCommentsFilterId').val(),
					biProcessTitleFilter: $('#BIProcessTitleFilterId').val()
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
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.bcDependency.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteBCDependency(data.record.bcDependency);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "bcDependency.dependencyType",
						 name: "dependencyType"   
					},
					{
						targets: 3,
						 data: "bcDependency.description",
						 name: "description"   
					},
					{
						targets: 4,
						 data: "bcDependency.comments",
						 name: "comments"   
					},
					{
						targets: 5,
						 data: "bcDependency.processes",
						 name: "processes"   
					},
					{
						targets: 6,
						 data: "bcDependency.activity",
						 name: "activity"   
					},
					{
						targets: 7,
						 data: "bcDependency.vendors",
						 name: "vendors"   
					},
					{
						targets: 8,
						 data: "bcDependency.upDepartments",
						 name: "upDepartments"   
					},
					{
						targets: 9,
						 data: "bcDependency.dnDepartments",
						 name: "dnDepartments"   
					},
					{
						targets: 10,
						 data: "bcDependency.eActivity",
						 name: "eActivity"   
					},
					{
						targets: 11,
						 data: "bcDependency.uActivity",
						 name: "uActivity"   
					},
					{
						targets: 12,
						 data: "bcDependency.dActivity",
						 name: "dActivity"   
					},
					{
						targets: 13,
						 data: "bcDependency.eComments",
						 name: "eComments"   
					},
					{
						targets: 14,
						 data: "bcDependency.dComments",
						 name: "dComments"   
					},
					{
						targets: 15,
						 data: "bcDependency.uComments",
						 name: "uComments"   
					},
					{
						targets: 16,
						 data: "biProcessTitle" ,
						 name: "biProcessFk.title" 
					}
            ]
        });

        function getBCDependencies() {
            dataTable.ajax.reload();
        }

        function deleteBCDependency(bcDependency) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcDependenciesService.delete({
                            id: bcDependency.id
                        }).done(function () {
                            getBCDependencies(true);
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

        $('#CreateNewBCDependencyButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditBCDependencyModalSaved', function () {
            getBCDependencies();
        });

		$('#GetBCDependenciesButton').click(function (e) {
            e.preventDefault();
            getBCDependencies();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getBCDependencies();
		  }
		});
		
		
		
    });
})();
