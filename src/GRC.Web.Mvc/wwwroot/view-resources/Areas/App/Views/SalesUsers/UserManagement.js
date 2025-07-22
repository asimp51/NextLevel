(function () {
    $(function () {
        var _salesUsersService = abp.services.app.salesUsers;
        var _$usersTable = $('#UsersTable');
        var _dataTable;
        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesVisitManager.SalesUsers.Create'),
            edit: abp.auth.hasPermission('Pages.SalesVisitManager.SalesUsers.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesVisitManager.SalesUsers.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesVisitManager/SalesUsers/UserTeamAssignmentModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisitManager/SalesUsers/_UserTeamAssignmentModal.js',
            modalClass: 'UserTeamAssignmentModal'
        });

        function initializeDataTable() {
            _dataTable = _$usersTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                listAction: {
                    ajaxFunction: _salesUsersService.getSalesUsersForUserManagement,
                    inputFilter: function () {
                        return {
                            filter: $('#UsersTableFilter').val(),
                            teamFilter: $('#TeamFilter').val(),
                            areaFilter: $('#AreaFilter').val(),
                            statusFilter: $('#StatusFilter').val()
                        };
                    }
                },
                columnDefs: [
                    {
                        targets: 0,
                        data: null,
                        render: function (data, type, row) {
                            return '<strong>' + row.name + ' ' + row.surname + '</strong>';
                        }
                    },
                    {
                        targets: 1,
                        data: 'email'
                    },
                    {
                        targets: 2,
                        data: null,
                        render: function (data, type, row) {
                            if (row.teamName) {
                                return '<span class="badge badge-primary">' + row.teamName + '</span>';
                            }
                            return '<span class="badge badge-secondary">' + app.localize('NoTeam') + '</span>';
                        }
                    },
                    {
                        targets: 3,
                        data: null,
                        render: function (data, type, row) {
                            if (row.areaName) {
                                return '<span class="badge badge-info">' + row.areaName + '</span>';
                            }
                            return '<span class="badge badge-secondary">' + app.localize('NoArea') + '</span>';
                        }
                    },
                    {
                        targets: 4,
                        data: null,
                        render: function (data, type, row) {
                            if (row.isActive) {
                                return '<span class="badge badge-success">' + app.localize('Active') + '</span>';
                            }
                            return '<span class="badge badge-danger">' + app.localize('Inactive') + '</span>';
                        }
                    },
                    {
                        targets: 5,
                        data: null,
                        render: function (data, type, row) {
                            if (row.lastVisitDate) {
                                return moment(row.lastVisitDate).format('L');
                            }
                            return '<span class="text-muted">' + app.localize('NoVisits') + '</span>';
                        }
                    },
                    {
                        targets: 6,
                        data: 'totalVisits',
                        render: function (data, type, row) {
                            return '<span class="badge badge-light">' + (data || 0) + '</span>';
                        }
                    },
                    {
                        targets: 7,
                        data: null,
                        sortable: false,
                        autoWidth: false,
                        render: function (data, type, row) {
                            var actions = '';
                            
                            if (_permissions.edit) {
                                actions += '<button type="button" class="btn btn-sm btn-primary" onclick="editUser(' + row.id + ')">' +
                                    '<i class="fa fa-edit"></i> ' + app.localize('Assign') + '</button> ';
                            }
                            
                            actions += '<button type="button" class="btn btn-sm btn-info" onclick="viewUserDetails(' + row.id + ')">' +
                                '<i class="fa fa-eye"></i> ' + app.localize('Details') + '</button>';
                            
                            return actions;
                        }
                    }
                ]
            });
        }

        function refreshTable() {
            _dataTable.ajax.reload();
            loadTeamPerformanceData();
            loadUserActivityChart();
        }

        function loadTeamPerformanceData() {
            _salesUsersService.getTeamPerformanceSummary().done(function (result) {
                var tbody = $('#TeamPerformanceTable');
                tbody.empty();
                
                result.forEach(function (team) {
                    var row = '<tr>' +
                        '<td><strong>' + team.teamName + '</strong></td>' +
                        '<td><span class="badge badge-primary">' + team.memberCount + '</span></td>' +
                        '<td><span class="badge badge-success">' + team.totalVisits + '</span></td>' +
                        '<td><span class="badge badge-info">' + team.avgVisitsPerMember.toFixed(1) + '</span></td>' +
                        '</tr>';
                    tbody.append(row);
                });
            });
        }

        function loadUserActivityChart() {
            _salesUsersService.getUserActivityChartData().done(function (result) {
                var ctx = document.getElementById('UserActivityChart').getContext('2d');
                
                new Chart(ctx, {
                    type: 'bar',
                    data: {
                        labels: result.labels,
                        datasets: [{
                            label: app.localize('VisitsThisMonth'),
                            data: result.data,
                            backgroundColor: 'rgba(54, 162, 235, 0.2)',
                            borderColor: 'rgba(54, 162, 235, 1)',
                            borderWidth: 1
                        }]
                    },
                    options: {
                        responsive: true,
                        scales: {
                            y: {
                                beginAtZero: true
                            }
                        }
                    }
                });
            });
        }

        window.editUser = function (userId) {
            _createOrEditModal.open({ id: userId });
        };

        window.viewUserDetails = function (userId) {
            // Open user details modal or navigate to details page
            window.location.href = abp.appPath + 'App/SalesVisitManager/SalesUsers/UserDetails?userId=' + userId;
        };

        // Event handlers
        $('#RefreshUsersButton').click(function () {
            refreshTable();
        });

        $('#TeamFilter, #AreaFilter, #StatusFilter').change(function () {
            refreshTable();
        });

        // Modal event handlers
        abp.event.on('app.userTeamAssignmentModalSaved', function () {
            refreshTable();
        });

        // Initialize components
        initializeDataTable();
        loadTeamPerformanceData();
        loadUserActivityChart();
    });
})();