ï»¿(function () {
    $(function () {

        var _$tblITIncidentSubCategoriesTable = $('#TblITIncidentSubCategoriesTable');
        var _tblITIncidentSubCategoriesService = abp.services.app.tblITIncidentSubCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblITIncidentSubCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblITIncidentSubCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblITIncidentSubCategories.Delete')
        };

               

		 var _viewTblITIncidentSubCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblITIncidentSubCategories/ViewtblITIncidentSubCategoryModal',
            modalClass: 'ViewTblITIncidentSubCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblITIncidentSubCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblITIncidentSubCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblITIncidentSubCategoriesTableFilter').val(),
					incidentSubCategoryFilter: $('#IncidentSubCategoryFilterId').val(),
					tblITIncidentCategoryIncidentCategoryFilter: $('#TblITIncidentCategoryIncidentCategoryFilterId').val()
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
                                    window.location="/App/TblITIncidentSubCategories/ViewTblITIncidentSubCategory/" + data.record.tblITIncidentSubCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblITIncidentSubCategories/CreateOrEdit/" + data.record.tblITIncidentSubCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblITIncidentSubCategory(data.record.tblITIncidentSubCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblITIncidentSubCategory.incidentSubCategory",
						 name: "incidentSubCategory"   
					},
					{
						targets: 2,
						 data: "tblITIncidentCategoryIncidentCategory" ,
						 name: "incidentCategoryFk.incidentCategory" 
					}
            ]
        });

        function getTblITIncidentSubCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblITIncidentSubCategory(tblITIncidentSubCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblITIncidentSubCategoriesService.delete({
                            id: tblITIncidentSubCategory.id
                        }).done(function () {
                            getTblITIncidentSubCategories(true);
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
            _tblITIncidentSubCategoriesService
                .getTblITIncidentSubCategoriesToExcel({
				filter : $('#TblITIncidentSubCategoriesTableFilter').val(),
					incidentSubCategoryFilter: $('#IncidentSubCategoryFilterId').val(),
					tblITIncidentCategoryIncidentCategoryFilter: $('#TblITIncidentCategoryIncidentCategoryFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblITIncidentSubCategoryModalSaved', function () {
            getTblITIncidentSubCategories();
        });

		$('#GetTblITIncidentSubCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblITIncidentSubCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblITIncidentSubCategories();
		  }
		});
    });
})();