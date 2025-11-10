ï»¿(function () {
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
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.typeOfChange.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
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
    });
})();
