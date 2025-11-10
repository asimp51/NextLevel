ï»¿(function () {
    $(function () {

        var _$eventSubCategoriesTable = $('#EventSubCategoriesTable');
        var _eventSubCategoriesService = abp.services.app.eventSubCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.EventSubCategories.Create'),
            edit: abp.auth.hasPermission('Pages.EventSubCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.EventSubCategories.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/EventSubCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/EventSubCategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditEventSubCategoryModal'
        });       

		 var _viewEventSubCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/EventSubCategories/VieweventSubCategoryModal',
            modalClass: 'ViewEventSubCategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$eventSubCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _eventSubCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#EventSubCategoriesTableFilter').val(),
					subCategoryFilter: $('#SubCategoryFilterId').val(),
					minEventIdFilter: $('#MinEventIdFilterId').val(),
					maxEventIdFilter: $('#MaxEventIdFilterId').val()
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
                                    _viewEventSubCategoryModal.open({ id: data.record.eventSubCategory.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.eventSubCategory.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteEventSubCategory(data.record.eventSubCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "eventSubCategory.subCategory",
						 name: "subCategory"   
					},
					{
						targets: 2,
						 data: "eventSubCategory.eventId",
						 name: "eventId"   
					}
            ]
        });

        function getEventSubCategories() {
            dataTable.ajax.reload();
        }

        function deleteEventSubCategory(eventSubCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _eventSubCategoriesService.delete({
                            id: eventSubCategory.id
                        }).done(function () {
                            getEventSubCategories(true);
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

        $('#CreateNewEventSubCategoryButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _eventSubCategoriesService
                .getEventSubCategoriesToExcel({
				filter : $('#EventSubCategoriesTableFilter').val(),
					subCategoryFilter: $('#SubCategoryFilterId').val(),
					minEventIdFilter: $('#MinEventIdFilterId').val(),
					maxEventIdFilter: $('#MaxEventIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditEventSubCategoryModalSaved', function () {
            getEventSubCategories();
        });

		$('#GetEventSubCategoriesButton').click(function (e) {
            e.preventDefault();
            getEventSubCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getEventSubCategories();
		  }
		});
    });
})();