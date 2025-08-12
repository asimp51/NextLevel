(function () {
    $(function () {

        var _salesVisitsService = abp.services.app.salesVisits;
        var _salesCompaniesService = abp.services.app.salesCompanies;
        var _salesUsersService = abp.services.app.salesUsers;
        var _$salesVisitsTable = $("#SalesVisitsTable");
        var _$salesVisitsTableFilter = $('#SalesVisitsTableFilter');
        var _$salesUserFilter = $('#SalesUserFilter');
        var _$companyFilter = $('#CompanyFilter');
        var _$outcomeFilter = $('#OutcomeFilter');
        var _$visitTypeFilter = $('#VisitTypeFilter');
        var _$minVisitDateFilter = $('#MinVisitDateFilter');
        var _$maxVisitDateFilter = $('#MaxVisitDateFilter');

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesVisitManager.SalesVisits.Create'),
            edit: abp.auth.hasPermission('Pages.SalesVisitManager.SalesVisits.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesVisitManager.SalesVisits.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/SalesVisitManager/SalesVisits/CreateOrEditModal",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/SalesVisitManager/SalesVisits/_CreateOrEditModal.js",
            modalClass: "CreateOrEditSalesVisitModal"
        });

        var _viewModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/SalesVisitManager/SalesVisits/ViewModal",
            modalClass: "ViewSalesVisitModal"
        });

        // Initialize date pickers
        _$minVisitDateFilter.datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd'
        });

        _$maxVisitDateFilter.datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd'
        });

        // Load filter data
        function loadFilterData() {
            // Load sales users
            _salesUsersService.getSalesUsersLookup()
                .done(function (result) {
                    _$salesUserFilter.empty();
                    _$salesUserFilter.append('<option value="">@L("AllUsers")</option>');
                    
                    result.items.forEach(function (user) {
                        _$salesUserFilter.append('<option value="' + user.id + '">' + user.userName + '</option>');
                    });
                });

            // Load companies
            _salesCompaniesService.getSalesCompaniesLookup()
                .done(function (result) {
                    _$companyFilter.empty();
                    _$companyFilter.append('<option value="">@L("AllCompanies")</option>');
                    
                    result.items.forEach(function (company) {
                        _$companyFilter.append('<option value="' + company.id + '">' + company.name + '</option>');
                    });
                });
        }

        var getFilter = function () {
            return {
                filter: _$salesVisitsTableFilter.val(),
                salesUserId: _$salesUserFilter.val() ? parseInt(_$salesUserFilter.val()) : null,
                salesCompanyId: _$companyFilter.val() ? parseInt(_$companyFilter.val()) : null,
                outcome: _$outcomeFilter.val() ? parseInt(_$outcomeFilter.val()) : null,
                visitType: _$visitTypeFilter.val(),
                minVisitDate: _$minVisitDateFilter.val() ? new Date(_$minVisitDateFilter.val()) : null,
                maxVisitDate: _$maxVisitDateFilter.val() ? new Date(_$maxVisitDateFilter.val()) : null
            };
        };

        var dataTable = _$salesVisitsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesVisitsService.getSalesVisits,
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
                                text: app.localize('View'),
                                action: function (data) {
                                    _viewModal.open({ id: data.record.id });
                                }
                            },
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
                                    deleteSalesVisit(data.record);
                                }
                            }
                        ]
                    }
                },
                {
                    targets: 2,
                    data: "visitDate",
                    render: function (visitDate) {
                        return moment(visitDate).format('YYYY-MM-DD');
                    }
                },
                {
                    targets: 3,
                    data: "salesUserName"
                },
                {
                    targets: 4,
                    data: "salesCompanyName"
                },
                {
                    targets: 5,
                    data: "visitType",
                    render: function (visitType) {
                        return '<span class="badge badge-info">' + visitType + '</span>';
                    }
                },
                {
                    targets: 6,
                    data: "outcome",
                    render: function (outcome) {
                        var badgeClass = 'badge-secondary';
                        var outcomeText = outcome + '%';
                        
                        if (outcome >= 80) {
                            badgeClass = 'badge-success';
                            outcomeText = 'Excellent (' + outcome + '%)';
                        } else if (outcome >= 60) {
                            badgeClass = 'badge-info';
                            outcomeText = 'Good (' + outcome + '%)';
                        } else if (outcome >= 40) {
                            badgeClass = 'badge-warning';
                            outcomeText = 'Average (' + outcome + '%)';
                        } else if (outcome > 0) {
                            badgeClass = 'badge-danger';
                            outcomeText = 'Poor (' + outcome + '%)';
                        } else {
                            badgeClass = 'badge-dark';
                            outcomeText = 'No Interest (0%)';
                        }
                        
                        return '<span class="badge ' + badgeClass + '">' + outcomeText + '</span>';
                    }
                },
                {
                    targets: 7,
                    data: "services",
                    render: function (services) {
                        if (services && services.length > 0) {
                            var html = '';
                            services.forEach(function (service) {
                                html += '<span class="badge badge-secondary mr-1">' + service.name + '</span>';
                            });
                            return html;
                        }
                        return '<span class="text-muted">No services</span>';
                    }
                },
                {
                    targets: 8,
                    data: "notes",
                    render: function (notes) {
                        if (notes && notes.length > 50) {
                            return notes.substring(0, 50) + '...';
                        }
                        return notes || '';
                    }
                }
            ]
        });

        function getSalesVisits() {
            dataTable.ajax.reload();
        }

        function deleteSalesVisit(salesVisit) {
            abp.message.confirm(
                app.localize("SalesVisitDeleteWarningMessage", salesVisit.salesCompanyName),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesVisitsService.deleteSalesVisit({
                            id: salesVisit.id
                        }).done(function () {
                            getSalesVisits();
                            abp.notify.success(app.localize("SuccessfullyDeleted"));
                        });
                    }
                }
            );
        }

        function exportToExcel() {
            var filter = getFilter();
            _salesVisitsService.getSalesVisitsToExcel(filter)
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        }

        // Event handlers
        $('#CreateNewSalesVisitButton').click(function () {
            debugger;
            _createOrEditModal.open();
        });

        $('#GetSalesVisitsButton').click(function (e) {
            e.preventDefault();
            getSalesVisits();
        });

        $('#ExportToExcelButton').click(function () {
            exportToExcel();
        });

        // Filter change handlers
        _$salesUserFilter.change(function () {
            getSalesVisits();
        });

        _$companyFilter.change(function () {
            getSalesVisits();
        });

        _$outcomeFilter.change(function () {
            getSalesVisits();
        });

        _$visitTypeFilter.change(function () {
            getSalesVisits();
        });

        _$minVisitDateFilter.change(function () {
            getSalesVisits();
        });

        _$maxVisitDateFilter.change(function () {
            getSalesVisits();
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
        abp.event.on("app.createOrEditSalesVisitModalSaved", function () {
            getSalesVisits();
        });

        // Initialize
        loadFilterData();
        _$salesVisitsTableFilter.focus();
    });
})();