ï»¿(function () {
    $(function () {

        var _$tblHSEHazardCategoriesTable = $('#TblHSEHazardCategoriesTable');
        var _tblHSEHazardCategoriesService = abp.services.app.tblHSEHazardCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEHazardCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEHazardCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEHazardCategories.Delete')
        };

               

		 var _viewTblHSEHazardCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEHazardCategories/ViewtblHSEHazardCategoryModal',
            modalClass: 'ViewTblHSEHazardCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEHazardCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEHazardCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEHazardCategoriesTableFilter').val(),
					hazardCategoryNameFilter: $('#HazardCategoryNameFilterId').val()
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
                                    window.location="/App/TblHSEHazardCategories/ViewTblHSEHazardCategory/" + data.record.tblHSEHazardCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEHazardCategories/CreateOrEdit/" + data.record.tblHSEHazardCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEHazardCategory(data.record.tblHSEHazardCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEHazardCategory.hazardCategoryName",
						 name: "hazardCategoryName"   
					}
            ]
        });

        function getTblHSEHazardCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEHazardCategory(tblHSEHazardCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEHazardCategoriesService.delete({
                            id: tblHSEHazardCategory.id
                        }).done(function () {
                            getTblHSEHazardCategories(true);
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
            _tblHSEHazardCategoriesService
                .getTblHSEHazardCategoriesToExcel({
				filter : $('#TblHSEHazardCategoriesTableFilter').val(),
					hazardCategoryNameFilter: $('#HazardCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEHazardCategoryModalSaved', function () {
            getTblHSEHazardCategories();
        });

		$('#GetTblHSEHazardCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblHSEHazardCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEHazardCategories();
		  }
		});
    });
})();