(function () {
    $(function () {

        var _salesWeeklyPlansService = abp.services.app.salesWeeklyPlans;
        var _salesUsersService = abp.services.app.salesUsers;
        var _salesAreasService = abp.services.app.salesAreas;
        var _$weeklyPlansTable = $("#WeeklyPlansTable");
        var _$weeklyPlansTableFilter = $('#WeeklyPlansTableFilter');
        var _$statusFilter = $('#StatusFilter');
        var _$salesUserFilter = $('#SalesUserFilter');
        var _$areaFilter = $('#AreaFilter');
        var _$optimizeRouteFilter = $('#OptimizeRouteFilter');
        var _$minWeekDateFilter = $('#MinWeekDateFilter');
        var _$maxWeekDateFilter = $('#MaxWeekDateFilter');

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesVisitManager.SalesWeeklyPlans.Create'),
            edit: abp.auth.hasPermission('Pages.SalesVisitManager.SalesWeeklyPlans.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesVisitManager.SalesWeeklyPlans.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/SalesVisitManager/SalesWeeklyPlans/CreateOrEditModal",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/SalesVisitManager/SalesWeeklyPlans/_CreateOrEditModal.js",
            modalClass: "CreateOrEditSalesWeeklyPlanModal"
        });

        var _generatePlanModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/SalesVisitManager/SalesWeeklyPlans/GeneratePlanModal",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/SalesVisitManager/SalesWeeklyPlans/_GeneratePlanModal.js",
            modalClass: "GenerateWeeklyPlanModal"
        });

        var _viewModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/SalesVisitManager/SalesWeeklyPlans/ViewModal",
            modalClass: "ViewSalesWeeklyPlanModal"
        });

        // Initialize date pickers
        _$minWeekDateFilter.datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd'
        });

        _$maxWeekDateFilter.datepicker({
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

            // Load areas
            _salesAreasService.getSalesAreasLookup()
                .done(function (result) {
                    _$areaFilter.empty();
                    _$areaFilter.append('<option value="">@L("AllAreas")</option>');
                    
                    result.items.forEach(function (area) {
                        _$areaFilter.append('<option value="' + area.id + '">' + area.name + '</option>');
                    });
                });
        }

        var getFilter = function () {
            return {
                filter: _$weeklyPlansTableFilter.val(),
                status: _$statusFilter.val(),
                salesUserId: _$salesUserFilter.val() ? parseInt(_$salesUserFilter.val()) : null,
                areaId: _$areaFilter.val() ? parseInt(_$areaFilter.val()) : null,
                optimizeRoute: _$optimizeRouteFilter.val() ? _$optimizeRouteFilter.val() === 'true' : null,
                minWeekStartDate: _$minWeekDateFilter.val() ? new Date(_$minWeekDateFilter.val()) : null,
                maxWeekStartDate: _$maxWeekDateFilter.val() ? new Date(_$maxWeekDateFilter.val()) : null
            };
        };

        var dataTable = _$weeklyPlansTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            responsive: true,
            listAction: {
                ajaxFunction: _salesWeeklyPlansService.getAll,
                inputFilter: function () {
                    return getFilter();
                }
            },
            columnDefs: [
                {
                    targets: 0,
                    data: "weekStartDate",
                    name: "weekStartDate",
                    render: function (weekStartDate) {
                        if (weekStartDate) {
                            return moment(weekStartDate).format('L');
                        }
                        return "";
                    }
                },
                {
                    targets: 1,
                    data: "weekEndDate",
                    name: "weekEndDate",
                    render: function (weekEndDate) {
                        if (weekEndDate) {
                            return moment(weekEndDate).format('L');
                        }
                        return "";
                    }
                },
                {
                    targets: 2,
                    data: "salesUserName",
                    name: "salesUserName"
                },
                {
                    targets: 3,
                    data: "status",
                    name: "status",
                    render: function (status) {
                        var badgeClass = 'badge-secondary';
                        
                        switch (status) {
                            case 'Draft':
                                badgeClass = 'badge-warning';
                                break;
                            case 'Active':
                                badgeClass = 'badge-success';
                                break;
                            case 'Completed':
                                badgeClass = 'badge-info';
                                break;
                        }
                        
                        return '<span class="badge ' + badgeClass + '">' + status + '</span>';
                    }
                },
                {
                    targets: 4,
                    data: "dailyVisitTarget",
                    name: "dailyVisitTarget"
                },
                {
                    targets: 5,
                    data: "newVisitRatio",
                    name: "newVisitRatio",
                    render: function (newVisitRatio) {
                        return newVisitRatio + '%';
                    }
                },
                {
                    targets: 6,
                    data: "optimizeRoute",
                    name: "optimizeRoute",
                    render: function (optimizeRoute) {
                        if (optimizeRoute) {
                            return '<div class="text-center"><i class="fa fa-check-circle text-success" title="' + app.localize('Yes') + '"></i></div>';
                        }
                        return '<div class="text-center"><i class="fa fa-times-circle text-danger" title="' + app.localize('No') + '"></i></div>';
                    }
                },
                {
                    targets: 7,
                    data: "totalPlannedVisits",
                    name: "totalPlannedVisits",
                    render: function (totalPlannedVisits) {
                        return '<span class="badge badge-info">' + (totalPlannedVisits || 0) + '</span>';
                    }
                },
                {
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
                                iconStyle: 'fas fa-eye pr-2',
                                action: function (data) {
                                    _viewModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'fas fa-edit pr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'fas fa-trash-alt pr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteSalesWeeklyPlan(data.record);
                                }
                            }
                        ]
                    }
                }
            ]
        });

        function getSalesWeeklyPlans() {
            dataTable.ajax.reload();
        }

        function deleteSalesWeeklyPlan(salesWeeklyPlan) {
            abp.message.confirm(
                app.localize("SalesWeeklyPlanDeleteWarningMessage"),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesWeeklyPlansService.deleteSalesWeeklyPlan({
                            id: salesWeeklyPlan.id
                        }).done(function () {
                            getSalesWeeklyPlans();
                            abp.notify.success(app.localize("SuccessfullyDeleted"));
                        });
                    }
                }
            );
        }

        function getCurrentWeekPlan() {
            _salesWeeklyPlansService.getCurrentWeekPlan()
                .done(function (result) {
                    if (result) {
                        _viewModal.open({ id: result.id });
                    } else {
                        abp.notify.info(app.localize('NoCurrentWeekPlan'));
                    }
                });
        }

        // Event handlers
        $('#CreateNewWeeklyPlanButton').click(function () {
            _createOrEditModal.open();
        });

        $('#GenerateWeeklyPlanButton').click(function () {
            _generatePlanModal.open();
        });

        $('#GetCurrentWeekPlanButton').click(function () {
            getCurrentWeekPlan();
        });

        $('#GetWeeklyPlansButton').click(function (e) {
            e.preventDefault();
            getSalesWeeklyPlans();
        });

        // Filter change handlers
        _$statusFilter.change(function () {
            getSalesWeeklyPlans();
        });

        _$salesUserFilter.change(function () {
            getSalesWeeklyPlans();
        });

        _$areaFilter.change(function () {
            getSalesWeeklyPlans();
        });

        _$optimizeRouteFilter.change(function () {
            getSalesWeeklyPlans();
        });

        _$minWeekDateFilter.change(function () {
            getSalesWeeklyPlans();
        });

        _$maxWeekDateFilter.change(function () {
            getSalesWeeklyPlans();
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
        abp.event.on("app.createOrEditSalesWeeklyPlanModalSaved", function () {
            getSalesWeeklyPlans();
        });

        abp.event.on("app.generateWeeklyPlanModalSaved", function () {
            getSalesWeeklyPlans();
        });

        // Initialize
        loadFilterData();
        _$weeklyPlansTableFilter.focus();
    });
})();