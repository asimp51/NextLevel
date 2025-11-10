ï»¿(function () {
    $(function () {

        var _$tblQMSBreakdownCategoriesTable = $('#TblQMSBreakdownCategoriesTable');
        var _tblQMSBreakdownCategoriesService = abp.services.app.tblQMSBreakdownCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblQMSBreakdownCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblQMSBreakdownCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblQMSBreakdownCategories.Delete')
        };

               

		 var _viewTblQMSBreakdownCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSBreakdownCategories/ViewtblQMSBreakdownCategoryModal',
            modalClass: 'ViewTblQMSBreakdownCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblQMSBreakdownCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblQMSBreakdownCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblQMSBreakdownCategoriesTableFilter').val(),
					breakdownCategoryNameFilter: $('#BreakdownCategoryNameFilterId').val()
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
                                    window.location="/App/TblQMSBreakdownCategories/ViewTblQMSBreakdownCategory/" + data.record.tblQMSBreakdownCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblQMSBreakdownCategories/CreateOrEdit/" + data.record.tblQMSBreakdownCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblQMSBreakdownCategory(data.record.tblQMSBreakdownCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblQMSBreakdownCategory.breakdownCategoryName",
						 name: "breakdownCategoryName"   
					}
            ]
        });

        function getTblQMSBreakdownCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblQMSBreakdownCategory(tblQMSBreakdownCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblQMSBreakdownCategoriesService.delete({
                            id: tblQMSBreakdownCategory.id
                        }).done(function () {
                            getTblQMSBreakdownCategories(true);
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
            _tblQMSBreakdownCategoriesService
                .getTblQMSBreakdownCategoriesToExcel({
				filter : $('#TblQMSBreakdownCategoriesTableFilter').val(),
					breakdownCategoryNameFilter: $('#BreakdownCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblQMSBreakdownCategoryModalSaved', function () {
            getTblQMSBreakdownCategories();
        });

		$('#GetTblQMSBreakdownCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblQMSBreakdownCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblQMSBreakdownCategories();
		  }
		});
    });
})();