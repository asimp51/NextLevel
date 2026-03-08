(function () {
    $(function () {

        ////////////////////////////////// Sales Areas //////////////////////////////////////////
        var _$salesAreasTable = $('#SalesAreasTable');
        var _salesAreasService = abp.services.app.salesAreas;

        var _salesAreasPermissions = {
            create: abp.auth.hasPermission('Pages.SalesAreas.Create'),
            edit: abp.auth.hasPermission('Pages.SalesAreas.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesAreas.Delete')
        };

        var _createOrEditSalesAreaModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesAreas/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesAreas/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesAreaModal'
        });

        var dataTableAreas = _$salesAreasTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _salesAreasService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#SalesAreasTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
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
                                visible: function () {
                                    return _salesAreasPermissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditSalesAreaModal.open({ id: data.record.salesArea.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _salesAreasPermissions.delete;
                                },
                                action: function (data) {
                                    deleteSalesArea(data.record.salesArea);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "salesArea.name",
                    name: "name"
                },
                {
                    targets: 1,
                    data: "countryName",
                    name: "countryName",
                    defaultContent: ''
                }
            ]
        });

        function getSalesAreas() {
            dataTableAreas.ajax.reload();
        }

        function deleteSalesArea(salesArea) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesAreasService.delete({
                            id: salesArea.id
                        }).done(function () {
                            getSalesAreas(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#CreateNewSalesAreaButton').click(function () {
            _createOrEditSalesAreaModal.open();
        });

        abp.event.on('app.createOrEditSalesAreaModalSaved', function () {
            getSalesAreas();
        });

        ////////////////////////////////// Sales Services //////////////////////////////////////////
        var _$salesServicesTable = $('#SalesServicesTable');
        var _salesServicesService = abp.services.app.salesServices;

        var _salesServicesPermissions = {
            create: abp.auth.hasPermission('Pages.SalesServices.Create'),
            edit: abp.auth.hasPermission('Pages.SalesServices.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesServices.Delete')
        };

        var _createOrEditSalesServiceModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesServices/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesServices/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesServiceModal'
        });

        var dataTableServices = _$salesServicesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _salesServicesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#SalesServicesTableFilter').val(),
                        nameFilter: $('#ServiceNameFilterId').val(),
                        categoryFilter: $('#ServiceCategoryFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    targets: 3,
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
                                visible: function () {
                                    return _salesServicesPermissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditSalesServiceModal.open({ id: data.record.salesService.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _salesServicesPermissions.delete;
                                },
                                action: function (data) {
                                    deleteSalesService(data.record.salesService);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "salesService.name",
                    name: "name"
                },
                {
                    targets: 1,
                    data: "salesService.description",
                    name: "description"
                },
                {
                    targets: 2,
                    data: "salesService.category",
                    name: "category"
                }
            ]
        });

        function getSalesServices() {
            dataTableServices.ajax.reload();
        }

        function deleteSalesService(salesService) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesServicesService.delete({
                            id: salesService.id
                        }).done(function () {
                            getSalesServices(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#CreateNewSalesServiceButton').click(function () {
            _createOrEditSalesServiceModal.open();
        });

        abp.event.on('app.createOrEditSalesServiceModalSaved', function () {
            getSalesServices();
        });

        ////////////////////////////////// Sales Company Types //////////////////////////////////////////
        var _$salesCompanyTypesTable = $('#SalesCompanyTypesTable');
        var _salesCompanyTypesService = abp.services.app.salesCompanyTypes;

        var _salesCompanyTypesPermissions = {
            create: abp.auth.hasPermission('Pages.SalesCompanyTypes.Create'),
            edit: abp.auth.hasPermission('Pages.SalesCompanyTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesCompanyTypes.Delete')
        };

        var _createOrEditSalesCompanyTypeModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesCompanyTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesCompanyTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesCompanyTypeModal'
        });

        var dataTableCompanyTypes = _$salesCompanyTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _salesCompanyTypesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#SalesCompanyTypesTableFilter').val(),
                        nameFilter: $('#CompanyTypeNameFilterId').val(),
                        descriptionFilter: $('#CompanyTypeDescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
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
                                visible: function () {
                                    return _salesCompanyTypesPermissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditSalesCompanyTypeModal.open({ id: data.record.salesCompanyType.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _salesCompanyTypesPermissions.delete;
                                },
                                action: function (data) {
                                    deleteSalesCompanyType(data.record.salesCompanyType);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "salesCompanyType.name",
                    name: "name"
                },
                {
                    targets: 1,
                    data: "salesCompanyType.description",
                    name: "description"
                }
            ]
        });

        function getSalesCompanyTypes() {
            dataTableCompanyTypes.ajax.reload();
        }

        function deleteSalesCompanyType(salesCompanyType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesCompanyTypesService.delete({
                            id: salesCompanyType.id
                        }).done(function () {
                            getSalesCompanyTypes(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#CreateNewSalesCompanyTypeButton').click(function () {
            _createOrEditSalesCompanyTypeModal.open();
        });

        abp.event.on('app.createOrEditSalesCompanyTypeModalSaved', function () {
            getSalesCompanyTypes();
        });

        // Tab switching handlers
        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href");
            
            // Refresh the appropriate table when tab is shown
            if (target === '#sales_areas_tab') {
                getSalesAreas();
            } else if (target === '#sales_services_tab') {
                getSalesServices();
            } else if (target === '#sales_company_types_tab') {
                getSalesCompanyTypes();
            }
        });
    });
})();