ï»¿(function () {
    $(function () {

        /*calendar */
        var todayDate = moment().startOf('day');
        var YM = todayDate.format('YYYY-MM');
        var YESTERDAY = todayDate.clone().subtract(1, 'day').format('YYYY-MM-DD');
        var TODAY = todayDate.format('YYYY-MM-DD');
        var TOMORROW = todayDate.clone().add(1, 'day').format('YYYY-MM-DD');


        var todayDate = moment().startOf('day');
        var YM = todayDate.format('YYYY-MM');
        var YESTERDAY = todayDate.clone().subtract(1, 'day').format('YYYY-MM-DD');
        var TODAY = todayDate.format('YYYY-MM-DD');
        var TOMORROW = todayDate.clone().add(1, 'day').format('YYYY-MM-DD');


        var calendarEl = document.getElementById('calendar');

        var calendar = new FullCalendar.Calendar(calendarEl,
            {
                plugins: ['dayGrid', 'list', 'timeGrid', 'interaction', 'bootstrap'],
                themeSystem: 'bootstrap',
                timeZone: 'UTC',
                //dateAlignment: "month", //week, month
                buttonText:
                {
                    today: 'today',
                    month: 'month',
                    week: 'week',
                    day: 'day',
                    list: 'list'
                },
                eventTimeFormat:
                {
                    hour: 'numeric',
                    minute: '2-digit',
                    meridiem: 'short'
                },
                navLinks: true,
                header:
                {
                    left: 'prev,next today addEventButton',
                    center: 'title',
                    right: 'dayGridMonth,timeGridWeek,timeGridDay,listWeek'
                },
                footer:
                {
                    left: '',
                    center: '',
                    right: ''
                },
                customButtons:
                {
                    addEventButton:
                    {
                        text: '+',
                        click: function () {
                            var dateStr = prompt('Enter a date in YYYY-MM-DD format');
                            var date = new Date(dateStr + 'T00:00:00'); // will be in local time

                            if (!isNaN(date.valueOf())) { // valid?
                                calendar.addEvent(
                                    {
                                        title: 'dynamic event',
                                        start: date,
                                        allDay: true
                                    });
                                alert('Great. Now, update your database...');
                            }
                            else {
                                alert('Invalid date.');
                            }
                        }
                    }
                },
                //height: 700,
                editable: true,
                eventLimit: true, // allow "more" link when too many events
                views:
                {
                    sevenDays:
                    {
                        type: 'agenda',
                        buttonText: '7 Days',
                        visibleRange: function (currentDate) {
                            return {
                                start: currentDate.clone().subtract(2, 'days'),
                                end: currentDate.clone().add(5, 'days'),
                            };
                        },
                        duration:
                        {
                            days: 7
                        },
                        dateIncrement:
                        {
                            days: 1
                        },
                    },
                },
                events: [
                    {
                        title: 'All Day Event',
                        start: YM + '-01',
                        description: 'This is a test description', //this is currently bugged: https://github.com/fullcalendar/fullcalendar/issues/1795
                        className: "border-warning bg-warning text-dark"
                    },
                    {
                        title: 'Reporting',
                        start: YM + '-14T13:30:00',
                        end: YM + '-14',
                        className: "bg-white border-primary text-primary"
                    },
                    {
                        title: 'Company Trip',
                        start: YM + '-02',
                        end: YM + '-03',
                        className: "bg-primary border-primary text-white"
                    },
                    {
                        title: 'NextGen Expo 2019 - Product Release',
                        start: YM + '-03',
                        end: YM + '-05',
                        className: "bg-info border-info text-white"
                    },
                    {
                        title: 'Dinner',
                        start: YM + '-12',
                        end: YM + '-10'
                    },
                    {
                        id: 999,
                        title: 'Repeating Event',
                        start: YM + '-09T16:00:00',
                        className: "bg-danger border-danger text-white"
                    },
                    {
                        id: 1000,
                        title: 'Repeating Event',
                        start: YM + '-16T16:00:00'
                    },
                    {
                        title: 'Conference',
                        start: YESTERDAY,
                        end: TOMORROW,
                        className: "bg-success border-success text-white"
                    },
                    {
                        title: 'Meeting',
                        start: TODAY + 'T10:30:00',
                        end: TODAY + 'T12:30:00',
                        className: "bg-primary text-white border-primary"
                    },
                    {
                        title: 'Lunch',
                        start: TODAY + 'T12:00:00',
                        className: "bg-info border-info"
                    },
                    {
                        title: 'Meeting',
                        start: TODAY + 'T14:30:00',
                        className: "bg-warning text-dark border-warning"
                    },
                    {
                        title: 'Happy Hour',
                        start: TODAY + 'T17:30:00',
                        className: "bg-success border-success text-white"
                    },
                    {
                        title: 'Dinner',
                        start: TODAY + 'T20:00:00',
                        className: "bg-danger border-danger text-white"
                    },
                    {
                        title: 'Birthday Party',
                        start: TOMORROW + 'T07:00:00',
                        className: "bg-primary text-white border-primary text-white"
                    },
                    {
                        title: 'Gotbootstrap Meeting',
                        url: 'http://gotbootstrap.com/',
                        start: YM + '-28',
                        className: "bg-info border-info text-white"
                    }],
                /*eventClick:  function(info) {
                    $('#calendarModal .modal-title .js-event-title').text(info.event.title);
                    $('#calendarModal .js-event-description').text(info.event.description);
                    $('#calendarModal .js-event-url').attr('href',info.event.url);
                    $('#calendarModal').modal();
                    console.log(info.event.className);
                    console.log(info.event.title);
                    console.log(info.event.description);
                    console.log(info.event.url);
                },*/
                /*viewRender: function(view) {
                    localStorage.setItem('calendarDefaultView',view.name);
                    $('.fc-toolbar .btn-primary').removeClass('btn-primary').addClass('btn-outline-secondary');
                },*/

            });

        calendar.render();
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
