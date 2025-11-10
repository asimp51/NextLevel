ï»¿(function () {
    $(function () {

        var _$tblQMSProductCategoriesTable = $('#TblQMSProductCategoriesTable');
        var _tblQMSProductCategoriesService = abp.services.app.tblQMSProductCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblQMSProductCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblQMSProductCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblQMSProductCategories.Delete')
        };

               

		 var _viewTblQMSProductCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSProductCategories/ViewtblQMSProductCategoryModal',
            modalClass: 'ViewTblQMSProductCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSProductCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSProductCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSProductCategoriesTableFilter').val(),
					productCategoryNameFilter: $('#ProductCategoryNameFilterId').val()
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
                                    window.location="/App/TblQMSProductCategories/ViewTblQMSProductCategory/" + data.record.tblQMSProductCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblQMSProductCategories/CreateOrEdit/" + data.record.tblQMSProductCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSProductCategory(data.record.tblQMSProductCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSProductCategory.productCategoryName",
						 name: "productCategoryName"   
					}
            ]
        });

        function getTblQMSProductCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSProductCategory(tblQMSProductCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSProductCategoriesService.delete({
                            id: tblQMSProductCategory.id
                        }).done(function () {
                            getTblQMSProductCategories(true);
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
            _tblQMSProductCategoriesService
                .getTblQMSProductCategoriesToExcel({
				filter : $('#TblQMSProductCategoriesTableFilter').val(),
					productCategoryNameFilter: $('#ProductCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSProductCategoryModalSaved', function () {
            getTblQMSProductCategories();
        });

		$('#GetTblQMSProductCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblQMSProductCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSProductCategories();
		  }
		});
    });
})();