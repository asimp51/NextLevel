(function () {
    $(function () {

        //var _$taskStatusesTable = $('#TaskStatusesTable');
        //var _taskStatusesService = abp.services.app.taskStatuses;

        //$('.date-picker').datetimepicker({
        //    locale: abp.localization.currentLanguage.name,
        //    format: 'L'
        //});

        //var _permissions = {
        //    create: abp.auth.hasPermission('Pages.TaskStatuses.Create'),
        //    edit: abp.auth.hasPermission('Pages.TaskStatuses.Edit'),
        //    'delete': abp.auth.hasPermission('Pages.TaskStatuses.Delete')
        //};

        //var _createOrEditModal = new app.ModalManager({
        //    viewUrl: abp.appPath + 'App/TaskStatuses/CreateOrEditModal',
        //    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TaskStatuses/_CreateOrEditModal.js',
        //    modalClass: 'CreateOrEditTaskStatusModal'
        //});

        //var _viewTaskStatusModal = new app.ModalManager({
        //    viewUrl: abp.appPath + 'App/TaskStatuses/ViewtaskStatusModal',
        //    modalClass: 'ViewTaskStatusModal'
        //});




        //var getDateFilter = function (element) {
        //    if (element.data("DateTimePicker").date() == null) {
        //        return null;
        //    }
        //    return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        //}

        //var dataTable = _$taskStatusesTable.DataTable({
        //    paging: true,
        //    serverSide: true,
        //    processing: true,
        //    bFilter: false,

        //    listAction: {
        //        ajaxFunction: _taskStatusesService.getAll,
        //        inputFilter: function () {
        //            return {
        //                filter: $('#TaskStatusesTableFilter').val(),
        //                taskNameFilter: $('#TaskNameFilterId').val(),
        //                colorFilter: $('#ColorFilterId').val()
        //            };
        //        }
        //    },
        //    columnDefs: [
        //        {
        //            width: 120,
        //            targets: 2,
        //            data: null,
        //            orderable: false,
        //            autoWidth: false,
        //            defaultContent: '',
        //            rowAction: {
        //                cssClass: '',
        //                text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
        //                items: [
        //                    //{
        //                    //    text: app.localize('View'),
        //                    //    action: function (data) {
        //                    //        _viewTaskStatusModal.open({ id: data.record.taskStatus.id });
        //                    //    }
        //                    //},
        //                    {
        //                        text: app.localize('Edit'),
        //                        visible: function () {
        //                            return _permissions.edit;
        //                        },
        //                        action: function (data) {
        //                            _createOrEditModal.open({ id: data.record.taskStatus.id });
        //                        }
        //                    },
        //                    {
        //                        text: app.localize('Delete'),
        //                        visible: function () {
        //                            return _permissions.delete;
        //                        },
        //                        action: function (data) {
        //                            deleteTaskStatus(data.record.taskStatus);
        //                        }
        //                    }]
        //            }
        //        },
        //        {
        //            targets: 0,
        //            data: "taskStatus.taskName",
        //            name: "taskName"
        //        },
        //        {
        //            targets: 1,
        //            data: "taskStatus.color",
        //            name: "color",
        //            render: (data, type, row, meta) => {

        //                return `<a href="javascript:void(0);" data-toggle="dropdown" aria-expanded="false" id="DIcon" class="btn d-inline-block  width-1 height-1 p-0 rounded-1 waves-effect waves-themed" style="margin: 1px; background-color: ${data}"></a>`

        //            }
        //        }
        //    ]
        //});

        //function getTaskStatuses() {
        //    dataTable.ajax.reload();
        //}

        //function deleteTaskStatus(taskStatus) {
        //    abp.message.confirm(
        //        '',
        //        app.localize('AreYouSure'),
        //        function (isConfirmed) {
        //            if (isConfirmed) {
        //                _taskStatusesService.delete({
        //                    id: taskStatus.id
        //                }).done(function () {
        //                    getTaskStatuses(true);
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

        //$('#CreateNewTaskStatusButton').click(function () {
        //    _createOrEditModal.open();
        //});

        //$('#ExportToExcelButton').click(function () {
        //    _taskStatusesService
        //        .getTaskStatusesToExcel({
        //            filter: $('#TaskStatusesTableFilter').val(),
        //            taskNameFilter: $('#TaskNameFilterId').val(),
        //            colorFilter: $('#ColorFilterId').val()
        //        })
        //        .done(function (result) {
        //            app.downloadTempFile(result);
        //        });
        //});

        //abp.event.on('app.createOrEditTaskStatusModalSaved', function () {
        //    getTaskStatuses();
        //});

        //$('#GetTaskStatusesButton').click(function (e) {
        //    e.preventDefault();
        //    getTaskStatuses();
        //});

        //$(document).keypress(function (e) {
        //    if (e.which === 13) {
        //        getTaskStatuses();
        //    }
        //});
        ///////////////////////////////////////////////////////// Document Type//////////////////////////////////////



        var _$taskPrioritiesTable = $('#TaskPrioritiesTable');
        var _taskPrioritiesService = abp.services.app.taskPriorities;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TaskPriorities.Create'),
            edit: abp.auth.hasPermission('Pages.TaskPriorities.Edit'),
            'delete': abp.auth.hasPermission('Pages.TaskPriorities.Delete')
        };

        var _createOrEditModal1 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskPriorities/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TaskPriorities/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskPriorityModal'
        });

        var _viewTaskPriorityModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskPriorities/ViewtaskPriorityModal',
            modalClass: 'ViewTaskPriorityModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable1 = _$taskPrioritiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _taskPrioritiesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#TaskPrioritiesTableFilter').val(),
                        priorityNameFilter: $('#PriorityNameFilterId').val(),
                        colorFilter: $('#ColorFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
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
                            //        _viewTaskPriorityModal.open({ id: data.record.taskPriority.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal1.open({ id: data.record.taskPriority.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteTaskPriority(data.record.taskPriority);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "taskPriority.priorityName",
                    name: "priorityName"
                },
                {
                    targets: 1,
                    data: "taskPriority.color",
                    name: "color",
                    render: (data, type, row, meta) => {

                        return `<a href="javascript:void(0);" data-toggle="dropdown" aria-expanded="false" id="DIcon" class="btn d-inline-block  width-1 height-1 p-0 rounded-1 waves-effect waves-themed" style="margin: 1px; background-color: ${data}"></a>`

                    }
                }
            ]
        });

        function getTaskPriorities() {
            dataTable1.ajax.reload();
        }

        function deleteTaskPriority(taskPriority) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _taskPrioritiesService.delete({
                            id: taskPriority.id
                        }).done(function () {
                            getTaskPriorities(true);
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

        $('#CreateNewTaskPriorityButton').click(function () {
            _createOrEditModal1.open();
        });

        $('#ExportToExcelButton').click(function () {
            _taskPrioritiesService
                .getTaskPrioritiesToExcel({
                    filter: $('#TaskPrioritiesTableFilter').val(),
                    priorityNameFilter: $('#PriorityNameFilterId').val(),
                    colorFilter: $('#ColorFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTaskPriorityModalSaved', function () {
            getTaskPriorities();
        });

        $('#GetTaskPrioritiesButton').click(function (e) {
            e.preventDefault();
            getTaskPriorities();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getTaskPriorities();
            }
        });

    });
})();
