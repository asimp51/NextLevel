ï»¿(function () {
    $(function () {

        var _$tblITAssetSubCategoriesTable = $('#TblITAssetSubCategoriesTable');
        var _tblITAssetSubCategoriesService = abp.services.app.tblITAssetSubCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblITAssetSubCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblITAssetSubCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblITAssetSubCategories.Delete')
        };

               

		 var _viewTblITAssetSubCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblITAssetSubCategories/ViewtblITAssetSubCategoryModal',
            modalClass: 'ViewTblITAssetSubCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblITAssetSubCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblITAssetSubCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblITAssetSubCategoriesTableFilter').val(),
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
                                    window.location="/App/TblITAssetSubCategories/ViewTblITAssetSubCategory/" + data.record.tblITAssetSubCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblITAssetSubCategories/CreateOrEdit/" + data.record.tblITAssetSubCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblITAssetSubCategory(data.record.tblITAssetSubCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblITAssetSubCategory.assetSubCategoryName",
						 name: "assetSubCategoryName"   
					},
					{
						targets: 2,
						 data: "tblAssetCategoryAssetCategory" ,
						 name: "assetCategoryFk.assetCategory" 
					}
            ]
        });

        function getTblITAssetSubCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblITAssetSubCategory(tblITAssetSubCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblITAssetSubCategoriesService.delete({
                            id: tblITAssetSubCategory.id
                        }).done(function () {
                            getTblITAssetSubCategories(true);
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
            _tblITAssetSubCategoriesService
                .getTblITAssetSubCategoriesToExcel({
				filter : $('#TblITAssetSubCategoriesTableFilter').val(),
					assetSubCategoryNameFilter: $('#AssetSubCategoryNameFilterId').val(),
					tblAssetCategoryAssetCategoryFilter: $('#TblAssetCategoryAssetCategoryFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblITAssetSubCategoryModalSaved', function () {
            getTblITAssetSubCategories();
        });

		$('#GetTblITAssetSubCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblITAssetSubCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblITAssetSubCategories();
		  }
		});
    });
})();