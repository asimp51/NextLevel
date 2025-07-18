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
            viewUrl: abp.appPath + "App/SalesVisitManager/SalesTeams/CreateOrEditModal",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/SalesVisitManager/SalesTeams/_CreateOrEditModal.js",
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
            listAction: {
                ajaxFunction: _salesTeamsService.getSalesTeams,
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
                                    deleteSalesTeam(data.record);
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
                    data: "managerName",
                    render: function (managerName) {
                        return managerName || '<span class="text-muted">No manager assigned</span>';
                    }
                },
                {
                    targets: 4,
                    data: "teamMemberCount",
                    render: function (teamMemberCount) {
                        return '<span class="badge badge-info">' + (teamMemberCount || 0) + ' members</span>';
                    }
                },
                {
                    targets: 5,
                    data: "isActive",
                    render: function (isActive) {
                        if (isActive) {
                            return '<span class="badge badge-success">@L("Active")</span>';
                        } else {
                            return '<span class="badge badge-danger">@L("Inactive")</span>';
                        }
                    }
                },
                {
                    targets: 6,
                    data: "creationTime",
                    render: function (creationTime) {
                        return moment(creationTime).format('YYYY-MM-DD');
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