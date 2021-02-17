(function () {
    $(function () {

        var _$incidentsTable = $('#IncidentsTable');
        var _incidentsService = abp.services.app.incidents;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Incidents.Create'),
            edit: abp.auth.hasPermission('Pages.Incidents.Edit'),
            'delete': abp.auth.hasPermission('Pages.Incidents.Delete')
        };


        var _createModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/CreateModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_CreateModal.js',
            modalClass: 'CreateIncidentModal'
        });

        var _viewIncidentModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/ViewincidentModal',
            modalClass: 'ViewIncidentModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$incidentsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentsTableFilter').val(),
                        minPriorityFilter: $('#MinPriorityFilterId').val(),
                        maxPriorityFilter: $('#MaxPriorityFilterId').val(),
                        minStatusFilter: $('#MinStatusFilterId').val(),
                        maxStatusFilter: $('#MaxStatusFilterId').val(),
                        minDueDateFilter: getDateFilter($('#MinDueDateFilterId')),
                        maxDueDateFilter: getDateFilter($('#MaxDueDateFilterId')),
                        incidentNameFilter: $('#IncidentNameFilterId').val(),
                        incidentDescriptionFilter: $('#IncidentDescriptionFilterId').val(),
                        userNameFilter: $('#UserNameFilterId').val(),
                        incidentCategoryCategoryNameFilter: $('#IncidentCategoryCategoryNameFilterId').val()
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
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                action: function (data) {
                                    window.location = "/App/Incidents/ViewIncident/" + data.record.incident.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/Incidents/CreateOrEdit/" + data.record.incident.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIncident(data.record.incident);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "incident.priority",
                    name: "priority"
                },
                {
                    targets: 2,
                    data: "incident.status",
                    name: "status"
                },
                {
                    targets: 3,
                    data: "incident.dueDate",
                    name: "dueDate",
                    render: function (dueDate) {
                        if (dueDate) {
                            return moment(dueDate).format('L');
                        }
                        return "";
                    }

                },
                {
                    targets: 4,
                    data: "incident.incidentName",
                    name: "incidentName"
                },
                {
                    targets: 5,
                    data: "incident.incidentDescription",
                    name: "incidentDescription"
                },
                {
                    targets: 6,
                    data: "userName",
                    name: "assigneeFk.name"
                },
                {
                    targets: 7,
                    data: "incidentCategoryCategoryName",
                    name: "incidentCategoryFk.categoryName"
                }
            ]
        });

        function getIncidents() {
            dataTable.ajax.reload();
        }

        function deleteIncident(incident) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentsService.delete({
                            id: incident.id
                        }).done(function () {
                            getIncidents(true);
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



        $('#ExportToExcelButton').click(function () {
            _incidentsService
                .getIncidentsToExcel({
                    filter: $('#IncidentsTableFilter').val(),
                    minPriorityFilter: $('#MinPriorityFilterId').val(),
                    maxPriorityFilter: $('#MaxPriorityFilterId').val(),
                    minStatusFilter: $('#MinStatusFilterId').val(),
                    maxStatusFilter: $('#MaxStatusFilterId').val(),
                    minDueDateFilter: getDateFilter($('#MinDueDateFilterId')),
                    maxDueDateFilter: getDateFilter($('#MaxDueDateFilterId')),
                    incidentNameFilter: $('#IncidentNameFilterId').val(),
                    incidentDescriptionFilter: $('#IncidentDescriptionFilterId').val(),
                    userNameFilter: $('#UserNameFilterId').val(),
                    incidentCategoryCategoryNameFilter: $('#IncidentCategoryCategoryNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentModalSaved', function () {
            getIncidents();
        });

        $('#GetIncidentsButton').click(function (e) {
            e.preventDefault();
            getIncidents();
        });

        $('#ReportIncident').click(function (e) {
            e.preventDefault();
            _createModal.open();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncidents();
            }
        });
    });
})();