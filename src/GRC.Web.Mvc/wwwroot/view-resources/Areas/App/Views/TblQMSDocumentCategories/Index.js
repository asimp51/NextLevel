ï»¿(function () {
    $(function () {

        var _$tblQMSDocumentCategoriesTable = $('#TblQMSDocumentCategoriesTable');
        var _tblQMSDocumentCategoriesService = abp.services.app.tblQMSDocumentCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblQMSDocumentCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblQMSDocumentCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblQMSDocumentCategories.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSDocumentCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblQMSDocumentCategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblQMSDocumentCategoryModal'
        });       

		 var _viewTblQMSDocumentCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSDocumentCategories/ViewtblQMSDocumentCategoryModal',
            modalClass: 'ViewTblQMSDocumentCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSDocumentCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSDocumentCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSDocumentCategoriesTableFilter').val(),
					documentCategoryNameFilter: $('#DocumentCategoryNameFilterId').val()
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
                                    _viewTblQMSDocumentCategoryModal.open({ id: data.record.tblQMSDocumentCategory.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.tblQMSDocumentCategory.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSDocumentCategory(data.record.tblQMSDocumentCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSDocumentCategory.documentCategoryName",
						 name: "documentCategoryName"   
					}
            ]
        });

        function getTblQMSDocumentCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSDocumentCategory(tblQMSDocumentCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSDocumentCategoriesService.delete({
                            id: tblQMSDocumentCategory.id
                        }).done(function () {
                            getTblQMSDocumentCategories(true);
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

        $('#CreateNewTblQMSDocumentCategoryButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _tblQMSDocumentCategoriesService
                .getTblQMSDocumentCategoriesToExcel({
				filter : $('#TblQMSDocumentCategoriesTableFilter').val(),
					documentCategoryNameFilter: $('#DocumentCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSDocumentCategoryModalSaved', function () {
            getTblQMSDocumentCategories();
        });

		$('#GetTblQMSDocumentCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblQMSDocumentCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSDocumentCategories();
		  }
		});
    });
})();