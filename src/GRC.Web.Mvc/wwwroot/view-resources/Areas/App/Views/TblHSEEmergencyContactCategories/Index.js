ï»¿(function () {
    $(function () {

        var _$tblHSEEmergencyContactCategoriesTable = $('#TblHSEEmergencyContactCategoriesTable');
        var _tblHSEEmergencyContactCategoriesService = abp.services.app.tblHSEEmergencyContactCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEEmergencyContactCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEEmergencyContactCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEEmergencyContactCategories.Delete')
        };

               

		 var _viewTblHSEEmergencyContactCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEmergencyContactCategories/ViewtblHSEEmergencyContactCategoryModal',
            modalClass: 'ViewTblHSEEmergencyContactCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEEmergencyContactCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEEmergencyContactCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEEmergencyContactCategoriesTableFilter').val(),
					emergencyContactCategoryNameFilter: $('#EmergencyContactCategoryNameFilterId').val(),
					isActiveFilter: $('#IsActiveFilterId').val()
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
                                    window.location="/App/TblHSEEmergencyContactCategories/ViewTblHSEEmergencyContactCategory/" + data.record.tblHSEEmergencyContactCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEEmergencyContactCategories/CreateOrEdit/" + data.record.tblHSEEmergencyContactCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEEmergencyContactCategory(data.record.tblHSEEmergencyContactCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEEmergencyContactCategory.emergencyContactCategoryName",
						 name: "emergencyContactCategoryName"   
					},
					{
						targets: 2,
						 data: "tblHSEEmergencyContactCategory.isActive",
						 name: "isActive"  ,
						render: function (isActive) {
							if (isActive) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					}
            ]
        });

        function getTblHSEEmergencyContactCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEEmergencyContactCategory(tblHSEEmergencyContactCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEEmergencyContactCategoriesService.delete({
                            id: tblHSEEmergencyContactCategory.id
                        }).done(function () {
                            getTblHSEEmergencyContactCategories(true);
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
            _tblHSEEmergencyContactCategoriesService
                .getTblHSEEmergencyContactCategoriesToExcel({
				filter : $('#TblHSEEmergencyContactCategoriesTableFilter').val(),
					emergencyContactCategoryNameFilter: $('#EmergencyContactCategoryNameFilterId').val(),
					isActiveFilter: $('#IsActiveFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEEmergencyContactCategoryModalSaved', function () {
            getTblHSEEmergencyContactCategories();
        });

		$('#GetTblHSEEmergencyContactCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblHSEEmergencyContactCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEEmergencyContactCategories();
		  }
		});
    });
})();