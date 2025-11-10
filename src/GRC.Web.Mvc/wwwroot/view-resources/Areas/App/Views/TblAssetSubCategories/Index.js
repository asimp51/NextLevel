ï»¿(function () {
    $(function () {

        var _$tblAssetSubCategoriesTable = $('#TblAssetSubCategoriesTable');
        var _tblAssetSubCategoriesService = abp.services.app.tblAssetSubCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblAssetSubCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblAssetSubCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblAssetSubCategories.Delete')
        };

               

		 var _viewTblAssetSubCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblAssetSubCategories/ViewtblAssetSubCategoryModal',
            modalClass: 'ViewTblAssetSubCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblAssetSubCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblAssetSubCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblAssetSubCategoriesTableFilter').val(),
					assetSubCategoryNameFilter: $('#AssetSubCategoryNameFilterId').val(),
					tblAssetCategoryAssetCategoryFilter: $('#TblAssetCategoryAssetCategoryFilterId').val()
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
                                    window.location="/App/TblAssetSubCategories/ViewTblAssetSubCategory/" + data.record.tblAssetSubCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblAssetSubCategories/CreateOrEdit/" + data.record.tblAssetSubCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblAssetSubCategory(data.record.tblAssetSubCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblAssetSubCategory.assetSubCategoryName",
						 name: "assetSubCategoryName"   
					},
					{
						targets: 2,
						 data: "tblAssetCategoryAssetCategory" ,
						 name: "tblAssetCategoryFk.assetCategory" 
					}
            ]
        });

        function getTblAssetSubCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblAssetSubCategory(tblAssetSubCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblAssetSubCategoriesService.delete({
                            id: tblAssetSubCategory.id
                        }).done(function () {
                            getTblAssetSubCategories(true);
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
            _tblAssetSubCategoriesService
                .getTblAssetSubCategoriesToExcel({
				filter : $('#TblAssetSubCategoriesTableFilter').val(),
					assetSubCategoryNameFilter: $('#AssetSubCategoryNameFilterId').val(),
					tblAssetCategoryAssetCategoryFilter: $('#TblAssetCategoryAssetCategoryFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblAssetSubCategoryModalSaved', function () {
            getTblAssetSubCategories();
        });

		$('#GetTblAssetSubCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblAssetSubCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblAssetSubCategories();
		  }
		});
    });
})();