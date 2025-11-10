ï»¿(function () {
    $(function () {

        var _$tblAssetCategoriesTable = $('#TblAssetCategoriesTable');
        var _tblAssetCategoriesService = abp.services.app.tblAssetCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblAssetCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblAssetCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblAssetCategories.Delete')
        };

               

		 var _viewTblAssetCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblAssetCategories/ViewtblAssetCategoryModal',
            modalClass: 'ViewTblAssetCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblAssetCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblAssetCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblAssetCategoriesTableFilter').val(),
					assetCategoryFilter: $('#AssetCategoryFilterId').val()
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
                                    window.location="/App/TblAssetCategories/ViewTblAssetCategory/" + data.record.tblAssetCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblAssetCategories/CreateOrEdit/" + data.record.tblAssetCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblAssetCategory(data.record.tblAssetCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblAssetCategory.assetCategory",
						 name: "assetCategory"   
					}
            ]
        });

        function getTblAssetCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblAssetCategory(tblAssetCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblAssetCategoriesService.delete({
                            id: tblAssetCategory.id
                        }).done(function () {
                            getTblAssetCategories(true);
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
            _tblAssetCategoriesService
                .getTblAssetCategoriesToExcel({
				filter : $('#TblAssetCategoriesTableFilter').val(),
					assetCategoryFilter: $('#AssetCategoryFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblAssetCategoryModalSaved', function () {
            getTblAssetCategories();
        });

		$('#GetTblAssetCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblAssetCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblAssetCategories();
		  }
		});
    });
})();