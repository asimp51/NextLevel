ï»¿(function () {
    $(function () {

        var _$salesWeeklyPlansTable = $('#SalesWeeklyPlansTable');
        var _salesWeeklyPlansService = abp.services.app.salesWeeklyPlans;
        var _entityTypeFullName = 'GRC.SalesVisitManager.SalesWeeklyPlan';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesWeeklyPlans.Create'),
            edit: abp.auth.hasPermission('Pages.SalesWeeklyPlans.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesWeeklyPlans.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesWeeklyPlans/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesWeeklyPlans/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesWeeklyPlanModal'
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

        var dataTable = _$salesWeeklyPlansTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesWeeklyPlansService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#SalesWeeklyPlansTableFilter').val(),
                        minWeekStartDateFilter: getDateFilter($('#MinWeekStartDateFilterId')),
                        maxWeekStartDateFilter: getMaxDateFilter($('#MaxWeekStartDateFilterId')),
                        minWeekEndDateFilter: getDateFilter($('#MinWeekEndDateFilterId')),
                        maxWeekEndDateFilter: getMaxDateFilter($('#MaxWeekEndDateFilterId')),
                        minDailyVisitTargetFilter: $('#MinDailyVisitTargetFilterId').val(),
                        maxDailyVisitTargetFilter: $('#MaxDailyVisitTargetFilterId').val(),
                        minNewVisitRatioFilter: $('#MinNewVisitRatioFilterId').val(),
                        maxNewVisitRatioFilter: $('#MaxNewVisitRatioFilterId').val(),
                        optimizeRouteFilter: $('#OptimizeRouteFilterId').val(),
                        minStatusFilter: $('#MinStatusFilterId').val(),
                        maxStatusFilter: $('#MaxStatusFilterId').val(),
                        notesFilter: $('#NotesFilterId').val(),
                        userNameFilter: $('#UserNameFilterId').val()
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
                    width: 120,
                    targets: 7,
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
                                    _createOrEditModal.open({ id: data.record.salesWeeklyPlan.id });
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
                                        entityId: data.record.salesWeeklyPlan.id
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
                                    deleteSalesWeeklyPlan(data.record.salesWeeklyPlan);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "salesWeeklyPlan.weekStartDate",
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
                    data: "salesWeeklyPlan.weekEndDate",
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
                    data: "salesWeeklyPlan.dailyVisitTarget",
                    name: "dailyVisitTarget"
                },
                {
                    targets: 3,
                    data: "salesWeeklyPlan.newVisitRatio",
                    name: "newVisitRatio"
                },
                {
                    targets: 4,
                    data: "salesWeeklyPlan.optimizeRoute",
                    name: "optimizeRoute",
                    render: function (optimizeRoute) {
                        if (optimizeRoute) {
                            return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
                        }
                        return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
                    }

                },
                {
                    targets: 5,
                    data: "salesWeeklyPlan.status",
                    name: "status"
                },
                {
                    targets: 6,
                    data: "salesWeeklyPlan.notes",
                    name: "notes"
                }
                //,
                //{
                //    targets: 7,
                //    data: "userName",
                //    name: "userFk.name"
                //}
            ]
        });

        function getSalesWeeklyPlans() {
            dataTable.ajax.reload();
        }

        function deleteSalesWeeklyPlan(salesWeeklyPlan) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesWeeklyPlansService.delete({
                            id: salesWeeklyPlan.id
                        }).done(function () {
                            getSalesWeeklyPlans(true);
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

        $('#CreateNewSalesWeeklyPlanButton').click(function () {
            _createOrEditModal.open();
        });



        abp.event.on('app.createOrEditSalesWeeklyPlanModalSaved', function () {
            getSalesWeeklyPlans();
        });

        $('#GetSalesWeeklyPlansButton').click(function (e) {
            e.preventDefault();
            getSalesWeeklyPlans();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getSalesWeeklyPlans();
            }
        });



    });
})();
