ï»¿(function () {
    $(function () {

        var _$tblHSEIncidentCategoriesTable = $('#TblHSEIncidentCategoriesTable');
        var _tblHSEIncidentCategoriesService = abp.services.app.tblHSEIncidentCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEIncidentCategories.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEIncidentCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEIncidentCategories.Delete')
        };

               

		 var _viewTblHSEIncidentCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEIncidentCategories/ViewtblHSEIncidentCategoryModal',
            modalClass: 'ViewTblHSEIncidentCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEIncidentCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEIncidentCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEIncidentCategoriesTableFilter').val(),
					incidentCategoryNameFilter: $('#IncidentCategoryNameFilterId').val()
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
                                    window.location="/App/TblHSEIncidentCategories/ViewTblHSEIncidentCategory/" + data.record.tblHSEIncidentCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEIncidentCategories/CreateOrEdit/" + data.record.tblHSEIncidentCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEIncidentCategory(data.record.tblHSEIncidentCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEIncidentCategory.incidentCategoryName",
						 name: "incidentCategoryName"   
					}
            ]
        });

        function getTblHSEIncidentCategories() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEIncidentCategory(tblHSEIncidentCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEIncidentCategoriesService.delete({
                            id: tblHSEIncidentCategory.id
                        }).done(function () {
                            getTblHSEIncidentCategories(true);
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
            _tblHSEIncidentCategoriesService
                .getTblHSEIncidentCategoriesToExcel({
				filter : $('#TblHSEIncidentCategoriesTableFilter').val(),
					incidentCategoryNameFilter: $('#IncidentCategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEIncidentCategoryModalSaved', function () {
            getTblHSEIncidentCategories();
        });

		$('#GetTblHSEIncidentCategoriesButton').click(function (e) {
            e.preventDefault();
            getTblHSEIncidentCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEIncidentCategories();
		  }
		});
    });
})();