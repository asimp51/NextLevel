(function () {
    $(function () {

        var _salesCompaniesService = abp.services.app.salesCompanies;
        var _salesAreasService = abp.services.app.salesAreas;
        var _salesCompanyTypesService = abp.services.app.salesCompanyTypes;
        var _$salesCompaniesTable = $("#SalesCompaniesTable");
        var _$salesCompaniesTableFilter = $('#SalesCompaniesTableFilter');
        var _$areaFilter = $('#AreaFilter');
        var _$companyTypeFilter = $('#CompanyTypeFilter');
        var _$interestLevelFilter = $('#InterestLevelFilter');
        var _$statusFilter = $('#StatusFilter');
        var _$minEmployeesFilter = $('#MinEmployeesFilter');
        var _$maxEmployeesFilter = $('#MaxEmployeesFilter');
        var _$minLastVisitDateFilter = $('#MinLastVisitDateFilter');
        var _$maxLastVisitDateFilter = $('#MaxLastVisitDateFilter');

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesVisitManager.SalesCompanies.Create'),
            edit: abp.auth.hasPermission('Pages.SalesVisitManager.SalesCompanies.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesVisitManager.SalesCompanies.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/SalesVisitManager/SalesCompanies/CreateOrEditModal",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/SalesVisitManager/SalesCompanies/_CreateOrEditModal.js",
            modalClass: "CreateOrEditSalesCompanyModal"
        });

        // Initialize date pickers
        _$minLastVisitDateFilter.datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd'
        });

        _$maxLastVisitDateFilter.datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd'
        });

        // Load filter data
        function loadFilterData() {
            // Load areas
            _salesAreasService.getSalesAreasLookup()
                .done(function (result) {
                    _$areaFilter.empty();
                    _$areaFilter.append('<option value="">@L("AllAreas")</option>');
                    
                    result.items.forEach(function (area) {
                        _$areaFilter.append('<option value="' + area.id + '">' + area.name + '</option>');
                    });
                });

            // Load company types
            _salesCompanyTypesService.getSalesCompanyTypesLookup()
                .done(function (result) {
                    _$companyTypeFilter.empty();
                    _$companyTypeFilter.append('<option value="">@L("AllTypes")</option>');
                    
                    result.items.forEach(function (type) {
                        _$companyTypeFilter.append('<option value="' + type.id + '">' + type.name + '</option>');
                    });
                });
        }

        var getFilter = function () {
            return {
                filter: _$salesCompaniesTableFilter.val(),
                areaId: _$areaFilter.val() ? parseInt(_$areaFilter.val()) : null,
                companyTypeId: _$companyTypeFilter.val() ? parseInt(_$companyTypeFilter.val()) : null,
                interestLevelRange: _$interestLevelFilter.val(),
                status: _$statusFilter.val(),
                minEmployees: _$minEmployeesFilter.val() ? parseInt(_$minEmployeesFilter.val()) : null,
                maxEmployees: _$maxEmployeesFilter.val() ? parseInt(_$maxEmployeesFilter.val()) : null,
                minLastVisitDate: _$minLastVisitDateFilter.val() ? new Date(_$minLastVisitDateFilter.val()) : null,
                maxLastVisitDate: _$maxLastVisitDateFilter.val() ? new Date(_$maxLastVisitDateFilter.val()) : null
            };
        };

        var dataTable = _$salesCompaniesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesCompaniesService.getSalesCompanies,
                inputFilter: function () {
                    return getFilter();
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
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteSalesCompany(data.record);
                                }
                            }
                        ]
                    }
                },
                {
                    targets: 2,
                    data: "name"
                },
                {
                    targets: 3,
                    data: "contactPerson"
                },
                {
                    targets: 4,
                    data: "phone"
                },
                {
                    targets: 5,
                    data: "email"
                },
                {
                    targets: 6,
                    data: "areaName"
                },
                {
                    targets: 7,
                    data: "companyTypeName"
                },
                {
                    targets: 8,
                    data: "interestLevel",
                    render: function (interestLevel) {
                        var badgeClass = 'badge-secondary';
                        var text = interestLevel + '%';
                        
                        if (interestLevel >= 80) {
                            badgeClass = 'badge-success';
                            text = 'High (' + interestLevel + '%)';
                        } else if (interestLevel >= 60) {
                            badgeClass = 'badge-info';
                            text = 'Medium (' + interestLevel + '%)';
                        } else if (interestLevel >= 40) {
                            badgeClass = 'badge-warning';
                            text = 'Low (' + interestLevel + '%)';
                        } else {
                            badgeClass = 'badge-danger';
                            text = 'Very Low (' + interestLevel + '%)';
                        }
                        
                        return '<span class="badge ' + badgeClass + '">' + text + '</span>';
                    }
                },
                {
                    targets: 9,
                    data: "lastVisitDate",
                    render: function (lastVisitDate) {
                        return lastVisitDate ? moment(lastVisitDate).format('YYYY-MM-DD') : '<span class="text-muted">Never</span>';
                    }
                },
                {
                    targets: 10,
                    data: "status",
                    render: function (status) {
                        if (status === 'Active') {
                            return '<span class="badge badge-success">@L("Active")</span>';
                        } else {
                            return '<span class="badge badge-danger">@L("Inactive")</span>';
                        }
                    }
                }
            ]
        });

        function getSalesCompanies() {
            dataTable.ajax.reload();
        }

        function deleteSalesCompany(salesCompany) {
            abp.message.confirm(
                app.localize("SalesCompanyDeleteWarningMessage", salesCompany.name),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesCompaniesService.deleteSalesCompany({
                            id: salesCompany.id
                        }).done(function () {
                            getSalesCompanies();
                            abp.notify.success(app.localize("SuccessfullyDeleted"));
                        });
                    }
                }
            );
        }

        function exportToExcel() {
            var filter = getFilter();
            _salesCompaniesService.getSalesCompaniesToExcel(filter)
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        }

        // Event handlers
        $('#CreateNewSalesCompanyButton').click(function () {
            _createOrEditModal.open();
        });

        $('#GetSalesCompaniesButton').click(function (e) {
            e.preventDefault();
            getSalesCompanies();
        });

        $('#ExportToExcelButton').click(function () {
            exportToExcel();
        });

        // Filter change handlers
        _$areaFilter.change(function () {
            getSalesCompanies();
        });

        _$companyTypeFilter.change(function () {
            getSalesCompanies();
        });

        _$interestLevelFilter.change(function () {
            getSalesCompanies();
        });

        _$statusFilter.change(function () {
            getSalesCompanies();
        });

        _$minEmployeesFilter.change(function () {
            getSalesCompanies();
        });

        _$maxEmployeesFilter.change(function () {
            getSalesCompanies();
        });

        _$minLastVisitDateFilter.change(function () {
            getSalesCompanies();
        });

        _$maxLastVisitDateFilter.change(function () {
            getSalesCompanies();
        });

        // Advanced filters toggle
        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#AdvancedFiltersArea').slideDown();
            $(this).hide();
            $('#HideAdvancedFiltersSpan').show();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#AdvancedFiltersArea').slideUp();
            $(this).hide();
            $('#ShowAdvancedFiltersSpan').show();
        });

        // Modal events
        abp.event.on("app.createOrEditSalesCompanyModalSaved", function () {
            getSalesCompanies();
        });

        // Initialize
        loadFilterData();
        _$salesCompaniesTableFilter.focus();
    });
})();