(function () {
    $(function () {

        var _$incidentCategoriesTable = $('#IncidentCategoriesTable');
        var _incidentCategoriesService = abp.services.app.incidentCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentCategories.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentCategories.Delete')
        };

               

		 var _viewIncidentCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentCategories/ViewincidentCategoryModal',
            modalClass: 'ViewIncidentCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentCategoriesTableFilter').val(),
					categoryNameFilter: $('#CategoryNameFilterId').val()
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
                                    window.location="/App/IncidentCategories/ViewIncidentCategory/" + data.record.incidentCategory.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentCategories/CreateOrEdit/" + data.record.incidentCategory.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentCategory(data.record.incidentCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentCategory.categoryName",
						 name: "categoryName"   
					}
            ]
        });

        function getIncidentCategories() {
            dataTable.ajax.reload();
        }

        function deleteIncidentCategory(incidentCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentCategoriesService.delete({
                            id: incidentCategory.id
                        }).done(function () {
                            getIncidentCategories(true);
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
            _incidentCategoriesService
                .getIncidentCategoriesToExcel({
				filter : $('#IncidentCategoriesTableFilter').val(),
					categoryNameFilter: $('#CategoryNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentCategoryModalSaved', function () {
            getIncidentCategories();
        });

		$('#GetIncidentCategoriesButton').click(function (e) {
            e.preventDefault();
            getIncidentCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentCategories();
		  }
		});
    });
})();