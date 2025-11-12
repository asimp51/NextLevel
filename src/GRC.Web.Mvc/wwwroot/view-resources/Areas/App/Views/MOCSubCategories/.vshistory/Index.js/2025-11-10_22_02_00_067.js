ï»¿(function () {
    $(function () {

        var _$mocSubCategoriesTable = $('#MOCSubCategoriesTable');
        var _mocSubCategoriesService = abp.services.app.mocSubCategories;
		var _entityTypeFullName = 'GRC.MOC.MOCSubCategory';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.MOCSubCategories.Create'),
            edit: abp.auth.hasPermission('Pages.MOCSubCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.MOCSubCategories.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/MOCSubCategories/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/MOCSubCategories/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditMOCSubCategoryModal'
                });
                   


		        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
		        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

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

        var dataTable = _$mocSubCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _mocSubCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#MOCSubCategoriesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					mocCategoryTitleFilter: $('#MOCCategoryTitleFilterId').val()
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
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.mocSubCategory.id });                                
                            }
                        },
                        {
                            text: app.localize('History'),
                            iconStyle: 'fas fa-history mr-2',
                            visible: function () {
                                return entityHistoryIsEnabled();
                            },
                            action: function (data) {
                                _entityTypeHistoryModal.open({
                                    entityTypeFullName: _entityTypeFullName,
                                    entityId: data.record.mocSubCategory.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteMOCSubCategory(data.record.mocSubCategory);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "mocSubCategory.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "mocSubCategory.description",
						 name: "description"   
					},
					{
						targets: 4,
						 data: "mocCategoryTitle" ,
						 name: "mocCategoryFk.title" 
					}
            ]
        });

        function getMOCSubCategories() {
            dataTable.ajax.reload();
        }

        function deleteMOCSubCategory(mocSubCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _mocSubCategoriesService.delete({
                            id: mocSubCategory.id
                        }).done(function () {
                            getMOCSubCategories(true);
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

        $('#CreateNewMOCSubCategoryButton').click(function () {
            _createOrEditModal.open();
        });        

		

        abp.event.on('app.createOrEditMOCSubCategoryModalSaved', function () {
            getMOCSubCategories();
        });

		$('#GetMOCSubCategoriesButton').click(function (e) {
            e.preventDefault();
            getMOCSubCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getMOCSubCategories();
		  }
		});
		
		
		
    });
})();
