(function () {
    $(function () {

        var _salesTeamsService = abp.services.app.salesTeams;
        var _$salesTeamsTable = $("#SalesTeamsTable");
        var _$salesTeamsTableFilter = $('#SalesTeamsTableFilter');
        var _$managerFilter = $('#ManagerFilter');

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesVisitManager.SalesTeams.Create'),
            edit: abp.auth.hasPermission('Pages.SalesVisitManager.SalesTeams.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesVisitManager.SalesTeams.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/SalesTeams/CreateOrEditModal",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/SalesTeams/_CreateOrEditModal.js",
            modalClass: "CreateOrEditSalesTeamModal"
        });

        // Load managers for filter
        function loadManagers() {
            abp.services.app.commonLookup.getUsers()
                .done(function (result) {
                    _$managerFilter.empty();
                    _$managerFilter.append('<option value="">@L("AllManagers")</option>');
                    
                    result.items.forEach(function (user) {
                        _$managerFilter.append('<option value="' + user.id + '">' + user.name + ' ' + user.surname + '</option>');
                    });
                });
        }

        var getFilter = function () {
            return {
                filter: _$salesTeamsTableFilter.val(),
                managerId: _$managerFilter.val() ? parseInt(_$managerFilter.val()) : null
            };
        };

        var dataTable = _$salesTeamsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            responsive: true,
            listAction: {
                ajaxFunction: _salesTeamsService.getAll,
                inputFilter: function () {
                    return getFilter();
                }
            },
            columnDefs: [
                {
                    targets: 0,
                    data: "name",
                    name: "name"
                },
                {
                    targets: 1,
                    data: "managerName",
                    name: "managerName",
                    render: function (managerName) {
                        return managerName || '<span class="text-muted">No manager assigned</span>';
                    }
                },
                {
                    targets: 2,
                    data: "teamMemberCount",
                    name: "teamMemberCount",
                    render: function (teamMemberCount) {
                        return '<span class="badge badge-info">' + (teamMemberCount || 0) + ' members</span>';
                    }
                },
                {
                    targets: 3,
                    data: "isActive",
                    name: "isActive",
                    render: function (isActive) {
                        if (isActive) {
                            return '<div class="text-center"><i class="fa fa-check-circle text-success" title="' + app.localize('Yes') + '"></i></div>';
                        }
                        return '<div class="text-center"><i class="fa fa-times-circle text-danger" title="' + app.localize('No') + '"></i></div>';
                    }
                },
                {
                    targets: 4,
                    data: "creationTime",
                    name: "creationTime",
                    render: function (creationTime) {
                        if (creationTime) {
                            return moment(creationTime).format('L');
                        }
                        return "";
                    }
                },
                {
                    targets: 5,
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
                                    deleteSalesTeam(data.record);
                                }
                            }
                        ]
                    }
                }
            ]
        });

        function getSalesTeams() {
            dataTable.ajax.reload();
        }

        function deleteSalesTeam(salesTeam) {
            abp.message.confirm(
                app.localize("SalesTeamDeleteWarningMessage", salesTeam.name),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesTeamsService.deleteSalesTeam({
                            id: salesTeam.id
                        }).done(function () {
                            getSalesTeams();
                            abp.notify.success(app.localize("SuccessfullyDeleted"));
                        });
                    }
                }
            );
        }

        function exportToExcel() {
            var filter = getFilter();
            _salesTeamsService.getSalesTeamsToExcel(filter)
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        }

        // Event handlers
        $('#CreateNewSalesTeamButton').click(function () {
            _createOrEditModal.open();
        });

        $('#GetSalesTeamsButton').click(function (e) {
            e.preventDefault();
            getSalesTeams();
        });

        $('#ExportToExcelButton').click(function () {
            exportToExcel();
        });

        // Filter change handlers
        _$managerFilter.change(function () {
            getSalesTeams();
        });

        // Modal events
        abp.event.on("app.createOrEditSalesTeamModalSaved", function () {
            getSalesTeams();
        });

        // Initialize
        loadManagers();
        _$salesTeamsTableFilter.focus();
    });
})();