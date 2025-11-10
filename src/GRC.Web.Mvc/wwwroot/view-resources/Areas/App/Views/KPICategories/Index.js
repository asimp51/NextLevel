ï»¿(function () {
    $(function () {

        var _$kpiCategoriesTable = $('#KPICategoriesTable');
        var _kpiCategoriesService = abp.services.app.kpiCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.KPICategories.Create'),
            edit: abp.auth.hasPermission('Pages.KPICategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.KPICategories.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/KPICategories/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPICategories/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditKPICategoryModal'
                });
                   

		 var _viewKPICategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPICategories/ViewkpiCategoryModal',
            modalClass: 'ViewKPICategoryModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
        }

        var dataTable = _$kpiCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _kpiCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#KPICategoriesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewKPICategoryModal.open({ id: data.record.kpiCategory.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.kpiCategory.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteKPICategory(data.record.kpiCategory);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "kpiCategory.name",
						 name: "name"   
					},
					{
						targets: 3,
						 data: "kpiCategory.description",
						 name: "description"   
					}
            ]
        });

        function getKPICategories() {
            dataTable.ajax.reload();
        }

        function deleteKPICategory(kpiCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _kpiCategoriesService.delete({
                            id: kpiCategory.id
                        }).done(function () {
                            getKPICategories(true);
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

        $('#CreateNewKPICategoryButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _kpiCategoriesService
                .getKPICategoriesToExcel({
				filter : $('#KPICategoriesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditKPICategoryModalSaved', function () {
            getKPICategories();
        });

		$('#GetKPICategoriesButton').click(function (e) {
            e.preventDefault();
            getKPICategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getKPICategories();
		  }
		});
		
		
		
    });
})();
