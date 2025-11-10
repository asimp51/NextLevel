ï»¿(function () {
    $(function () {

        var _$skillsetCategoriesTable = $('#SkillsetCategoriesTable');
        var _skillsetCategoriesService = abp.services.app.skillsetCategories;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SkillsetCategories.Create'),
            edit: abp.auth.hasPermission('Pages.SkillsetCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.SkillsetCategories.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/SkillsetCategories/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillsetCategories/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSkillsetCategoryModal'
                });
                   

		 var _viewSkillsetCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillsetCategories/ViewskillsetCategoryModal',
            modalClass: 'ViewSkillsetCategoryModal'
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

        var dataTable = _$skillsetCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _skillsetCategoriesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SkillsetCategoriesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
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
                                    _viewSkillsetCategoryModal.open({ id: data.record.skillsetCategory.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.skillsetCategory.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteSkillsetCategory(data.record.skillsetCategory);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "skillsetCategory.title",
						 name: "title"   
					},
					{
						targets: 3,
						 data: "skillsetCategory.description",
						 name: "description"   
					}
            ]
        });

        function getSkillsetCategories() {
            dataTable.ajax.reload();
        }

        function deleteSkillsetCategory(skillsetCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _skillsetCategoriesService.delete({
                            id: skillsetCategory.id
                        }).done(function () {
                            getSkillsetCategories(true);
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

        $('#CreateNewSkillsetCategoryButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _skillsetCategoriesService
                .getSkillsetCategoriesToExcel({
				filter : $('#SkillsetCategoriesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditSkillsetCategoryModalSaved', function () {
            getSkillsetCategories();
        });

		$('#GetSkillsetCategoriesButton').click(function (e) {
            e.preventDefault();
            getSkillsetCategories();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSkillsetCategories();
		  }
		});
		
		
		
    });
})();
