ï»¿(function () {
    $(function () {

        var _$incidentSubCategoriesTable = $('#IncidentSubCategoriesTable');
        var _incidentSubCategoriesService = abp.services.app.incidentSubCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentSubCategories.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentSubCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentSubCategories.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentSubCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentSubCategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentSubCategoryModal'
        });       

		 var _viewIncidentSubCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentSubCategories/ViewincidentSubCategoryModal',
            modalClass: 'ViewIncidentSubCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentSubCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentSubCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentSubCategoriesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					fonticonFilter: $('#FonticonFilterId').val(),
					incidentCategoryCategoryNameFilter: $('#IncidentCategoryCategoryNameFilterId').val()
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
                                    _viewIncidentSubCategoryModal.open({ id: data.record.incidentSubCategory.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.incidentSubCategory.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentSubCategory(data.record.incidentSubCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentSubCategory.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "incidentSubCategory.fonticon",
						 name: "fonticon"   
					},
					{
						targets: 3,
						 data: "incidentCategoryCategoryName" ,
						 name: "incidentCategoryFk.categoryName" 
					}
            ]
        });

        function getIncidentSubCategories() {
            dataTable.ajax.reload();
        }

        function deleteIncidentSubCategory(incidentSubCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentSubCategoriesService.delete({
                            id: incidentSubCategory.id
                        }).done(function () {
                            getIncidentSubCategories(true);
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

        $('#CreateNewIncidentSubCategoryButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _incidentSubCategoriesService
                .getIncidentSubCategoriesToExcel({
				filter : $('#IncidentSubCategoriesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					fonticonFilter: $('#FonticonFilterId').val(),
					incidentCategoryCategoryNameFilter: $('#IncidentCategoryCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentSubCategoryModalSaved', function () {
            getIncidentSubCategories();
        });

		$('#GetIncidentSubCategoriesButton').click(function (e) {
            e.preventDefault();
            getIncidentSubCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentSubCategories();
		  }
		});
    });
})();