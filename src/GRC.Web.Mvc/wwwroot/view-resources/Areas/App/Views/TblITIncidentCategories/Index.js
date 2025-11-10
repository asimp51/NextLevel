ï»¿(function () {
    $(function () {

        var _$tblITIncidentCategoriesTable = $('#TblITIncidentCategoriesTable');
        var _tblITIncidentCategoriesService = abp.services.app.tblITIncidentCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblITIncidentCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblITIncidentCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblITIncidentCategories.Delete')
        };

               

		 var _viewTblITIncidentCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblITIncidentCategories/ViewtblITIncidentCategoryModal',
            modalClass: 'ViewTblITIncidentCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblITIncidentCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblITIncidentCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblITIncidentCategoriesTableFilter').val(),
					incidentCategoryFilter: $('#IncidentCategoryFilterId').val()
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
                                    window.location="/App/TblITIncidentCategories/ViewTblITIncidentCategory/" + data.record.tblITIncidentCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblITIncidentCategories/CreateOrEdit/" + data.record.tblITIncidentCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblITIncidentCategory(data.record.tblITIncidentCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblITIncidentCategory.incidentCategory",
						 name: "incidentCategory"   
					}
            ]
        });

        function getTblITIncidentCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblITIncidentCategory(tblITIncidentCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblITIncidentCategoriesService.delete({
                            id: tblITIncidentCategory.id
                        }).done(function () {
                            getTblITIncidentCategories(true);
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
            _tblITIncidentCategoriesService
                .getTblITIncidentCategoriesToExcel({
				filter : $('#TblITIncidentCategoriesTableFilter').val(),
					incidentCategoryFilter: $('#IncidentCategoryFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblITIncidentCategoryModalSaved', function () {
            getTblITIncidentCategories();
        });

		$('#GetTblITIncidentCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblITIncidentCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblITIncidentCategories();
		  }
		});
    });
})();