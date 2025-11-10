ï»¿(function () {
    $(function () {

        var _$tblFSPRPCategoriesTable = $('#TblFSPRPCategoriesTable');
        var _tblFSPRPCategoriesService = abp.services.app.tblFSPRPCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblFSPRPCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblFSPRPCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblFSPRPCategories.Delete')
        };

               

		 var _viewTblFSPRPCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblFSPRPCategories/ViewtblFSPRPCategoryModal',
            modalClass: 'ViewTblFSPRPCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblFSPRPCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblFSPRPCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblFSPRPCategoriesTableFilter').val(),
					pRPCategoryNameFilter: $('#PRPCategoryNameFilterId').val()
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
                                    window.location="/App/TblFSPRPCategories/ViewTblFSPRPCategory/" + data.record.tblFSPRPCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblFSPRPCategories/CreateOrEdit/" + data.record.tblFSPRPCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblFSPRPCategory(data.record.tblFSPRPCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblFSPRPCategory.prpCategoryName",
						 name: "prpCategoryName"   
					}
            ]
        });

        function getTblFSPRPCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblFSPRPCategory(tblFSPRPCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblFSPRPCategoriesService.delete({
                            id: tblFSPRPCategory.id
                        }).done(function () {
                            getTblFSPRPCategories(true);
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
            _tblFSPRPCategoriesService
                .getTblFSPRPCategoriesToExcel({
				filter : $('#TblFSPRPCategoriesTableFilter').val(),
					pRPCategoryNameFilter: $('#PRPCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblFSPRPCategoryModalSaved', function () {
            getTblFSPRPCategories();
        });

		$('#GetTblFSPRPCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblFSPRPCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblFSPRPCategories();
		  }
		});
    });
})();