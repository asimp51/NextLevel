(function () {
    $(function () {

        var _$typeOfChangesTable = $('#TypeOfChangesTable');
        var _typeOfChangesService = abp.services.app.typeOfChanges;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TypeOfChanges.Create'),
            edit: abp.auth.hasPermission('Pages.TypeOfChanges.Edit'),
            'delete': abp.auth.hasPermission('Pages.TypeOfChanges.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TypeOfChanges/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TypeOfChanges/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTypeOfChangeModal'
        });


        var _viewTypeOfChangeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TypeOfChanges/ViewtypeOfChangeModal',
            modalClass: 'ViewTypeOfChangeModal'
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

        var dataTable = _$typeOfChangesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _typeOfChangesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#TypeOfChangesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    //  width: 120,
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    iconStyle: 'far fa-eye mr-2',
                            //    action: function (data) {
                            //        _viewTypeOfChangeModal.open({ id: data.record.typeOfChange.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function (data) {
                                    return _permissions.edit && !data.record.typeOfChange.isStatic;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.typeOfChange.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function (data) {
                                    return _permissions.delete && !data.record.typeOfChange.isStatic;
                                },
                                action: function (data) {
                                    deleteTypeOfChange(data.record.typeOfChange);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "typeOfChange.title",
                    name: "title"
                },
                //{
                //    targets: 3,
                //    data: "typeOfChange.description",
                //    name: "description"
                //}
            ]
        });

        function getTypeOfChanges() {
            dataTable.ajax.reload();
        }

        function deleteTypeOfChange(typeOfChange) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _typeOfChangesService.delete({
                            id: typeOfChange.id
                        }).done(function () {
                            getTypeOfChanges(true);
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

        $('#CreateNewTypeOfChangeButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _typeOfChangesService
                .getTypeOfChangesToExcel({
                    filter: $('#TypeOfChangesTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTypeOfChangeModalSaved', function () {
            getTypeOfChanges();
        });

        $('#GetTypeOfChangesButton').click(function (e) {
            e.preventDefault();
            getTypeOfChanges();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getTypeOfChanges();
            }
        });




        ///////////////////////////////////////////////////////// Document Type//////////////////////////////////////



        var _$riskCategoriesTable = $('#RiskCategoriesTable');
        var _riskCategoriesService = abp.services.app.riskCategories;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskCategories.Create'),
            edit: abp.auth.hasPermission('Pages.RiskCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskCategories.Delete')
        };

        var _createOrEditModal1 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskCategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskCategoryModal'
        });


        var _viewRiskCategoryModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskCategories/ViewriskCategoryModal',
            modalClass: 'ViewRiskCategoryModal'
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

        var dataTable1 = _$riskCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _riskCategoriesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#RiskCategoriesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    // width: 120,
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    iconStyle: 'far fa-eye mr-2',
                            //    action: function (data) {
                            //        _viewRiskCategoryModal.open({ id: data.record.riskCategory.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal1.open({ id: data.record.riskCategory.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteRiskCategory(data.record.riskCategory);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "riskCategory.title",
                    name: "title"
                },
                //{
                //    targets: 3,
                //    data: "riskCategory.description",
                //    name: "description"
                //}
            ]
        });

        function getRiskCategories() {
            dataTable1.ajax.reload();
        }

        function deleteRiskCategory(riskCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskCategoriesService.delete({
                            id: riskCategory.id
                        }).done(function () {
                            getRiskCategories(true);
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

        $('#CreateNewRiskCategoryButton').click(function () {
            _createOrEditModal1.open();
        });

        $('#ExportToExcelButton').click(function () {
            _riskCategoriesService
                .getRiskCategoriesToExcel({
                    filter: $('#RiskCategoriesTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskCategoryModalSaved', function () {
            getRiskCategories();
        });

        $('#GetRiskCategoriesButton').click(function (e) {
            e.preventDefault();
            getRiskCategories();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRiskCategories();
            }
        });

        /////////////////////////////////////////////////////////Category //////////////////////////////////////

        var _$mocCategoriesTable = $('#MOCCategoriesTable');
        var _mocCategoriesService = abp.services.app.mOCCategories;
        var _entityTypeFullName = 'GRC.MOC.MOCCategory';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.MOCCategories.Create'),
            edit: abp.auth.hasPermission('Pages.MOCCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.MOCCategories.Delete')
        };

        var _createOrEditModal3 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/MOCCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/MOCCategories/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditMOCCategoryModal'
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

        var dataTable3 = _$mocCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _mocCategoriesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#MOCCategoriesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    //   width: 120,
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal3.open({ id: data.record.mocCategory.id });
                                }
                            },
                            //{
                            //    text: app.localize('History'),
                            //    iconStyle: 'fas fa-history mr-2',
                            //    visible: function () {
                            //        return entityHistoryIsEnabled();
                            //    },
                            //    action: function (data) {
                            //        _entityTypeHistoryModal.open({
                            //            entityTypeFullName: _entityTypeFullName,
                            //            entityId: data.record.mocCategory.id
                            //        });
                            //    }
                            //},
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteMOCCategory(data.record.mocCategory);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "mocCategory.title",
                    name: "title"
                },
                //{
                //    targets: 3,
                //    data: "mocCategory.description",
                //    name: "description"
                //}
            ]
        });

        function getMOCCategories() {
            dataTable3.ajax.reload();
        }

        function deleteMOCCategory(mocCategory) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _mocCategoriesService.delete({
                            id: mocCategory.id
                        }).done(function () {
                            getMOCCategories(true);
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

        $('#CreateNewMOCCategoryButton').click(function () {
            _createOrEditModal3.open();
        });



        abp.event.on('app.createOrEditMOCCategoryModalSaved', function () {
            getMOCCategories();
        });

        $('#GetMOCCategoriesButton').click(function (e) {
            e.preventDefault();
            getMOCCategories();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getMOCCategories();
            }
        });

        /////////////////////////////////////////////////////////Sub Category //////////////////////////////////////


        var _$mocSubCategoriesTable = $('#MOCSubCategoriesTable');
        var _mocSubCategoriesService = abp.services.app.mOCSubCategories;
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

        var _createOrEditModal4 = new app.ModalManager({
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

        var dataTable4 = _$mocSubCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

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
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    //    width: 120,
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
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal4.open({ id: data.record.mocSubCategory.id });
                                }
                            },
                            //{
                            //    text: app.localize('History'),
                            //    iconStyle: 'fas fa-history mr-2',
                            //    visible: function () {
                            //        return entityHistoryIsEnabled();
                            //    },
                            //    action: function (data) {
                            //        _entityTypeHistoryModal.open({
                            //            entityTypeFullName: _entityTypeFullName,
                            //            entityId: data.record.mocSubCategory.id
                            //        });
                            //    }
                            //},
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
                    targets: 0,
                    data: "mocSubCategory.title",
                    name: "title"
                },
                //{
                //    targets: 3,
                //    data: "mocSubCategory.description",
                //    name: "description"
                //},
                {
                    targets: 1,
                    data: "mocCategoryTitle",
                    name: "mocCategoryFk.title"
                }
            ]
        });

        function getMOCSubCategories() {
            dataTable4.ajax.reload();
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
            _createOrEditModal4.open();
        });



        abp.event.on('app.createOrEditMOCSubCategoryModalSaved', function () {
            getMOCSubCategories();
        });

        $('#GetMOCSubCategoriesButton').click(function (e) {
            e.preventDefault();
            getMOCSubCategories();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getMOCSubCategories();
            }
        });



    });
})();
