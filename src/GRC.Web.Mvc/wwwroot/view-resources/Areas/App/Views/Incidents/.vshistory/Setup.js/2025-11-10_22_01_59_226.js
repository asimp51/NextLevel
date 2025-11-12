ï»¿(function () {
    $(function () {

        var _$injuryNaturesTable = $('#InjuryNaturesTable');
        var _injuryNaturesService = abp.services.app.injuryNatures;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InjuryNatures.Create'),
            edit: abp.auth.hasPermission('Pages.InjuryNatures.Edit'),
            'delete': abp.auth.hasPermission('Pages.InjuryNatures.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InjuryNatures/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InjuryNatures/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditInjuryNatureModal'
        });

        var _viewInjuryNatureModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InjuryNatures/ViewinjuryNatureModal',
            modalClass: 'ViewInjuryNatureModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$injuryNaturesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _injuryNaturesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#InjuryNaturesTableFilter').val(),
                        injuryNatureFilter: $('#InjuryNatureFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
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
                            //    action: function (data) {
                            //        _viewInjuryNatureModal.open({ id: data.record.injuryNature.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    return !data.record.injuryNature.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.injuryNature.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.injuryNature.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteInjuryNature(data.record.injuryNature);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "injuryNature.injuryNatureName",
                    name: "injuryNatureName"
                },
                //{
                //    targets: 2,
                //    data: "injuryNature.description",
                //    name: "description"
                //}
            ]
        });

        function getInjuryNatures() {
            dataTable.ajax.reload();
        }

        function deleteInjuryNature(injuryNature) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _injuryNaturesService.delete({
                            id: injuryNature.id
                        }).done(function () {
                            getInjuryNatures(true);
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

        $('#CreateNewInjuryNatureButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _injuryNaturesService
                .getInjuryNaturesToExcel({
                    filter: $('#InjuryNaturesTableFilter').val(),
                    injuryNatureFilter: $('#InjuryNatureFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInjuryNatureModalSaved', function () {
            getInjuryNatures();
        });

        $('#GetInjuryNaturesButton').click(function (e) {
            e.preventDefault();
            getInjuryNatures();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getInjuryNatures();
            }
        });


        /////////////////////////////////////////////////////////////////////////////////////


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

        var _createOrEditModal1 = new app.ModalManager({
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

        var dataTable1 = _$eventSubCategoriesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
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
                    /*width: 120,*/
                    targets: 2,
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
                            //    action: function (data) {
                            //        _viewEventSubCategoryModal.open({ id: data.record.eventSubCategory.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    return !data.record.eventSubCategory.isStatic && _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal1.open({ id: data.record.eventSubCategory.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.eventSubCategory.isStatic && _permissions.delete;
                                },

                                action: function (data) {
                                    deleteEventSubCategory(data.record.eventSubCategory);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "eventSubCategory.subCategory",
                    name: "subCategory"
                },
               
                {
                    targets: 1,
                    data: "eventSubCategory.eventId",
                    name: "eventId",
                    render: (data, type, row, meta) => {
                        var Event = {
                            1:
                            {
                                'title': 'Accident (unpleasant incident with human injury or loss of some kind)',
                                'class': 'badge-warning'
                            },
                            2:
                            {
                                'title': 'Near Miss (unpleasant incident with no human injury or loss',
                                'class': 'badge-success'
                            },
                            3:
                            {
                                'title': 'Observation / Dangerous situation',
                                'class': 'badge-warning'
                            },


                        };
                        if (typeof Event[data] === 'undefined') {
                            return data;
                        }
                        return '<span>' + Event[data].title + '</span>';


                    }

                },
            ]
        });

        function getEventSubCategories() {
            dataTable1.ajax.reload();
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
            _createOrEditModal1.open();
        });

        $('#ExportToExcelButton').click(function () {
            _eventSubCategoriesService
                .getEventSubCategoriesToExcel({
                    filter: $('#EventSubCategoriesTableFilter').val(),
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

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getEventSubCategories();
            }
        });


        //////////////////////////////////////////////////////////////////////////////////////////////////////////////


        var _$incidentClassificationsTable = $('#IncidentClassificationsTable');
        var _incidentClassificationsService = abp.services.app.incidentClassifications;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentClassifications.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentClassifications.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentClassifications.Delete')
        };

        var _createOrEditModal2 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentClassifications/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentClassifications/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentClassificationModal'
        });

        var _viewIncidentClassificationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentClassifications/ViewincidentClassificationModal',
            modalClass: 'ViewIncidentClassificationModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable2 = _$incidentClassificationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _incidentClassificationsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentClassificationsTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    /*width: 120,*/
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
                            //    action: function (data) {
                            //        _viewIncidentClassificationModal.open({ id: data.record.incidentClassification.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    return !data.record.incidentClassification.isStatic && _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal2.open({ id: data.record.incidentClassification.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.incidentClassification.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIncidentClassification(data.record.incidentClassification);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "incidentClassification.name",
                    name: "name"
                },
                //{
                //    targets: 2,
                //    data: "incidentClassification.description",
                //    name: "description"
                //}
            ]
        });

        function getIncidentClassifications() {
            dataTable2.ajax.reload();
        }

        function deleteIncidentClassification(incidentClassification) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentClassificationsService.delete({
                            id: incidentClassification.id
                        }).done(function () {
                            getIncidentClassifications(true);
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

        $('#CreateNewIncidentClassificationButton').click(function () {
            _createOrEditModal2.open();
        });

        $('#ExportToExcelButton').click(function () {
            _incidentClassificationsService
                .getIncidentClassificationsToExcel({
                    filter: $('#IncidentClassificationsTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentClassificationModalSaved', function () {
            getIncidentClassifications();
        });

        $('#GetIncidentClassificationsButton').click(function (e) {
            e.preventDefault();
            getIncidentClassifications();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncidentClassifications();
            }
        });


        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        var _$injuryClassificationsTable = $('#InjuryClassificationsTable');
        var _injuryClassificationsService = abp.services.app.injuryClassifications;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InjuryClassifications.Create'),
            edit: abp.auth.hasPermission('Pages.InjuryClassifications.Edit'),
            'delete': abp.auth.hasPermission('Pages.InjuryClassifications.Delete')
        };

        var _createOrEditModal3 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InjuryClassifications/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InjuryClassifications/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditInjuryClassificationModal'
        });

        var _viewInjuryClassificationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InjuryClassifications/ViewinjuryClassificationModal',
            modalClass: 'ViewInjuryClassificationModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable3 = _$injuryClassificationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _injuryClassificationsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#InjuryClassificationsTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    /* width: 120,*/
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
                            //    action: function (data) {
                            //        _viewInjuryClassificationModal.open({ id: data.record.injuryClassification.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    return !data.record.injuryClassification.isStatic && _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal3.open({ id: data.record.injuryClassification.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.injuryClassification.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteInjuryClassification(data.record.injuryClassification);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "injuryClassification.name",
                    name: "name"
                },
                //{
                //    targets: 2,
                //    data: "injuryClassification.description",
                //    name: "description"
                //}
            ]
        });

        function getInjuryClassifications() {
            dataTable3.ajax.reload();
        }

        function deleteInjuryClassification(injuryClassification) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _injuryClassificationsService.delete({
                            id: injuryClassification.id
                        }).done(function () {
                            getInjuryClassifications(true);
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

        $('#CreateNewInjuryClassificationButton').click(function () {
            _createOrEditModal3.open();
        });

        $('#ExportToExcelButton').click(function () {
            _injuryClassificationsService
                .getInjuryClassificationsToExcel({
                    filter: $('#InjuryClassificationsTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInjuryClassificationModalSaved', function () {
            getInjuryClassifications();
        });

        $('#GetInjuryClassificationsButton').click(function (e) {
            e.preventDefault();
            getInjuryClassifications();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getInjuryClassifications();
            }
        });



        //////////////////////////////////////////////////////////////////////////////////////////////



        var _$environmentConditionsTable = $('#EnvironmentConditionsTable');
        var _environmentConditionsService = abp.services.app.environmentConditions;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.EnvironmentConditions.Create'),
            edit: abp.auth.hasPermission('Pages.EnvironmentConditions.Edit'),
            'delete': abp.auth.hasPermission('Pages.EnvironmentConditions.Delete')
        };

        var _createOrEditModal4 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/EnvironmentConditions/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/EnvironmentConditions/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditEnvironmentConditionModal'
        });

        var _viewEnvironmentConditionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/EnvironmentConditions/ViewenvironmentConditionModal',
            modalClass: 'ViewEnvironmentConditionModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable4 = _$environmentConditionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _environmentConditionsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#EnvironmentConditionsTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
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
                            //    action: function (data) {
                            //        _viewEnvironmentConditionModal.open({ id: data.record.environmentCondition.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    return !data.record.environmentCondition.isStatic && _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal4.open({ id: data.record.environmentCondition.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.environmentCondition.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteEnvironmentCondition(data.record.environmentCondition);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "environmentCondition.name",
                    name: "name"
                },
                //{
                //    targets: 2,
                //    data: "environmentCondition.description",
                //    name: "description"
                //}
            ]
        });

        function getEnvironmentConditions() {
            dataTable4.ajax.reload();
        }

        function deleteEnvironmentCondition(environmentCondition) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _environmentConditionsService.delete({
                            id: environmentCondition.id
                        }).done(function () {
                            getEnvironmentConditions(true);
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

        $('#CreateNewEnvironmentConditionButton').click(function () {
            _createOrEditModal4.open();
        });

        $('#ExportToExcelButton').click(function () {
            _environmentConditionsService
                .getEnvironmentConditionsToExcel({
                    filter: $('#EnvironmentConditionsTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditEnvironmentConditionModalSaved', function () {
            getEnvironmentConditions();
        });

        $('#GetEnvironmentConditionsButton').click(function (e) {
            e.preventDefault();
            getEnvironmentConditions();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getEnvironmentConditions();
            }
        });



        //////////////////////////////////////////////////////////////////////////////////////////////////////////

        var _$bodyPartsTable = $('#BodyPartsTable');
        var _bodyPartsService = abp.services.app.bodyParts;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BodyParts.Create'),
            edit: abp.auth.hasPermission('Pages.BodyParts.Edit'),
            'delete': abp.auth.hasPermission('Pages.BodyParts.Delete')
        };

        var _createOrEditModal5 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BodyParts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BodyParts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBodyPartModal'
        });

        var _viewBodyPartModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BodyParts/ViewbodyPartModal',
            modalClass: 'ViewBodyPartModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable5 = _$bodyPartsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _bodyPartsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BodyPartsTableFilter').val(),
                        bodyNameFilter: $('#BodyNameFilterId').val()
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
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        _viewBodyPartModal.open({ id: data.record.bodyPart.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    return !data.record.bodyPart.isStatic && _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal5.open({ id: data.record.bodyPart.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.bodyPart.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBodyPart(data.record.bodyPart);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "bodyPart.bodyName",
                    name: "bodyName"
                }
            ]
        });

        function getBodyParts() {
            dataTable5.ajax.reload();
        }

        function deleteBodyPart(bodyPart) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bodyPartsService.delete({
                            id: bodyPart.id
                        }).done(function () {
                            getBodyParts(true);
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

        $('#CreateNewBodyPartButton').click(function () {
            _createOrEditModal5.open();
        });

        $('#ExportToExcelButton').click(function () {
            _bodyPartsService
                .getBodyPartsToExcel({
                    filter: $('#BodyPartsTableFilter').val(),
                    bodyNameFilter: $('#BodyNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditBodyPartModalSaved', function () {
            getBodyParts();
        });

        $('#GetBodyPartsButton').click(function (e) {
            e.preventDefault();
            getBodyParts();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBodyParts();
            }
        });



        ///////////////////////////////////////////////////////////////////////////////////////////////////////////

        var _$possibleCausesTable = $('#PossibleCausesTable');
        var _possibleCausesService = abp.services.app.possibleCauses;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.PossibleCauses.Create'),
            edit: abp.auth.hasPermission('Pages.PossibleCauses.Edit'),
            'delete': abp.auth.hasPermission('Pages.PossibleCauses.Delete')
        };

        var _createOrEditModal6 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/PossibleCauses/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/PossibleCauses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditPossibleCauseModal'
        });

        var _viewPossibleCauseModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/PossibleCauses/ViewpossibleCauseModal',
            modalClass: 'ViewPossibleCauseModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable6 = _$possibleCausesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _possibleCausesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#PossibleCausesTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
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
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        _viewPossibleCauseModal.open({ id: data.record.possibleCause.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return !data.record.possibleCause.isStatic && _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal6.open({ id: data.record.possibleCause.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return !data.record.possibleCause.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deletePossibleCause(data.record.possibleCause);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "possibleCause.name",
                    name: "name"
                },
                //{
                //    targets: 2,
                //    data: "possibleCause.description",
                //    name: "description"
                //}
            ]
        });

        function getPossibleCauses() {
            dataTable6.ajax.reload();
        }

        function deletePossibleCause(possibleCause) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _possibleCausesService.delete({
                            id: possibleCause.id
                        }).done(function () {
                            getPossibleCauses(true);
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

        $('#CreateNewPossibleCauseButton').click(function () {
            _createOrEditModal6.open();
        });

        $('#ExportToExcelButton').click(function () {
            _possibleCausesService
                .getPossibleCausesToExcel({
                    filter: $('#PossibleCausesTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditPossibleCauseModalSaved', function () {
            getPossibleCauses();
        });

        $('#GetPossibleCausesButton').click(function (e) {
            e.preventDefault();
            getPossibleCauses();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getPossibleCauses();
            }
        });

        /////////////////////////////////////////////////////////////////////////////////////////////////////////


        var _$incidentPreventionsTable = $('#IncidentPreventionsTable');
        var _incidentPreventionsService = abp.services.app.incidentPreventions;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentPreventions.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentPreventions.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentPreventions.Delete')
        };

        var _createOrEditModal7 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentPreventions/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentPreventions/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentPreventionModal'
        });

        var _viewIncidentPreventionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentPreventions/ViewincidentPreventionModal',
            modalClass: 'ViewIncidentPreventionModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable7 = _$incidentPreventionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _incidentPreventionsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentPreventionsTableFilter').val(),
                        nameFilter: $('#NameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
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
                            //    action: function (data) {
                            //        _viewIncidentPreventionModal.open({ id: data.record.incidentPrevention.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    return !data.record.incidentPrevention.isStatic && _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal7.open({ id: data.record.incidentPrevention.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.incidentPrevention.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIncidentPrevention(data.record.incidentPrevention);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "incidentPrevention.name",
                    name: "name"
                }
            ]
        });

        function getIncidentPreventions() {
            dataTable7.ajax.reload();
        }

        function deleteIncidentPrevention(incidentPrevention) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentPreventionsService.delete({
                            id: incidentPrevention.id
                        }).done(function () {
                            getIncidentPreventions(true);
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

        $('#CreateNewIncidentPreventionButton').click(function () {
            _createOrEditModal7.open();
        });

        $('#ExportToExcelButton').click(function () {
            _incidentPreventionsService
                .getIncidentPreventionsToExcel({
                    filter: $('#IncidentPreventionsTableFilter').val(),
                    nameFilter: $('#NameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentPreventionModalSaved', function () {
            getIncidentPreventions();
        });

        $('#GetIncidentPreventionsButton').click(function (e) {
            e.preventDefault();
            getIncidentPreventions();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncidentPreventions();
            }
        });


        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////

        var _$incidentTreatmentsTable = $('#IncidentTreatmentsTable');
        var _incidentTreatmentsService = abp.services.app.incidentTreatments;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentTreatments.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentTreatments.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentTreatments.Delete')
        };

        var _createOrEditModal8 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentTreatments/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentTreatments/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentTreatmentModal'
        });

        var _viewIncidentTreatmentModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentTreatments/ViewincidentTreatmentModal',
            modalClass: 'ViewIncidentTreatmentModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable8 = _$incidentTreatmentsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _incidentTreatmentsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentTreatmentsTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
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
                            //    action: function (data) {
                            //        _viewIncidentTreatmentModal.open({ id: data.record.incidentTreatment.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    return !data.record.incidentTreatment.isStatic && _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal8.open({ id: data.record.incidentTreatment.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.incidentTreatment.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIncidentTreatment(data.record.incidentTreatment);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "incidentTreatment.name",
                    name: "name"
                },
                //{
                //    targets: 2,
                //    data: "incidentTreatment.description",
                //    name: "description"
                //}
            ]
        });

        function getIncidentTreatments() {
            dataTable8.ajax.reload();
        }

        function deleteIncidentTreatment(incidentTreatment) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentTreatmentsService.delete({
                            id: incidentTreatment.id
                        }).done(function () {
                            getIncidentTreatments(true);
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

        $('#CreateNewIncidentTreatmentButton').click(function () {
            _createOrEditModal8.open();
        });

        $('#ExportToExcelButton').click(function () {
            _incidentTreatmentsService
                .getIncidentTreatmentsToExcel({
                    filter: $('#IncidentTreatmentsTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentTreatmentModalSaved', function () {
            getIncidentTreatments();
        });

        $('#GetIncidentTreatmentsButton').click(function (e) {
            e.preventDefault();
            getIncidentTreatments();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncidentTreatments();
            }
        });

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //var _$injuryNaturesTable = $('#InjuryNaturesTable');
        //var _injuryNaturesService = abp.services.app.injuryNatures;

        //$('.date-picker').datetimepicker({
        //    locale: abp.localization.currentLanguage.name,
        //    format: 'L'
        //});

        //var _permissions = {
        //    create: abp.auth.hasPermission('Pages.InjuryNatures.Create'),
        //    edit: abp.auth.hasPermission('Pages.InjuryNatures.Edit'),
        //    'delete': abp.auth.hasPermission('Pages.InjuryNatures.Delete')
        //};

        //var _createOrEditModal9 = new app.ModalManager({
        //    viewUrl: abp.appPath + 'App/InjuryNatures/CreateOrEditModal',
        //    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InjuryNatures/_CreateOrEditModal.js',
        //    modalClass: 'CreateOrEditInjuryNatureModal'
        //});

        //var _viewInjuryNatureModal = new app.ModalManager({
        //    viewUrl: abp.appPath + 'App/InjuryNatures/ViewinjuryNatureModal',
        //    modalClass: 'ViewInjuryNatureModal'
        //});




        //var getDateFilter = function (element) {
        //    if (element.data("DateTimePicker").date() == null) {
        //        return null;
        //    }
        //    return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        //}

        //var dataTable9 = _$injuryNaturesTable.DataTable({
        //    paging: true,
        //    serverSide: true,
        //    processing: true,
        //    listAction: {
        //        ajaxFunction: _injuryNaturesService.getAll,
        //        inputFilter: function () {
        //            return {
        //                filter: $('#InjuryNaturesTableFilter').val(),
        //                injuryNatureFilter: $('#InjuryNatureFilterId').val(),
        //                descriptionFilter: $('#DescriptionFilterId').val()
        //            };
        //        }
        //    },
        //    columnDefs: [
        //        {
        //            width: 120,
        //            targets: 0,
        //            data: null,
        //            orderable: false,
        //            autoWidth: false,
        //            defaultContent: '',
        //            rowAction: {
        //                cssClass: 'btn btn-brand dropdown-toggle',
        //                text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
        //                items: [
        //                    {
        //                        text: app.localize('View'),
        //                        action: function (data) {
        //                            _viewInjuryNatureModal.open({ id: data.record.injuryNature.id });
        //                        }
        //                    },
        //                    {
        //                        text: app.localize('Edit'),
        //                        visible: function () {
        //                            return _permissions.edit;
        //                        },
        //                        action: function (data) {
        //                            _createOrEditModal9.open({ id: data.record.injuryNature.id });
        //                        }
        //                    },
        //                    {
        //                        text: app.localize('Delete'),
        //                        visible: function () {
        //                            return _permissions.delete;
        //                        },
        //                        action: function (data) {
        //                            deleteInjuryNature(data.record.injuryNature);
        //                        }
        //                    }]
        //            }
        //        },
        //        {
        //            targets: 1,
        //            data: "injuryNature.injuryNatureName",
        //            name: "injuryNatureName"
        //        },
        //        {
        //            targets: 2,
        //            data: "injuryNature.description",
        //            name: "description"
        //        }
        //    ]
        //});

        //function getInjuryNatures() {
        //    dataTable9.ajax.reload();
        //}

        //function deleteInjuryNature(injuryNature) {
        //    abp.message.confirm(
        //        '',
        //        app.localize('AreYouSure'),
        //        function (isConfirmed) {
        //            if (isConfirmed) {
        //                _injuryNaturesService.delete({
        //                    id: injuryNature.id
        //                }).done(function () {
        //                    getInjuryNatures(true);
        //                    abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                });
        //            }
        //        }
        //    );
        //}

        //$('#ShowAdvancedFiltersSpan').click(function () {
        //    $('#ShowAdvancedFiltersSpan').hide();
        //    $('#HideAdvancedFiltersSpan').show();
        //    $('#AdvacedAuditFiltersArea').slideDown();
        //});

        //$('#HideAdvancedFiltersSpan').click(function () {
        //    $('#HideAdvancedFiltersSpan').hide();
        //    $('#ShowAdvancedFiltersSpan').show();
        //    $('#AdvacedAuditFiltersArea').slideUp();
        //});

        //$('#CreateNewInjuryNatureButton').click(function () {
        //    _createOrEditModal9.open();
        //});

        //$('#ExportToExcelButton').click(function () {
        //    _injuryNaturesService
        //        .getInjuryNaturesToExcel({
        //            filter: $('#InjuryNaturesTableFilter').val(),
        //            injuryNatureFilter: $('#InjuryNatureFilterId').val(),
        //            descriptionFilter: $('#DescriptionFilterId').val()
        //        })
        //        .done(function (result) {
        //            app.downloadTempFile(result);
        //        });
        //});

        //abp.event.on('app.createOrEditInjuryNatureModalSaved', function () {
        //    getInjuryNatures();
        //});

        //$('#GetInjuryNaturesButton').click(function (e) {
        //    e.preventDefault();
        //    getInjuryNatures();
        //});

        //$(document).keypress(function (e) {
        //    if (e.which === 13) {
        //        getInjuryNatures();
        //    }
        //});

        ///////////////////////////////////////////////////////////////////////////////////////////////////

        var _$incidentUnsafeConditionsTable = $('#IncidentUnsafeConditionsTable');
        var _incidentUnsafeConditionsService = abp.services.app.incidentUnsafeConditions;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentUnsafeConditions.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentUnsafeConditions.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentUnsafeConditions.Delete')
        };

        var _createOrEditModal10 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafeConditions/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentUnsafeConditions/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentUnsafeConditionModal'
        });

        var _viewIncidentUnsafeConditionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafeConditions/ViewincidentUnsafeConditionModal',
            modalClass: 'ViewIncidentUnsafeConditionModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable10 = _$incidentUnsafeConditionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _incidentUnsafeConditionsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentUnsafeConditionsTableFilter').val(),
                        nameFilter: $('#NameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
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
                            //    action: function (data) {
                            //        _viewIncidentUnsafeConditionModal.open({ id: data.record.incidentUnsafeCondition.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    return !data.record.incidentUnsafeCondition.isStatic && _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal10.open({ id: data.record.incidentUnsafeCondition.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.incidentUnsafeCondition.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIncidentUnsafeCondition(data.record.incidentUnsafeCondition);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "incidentUnsafeCondition.name",
                    name: "name"
                }
            ]
        });

        function getIncidentUnsafeConditions() {
            dataTable10.ajax.reload();
        }

        function deleteIncidentUnsafeCondition(incidentUnsafeCondition) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentUnsafeConditionsService.delete({
                            id: incidentUnsafeCondition.id
                        }).done(function () {
                            getIncidentUnsafeConditions(true);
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

        $('#CreateNewIncidentUnsafeConditionButton').click(function () {
            _createOrEditModal10.open();
        });

        $('#ExportToExcelButton').click(function () {
            _incidentUnsafeConditionsService
                .getIncidentUnsafeConditionsToExcel({
                    filter: $('#IncidentUnsafeConditionsTableFilter').val(),
                    nameFilter: $('#NameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentUnsafeConditionModalSaved', function () {
            getIncidentUnsafeConditions();
        });

        $('#GetIncidentUnsafeConditionsButton').click(function (e) {
            e.preventDefault();
            getIncidentUnsafeConditions();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncidentUnsafeConditions();
            }
        });

        /////////////////////////////////////////////////////////////////////////////////////////////////////

        var _$incidentUnsafePeoplesTable = $('#IncidentUnsafePeoplesTable');
        var _incidentUnsafePeoplesService = abp.services.app.incidentUnsafePeoples;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentUnsafePeoples.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentUnsafePeoples.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentUnsafePeoples.Delete')
        };

        var _createOrEditModal11 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafePeoples/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentUnsafePeoples/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentUnsafePeopleModal'
        });

        var _viewIncidentUnsafePeopleModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafePeoples/ViewincidentUnsafePeopleModal',
            modalClass: 'ViewIncidentUnsafePeopleModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable11 = _$incidentUnsafePeoplesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _incidentUnsafePeoplesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentUnsafePeoplesTableFilter').val(),
                        nameFilter: $('#NameFilterId').val()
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
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        _viewIncidentUnsafePeopleModal.open({ id: data.record.incidentUnsafePeople.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    return !data.record.incidentUnsafePeople.isStatic && _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal11.open({ id: data.record.incidentUnsafePeople.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.incidentUnsafePeople.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIncidentUnsafePeople(data.record.incidentUnsafePeople);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "incidentUnsafePeople.name",
                    name: "name"
                }
            ]
        });

        function getIncidentUnsafePeoples() {
            dataTable11.ajax.reload();
        }

        function deleteIncidentUnsafePeople(incidentUnsafePeople) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentUnsafePeoplesService.delete({
                            id: incidentUnsafePeople.id
                        }).done(function () {
                            getIncidentUnsafePeoples(true);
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

        $('#CreateNewIncidentUnsafePeopleButton').click(function () {
            _createOrEditModal11.open();
        });

        $('#ExportToExcelButton').click(function () {
            _incidentUnsafePeoplesService
                .getIncidentUnsafePeoplesToExcel({
                    filter: $('#IncidentUnsafePeoplesTableFilter').val(),
                    nameFilter: $('#NameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentUnsafePeopleModalSaved', function () {
            getIncidentUnsafePeoples();
        });

        $('#GetIncidentUnsafePeoplesButton').click(function (e) {
            e.preventDefault();
            getIncidentUnsafePeoples();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncidentUnsafePeoples();
            }
        });

    });
})();
