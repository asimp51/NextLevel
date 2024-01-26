(function () {
    $(function () {

        var _$skillSetsTable = $('#SkillSetsTable');
        var _skillSetsService = abp.services.app.skillSets;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SkillSets.Create'),
            edit: abp.auth.hasPermission('Pages.SkillSets.Edit'),
            'delete': abp.auth.hasPermission('Pages.SkillSets.Delete')
        };

         var _createOrEditModal1 = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/SkillSets/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSets/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSkillSetModal'
                });
                   

		 var _viewSkillSetModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSets/ViewskillSetModal',
            modalClass: 'ViewSkillSetModal'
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

        var dataTable1 = _$skillSetsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
                        bFilter: false,

            listAction: {
                ajaxFunction: _skillSetsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SkillSetsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					minTargetFilter: $('#MinTargetFilterId').val(),
					maxTargetFilter: $('#MaxTargetFilterId').val(),
					minTrainToFilter: $('#MinTrainToFilterId').val(),
					maxTrainToFilter: $('#MaxTrainToFilterId').val()
                    };
                }
            },
            columnDefs: [
                
                {
                    //width: 120,
                    targets: 8,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
						{
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewSkillSetModal.open({ id: data.record.skillSet.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal1.open({ id: data.record.skillSet.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteSkillSet(data.record.skillSet);
                            }
                        }]
                    }
                },
					{
						targets: 0,
						 data: "skillSet.title",
						 name: "title"   
					},
					{
						targets: 1,
						 data: "skillSet.target",
						 name: "target"   
					},
					{
						targets: 2,
						 data: "skillSet.trainTo",
						 name: "trainTo"   
					},
                    {
						targets: 3,
						 data: "skillSet.title",
						 name: "title"   
					},
					{
						targets: 4,
						 data: "skillSet.target",
						 name: "target"   
					},
					{
						targets: 5,
						 data: "skillSet.trainTo",
						 name: "trainTo"   
					},
                    {
						targets: 6,
						 data: "skillSet.title",
						 name: "title"   
					},
					{
						targets: 7,
						 data: "skillSet.target",
						 name: "target"   
					},
					
            ]
        });

        function getSkillSets() {
            dataTable1.ajax.reload();
        }

        function deleteSkillSet(skillSet) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _skillSetsService.delete({
                            id: skillSet.id
                        }).done(function () {
                            getSkillSets(true);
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

        $('#CreateNewSkillSetButton').click(function () {
            _createOrEditModal1.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _skillSetsService
                .getSkillSetsToExcel({
				filter : $('#SkillSetsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					minTargetFilter: $('#MinTargetFilterId').val(),
					maxTargetFilter: $('#MaxTargetFilterId').val(),
					minTrainToFilter: $('#MinTrainToFilterId').val(),
					maxTrainToFilter: $('#MaxTrainToFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditSkillSetModalSaved', function () {
            getSkillSets();
        });

		$('#GetSkillSetsButton').click(function (e) {
            e.preventDefault();
            getSkillSets();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSkillSets();
		  }
		});
		
		///////////////////////////////////////////////////////////////////////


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
                        bFilter: false,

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
               //     width: 120,
                    targets: 2,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                         cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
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
						targets: 0,
						 data: "skillsetCategory.title",
						 name: "title"   
					},
					{
						targets: 1,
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
