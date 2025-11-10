ï»¿(function () {
    $(function () {

        var _$tblITAssetCategoriesTable = $('#TblITAssetCategoriesTable');
        var _tblITAssetCategoriesService = abp.services.app.tblITAssetCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblITAssetCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblITAssetCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblITAssetCategories.Delete')
        };

               

		 var _viewTblITAssetCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblITAssetCategories/ViewtblITAssetCategoryModal',
            modalClass: 'ViewTblITAssetCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblITAssetCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblITAssetCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblITAssetCategoriesTableFilter').val(),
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
                                    window.location="/App/TblITAssetCategories/ViewTblITAssetCategory/" + data.record.tblITAssetCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblITAssetCategories/CreateOrEdit/" + data.record.tblITAssetCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblITAssetCategory(data.record.tblITAssetCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblITAssetCategory.assetCategory",
						 name: "assetCategory"   
					}
            ]
        });

        function getTblITAssetCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblITAssetCategory(tblITAssetCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblITAssetCategoriesService.delete({
                            id: tblITAssetCategory.id
                        }).done(function () {
                            getTblITAssetCategories(true);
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
            _tblITAssetCategoriesService
                .getTblITAssetCategoriesToExcel({
				filter : $('#TblITAssetCategoriesTableFilter').val(),
					assetCategoryFilter: $('#AssetCategoryFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblITAssetCategoryModalSaved', function () {
            getTblITAssetCategories();
        });

		$('#GetTblITAssetCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblITAssetCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblITAssetCategories();
		  }
		});
    });
})();