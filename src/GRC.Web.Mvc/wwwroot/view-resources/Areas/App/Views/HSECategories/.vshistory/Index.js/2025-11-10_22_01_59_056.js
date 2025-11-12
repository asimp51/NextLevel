ï»¿(function () {
    $(function () {

        var _$hseCategoriesTable = $('#HSECategoriesTable');
        var _hseCategoriesService = abp.services.app.hseCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.HSECategories.Create'),
            edit: abp.auth.hasPermission('Pages.HSECategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.HSECategories.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSECategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/HSECategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditHSECategoryModal'
        });       

		 var _viewHSECategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HSECategories/ViewhseCategoryModal',
            modalClass: 'ViewHSECategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$hseCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _hseCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#HSECategoriesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					minTypeFilter: $('#MinTypeFilterId').val(),
					maxTypeFilter: $('#MaxTypeFilterId').val(),
					unitFilter: $('#UnitFilterId').val(),
					fonticonFilter: $('#FonticonFilterId').val(),
					isShowFilter: $('#IsShowFilterId').val()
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
                                    _viewHSECategoryModal.open({ id: data.record.hseCategory.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.hseCategory.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteHSECategory(data.record.hseCategory);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "hseCategory.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "hseCategory.type",
						 name: "type"   
					},
					{
						targets: 3,
						 data: "hseCategory.unit",
						 name: "unit"   
					},
					{
						targets: 4,
						 data: "hseCategory.fonticon",
						 name: "fonticon"   
					},
					{
						targets: 5,
						 data: "hseCategory.isShow",
						 name: "isShow"  ,
						render: function (isShow) {
							if (isShow) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					}
            ]
        });

        function getHSECategories() {
            dataTable.ajax.reload();
        }

        function deleteHSECategory(hseCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _hseCategoriesService.delete({
                            id: hseCategory.id
                        }).done(function () {
                            getHSECategories(true);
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

        $('#CreateNewHSECategoryButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _hseCategoriesService
                .getHSECategoriesToExcel({
				filter : $('#HSECategoriesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					minTypeFilter: $('#MinTypeFilterId').val(),
					maxTypeFilter: $('#MaxTypeFilterId').val(),
					unitFilter: $('#UnitFilterId').val(),
					fonticonFilter: $('#FonticonFilterId').val(),
					isShowFilter: $('#IsShowFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditHSECategoryModalSaved', function () {
            getHSECategories();
        });

		$('#GetHSECategoriesButton').click(function (e) {
            e.preventDefault();
            getHSECategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getHSECategories();
		  }
		});
    });
})();