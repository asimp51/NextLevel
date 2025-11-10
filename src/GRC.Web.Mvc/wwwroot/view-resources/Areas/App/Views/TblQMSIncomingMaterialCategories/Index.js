ï»¿(function () {
    $(function () {

        var _$tblQMSIncomingMaterialCategoriesTable = $('#TblQMSIncomingMaterialCategoriesTable');
        var _tblQMSIncomingMaterialCategoriesService = abp.services.app.tblQMSIncomingMaterialCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblQMSIncomingMaterialCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblQMSIncomingMaterialCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblQMSIncomingMaterialCategories.Delete')
        };

               

		 var _viewTblQMSIncomingMaterialCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSIncomingMaterialCategories/ViewtblQMSIncomingMaterialCategoryModal',
            modalClass: 'ViewTblQMSIncomingMaterialCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSIncomingMaterialCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSIncomingMaterialCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSIncomingMaterialCategoriesTableFilter').val(),
					incomingMaterialCategoryNameFilter: $('#IncomingMaterialCategoryNameFilterId').val()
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
                                    window.location="/App/TblQMSIncomingMaterialCategories/ViewTblQMSIncomingMaterialCategory/" + data.record.tblQMSIncomingMaterialCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblQMSIncomingMaterialCategories/CreateOrEdit/" + data.record.tblQMSIncomingMaterialCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSIncomingMaterialCategory(data.record.tblQMSIncomingMaterialCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSIncomingMaterialCategory.incomingMaterialCategoryName",
						 name: "incomingMaterialCategoryName"   
					}
            ]
        });

        function getTblQMSIncomingMaterialCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSIncomingMaterialCategory(tblQMSIncomingMaterialCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSIncomingMaterialCategoriesService.delete({
                            id: tblQMSIncomingMaterialCategory.id
                        }).done(function () {
                            getTblQMSIncomingMaterialCategories(true);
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
            _tblQMSIncomingMaterialCategoriesService
                .getTblQMSIncomingMaterialCategoriesToExcel({
				filter : $('#TblQMSIncomingMaterialCategoriesTableFilter').val(),
					incomingMaterialCategoryNameFilter: $('#IncomingMaterialCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSIncomingMaterialCategoryModalSaved', function () {
            getTblQMSIncomingMaterialCategories();
        });

		$('#GetTblQMSIncomingMaterialCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblQMSIncomingMaterialCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSIncomingMaterialCategories();
		  }
		});
    });
})();