ï»¿(function () {
    $(function () {

        var _$tblHSEEmployeeCategoriesTable = $('#TblHSEEmployeeCategoriesTable');
        var _tblHSEEmployeeCategoriesService = abp.services.app.tblHSEEmployeeCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEEmployeeCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEEmployeeCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEEmployeeCategories.Delete')
        };

               

		 var _viewTblHSEEmployeeCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEmployeeCategories/ViewtblHSEEmployeeCategoryModal',
            modalClass: 'ViewTblHSEEmployeeCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEEmployeeCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEEmployeeCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEEmployeeCategoriesTableFilter').val(),
					employeeCategoryNameFilter: $('#EmployeeCategoryNameFilterId').val()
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
                                    window.location="/App/TblHSEEmployeeCategories/ViewTblHSEEmployeeCategory/" + data.record.tblHSEEmployeeCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEEmployeeCategories/CreateOrEdit/" + data.record.tblHSEEmployeeCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEEmployeeCategory(data.record.tblHSEEmployeeCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEEmployeeCategory.employeeCategoryName",
						 name: "employeeCategoryName"   
					}
            ]
        });

        function getTblHSEEmployeeCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEEmployeeCategory(tblHSEEmployeeCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEEmployeeCategoriesService.delete({
                            id: tblHSEEmployeeCategory.id
                        }).done(function () {
                            getTblHSEEmployeeCategories(true);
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
            _tblHSEEmployeeCategoriesService
                .getTblHSEEmployeeCategoriesToExcel({
				filter : $('#TblHSEEmployeeCategoriesTableFilter').val(),
					employeeCategoryNameFilter: $('#EmployeeCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEEmployeeCategoryModalSaved', function () {
            getTblHSEEmployeeCategories();
        });

		$('#GetTblHSEEmployeeCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblHSEEmployeeCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEEmployeeCategories();
		  }
		});
    });
})();