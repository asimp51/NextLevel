(function () {
    $(function () {

        var _$projectsTable = $('#ProjectsTable');
        var _$shareProjectsTable = $('#ShareProjectsTable');


        var _projectsService = abp.services.app.projects;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Projects.Create'),
            edit: abp.auth.hasPermission('Pages.Projects.Edit'),
            'delete': abp.auth.hasPermission('Pages.Projects.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectModal'
        });

        var _workManagementModal = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/Projects/WorkManagement',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_WorkManagementModal.js',
            modalClass: 'WorkManagementModal'
        });

        var _viewProjectModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/ViewprojectModal',
            modalClass: 'ViewProjectModal'
        });


        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$projectsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _projectsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ProjectsTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minAccessTypeFilter: $('#MinAccessTypeFilterId').val(),
                        maxAccessTypeFilter: $('#MaxAccessTypeFilterId').val(),
                        iconFilter: $('#IconFilterId').val(),
                        colorFilter: $('#ColorFilterId').val(),
                        //minStartdateFilter: getDateFilter($('#MinStartdateFilterId')),
                        //maxStartdateFilter: getDateFilter($('#MaxStartdateFilterId')),
                        //minEnddateFilter: getDateFilter($('#MinEnddateFilterId')),
                        //maxEnddateFilter: getDateFilter($('#MaxEnddateFilterId'))
                    };
                }
            },
            columnDefs: [
                {
                    //  width: 120,
                    targets: 6,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('GoToSpace'),
                                visible: function (full) {
                                    var rev = full.record.assignees;
                                    // const toNumbers = rev.map((i) => Number(i));
                                    //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                                    //    alert("hello")
                                    //}
                                    if (rev.findIndex(x => x.id === abp.session.userId) != -1 || full.record.project.creatorUserId == abp.session.userId) {
                                        return true
                                    }

                                    else {
                                        return false;
                                    }

                                },
                                action: function (data) {
                                    _workManagementModal.open({ id: data.record.project.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.project.id, type: 1 });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteProject(data.record.project);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "project.name",
                    name: "name",
                    render: (data, type, row, meta) => {
                        return `<a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon" >
                              
<span class="ml-5"><i class="jstree-icon jstree-themeicon ${row.project.icon}  jstree-themeicon-custom mr-2 mt-1" style="color:${row.project.color}" role="presentation"></i>${data}</span>
                            </a> `
                    }
                },
                {
                    targets: 1,
                    data: "project.description",
                    name: "description"
                },
                //{
                //    targets: 2,
                //    data: "project.name",
                //    name: "name",
                //    render: (data, type, row, meta) => {
                //        return ` <div class="col-4 col-sm-3 col-md-3 col-lg-2 col-xl-1 ml-5 d-flex justify-content-center align-items-center">
                //                <a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon shadow-hover-2" >
                //                    <div class="rounded-top color-fusion-300 w-100">
                //                        <div class="rounded-top d-flex align-items-center justify-content-center w-100 pr-2 pl-2 fa-2x hover-bg" style="color:${row.project.color}">
                //                            <i class='${row.project.icon}'></i>
                //                        </div>
                //                    </div>

                //                </a>
                //            </div> `
                //    }
                //},
                {
                    targets: 2,
                    data: "userName",
                    render: function (userName3, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.project.creatorUserId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle mr-2")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName3);
                        return $container[0].outerHTML;
                    }
                },
                {
                    targets: 3,
                    data: "project.creationTime",
                    render: function (creationTime) {
                        return moment(creationTime).format('L');
                    }
                },
                {
                    targets: 4,
                    data: "project.accessType",
                    name: "accessType",
                    render: (data, type, row, meta) => {
                        var Type = {
                            1:
                            {
                                'title': 'Private',
                                'class': 'badge-warning'
                            },
                            2:
                            {
                                'title': 'Public',
                                'class': 'badge-success'
                            },


                        };
                        if (typeof Type[data] === 'undefined') {
                            return data;
                        }
                        return '<span>' + Type[data].title + '</span>';


                    }

                },
                {
                    targets: 5,
                    data: "assignees",
                    name: "assignees",

                    render: function (assignees, type, row, meta) {
                        var html = "<div class='dropdown fs-sm d-flex align-items-center'>";
                        var html1 = '<div class="dropdown-menu dropdown-md">' +
                            '<ul class="link-list-opt no-bdr">';
                        var html3 = "";
                        if (assignees.length > 0) {
                            for (i = 0; i < assignees.length; i++) {
                                var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + assignees[i].id;

                                if (i < 4) {

                                    html += '<a href="#" class="btn-m-s" title="' + assignees[i].fullName + '"><img src = "' + profilePicture1 + '" class="profile-image-sm rounded-circle">  </a >';
                                }
                                else if (i == 4) {
                                    html += '<a href="#" class="btn-m-s fs-xs dropdown-toggle" data-toggle="dropdown" title="' + assignees[i].fullName + '">' +
                                        '<span data-hasmore="+' + (i + 1) + '" class="rounded-circle profile-image-sm">' +
                                        '<img src="' + profilePicture1 + '" title="' + assignees[i].fullName + '" class="profile-image-sm rounded-circle" alt="aa">' +
                                        '</span>' +
                                        '</a>';
                                }
                                else {


                                    var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + assignees[i].id;

                                    html3 += ' <li>' +
                                        '<div class="user-card">';
                                    if (assignees[i].profilePictureId != null) {
                                        html3 += '<div class="">' +
                                            ' <a href="#" class="btn-m-s" title="' + assignees[i].fullName + '">' +
                                            '<img src="' + profilePicture1 + '" title="' + assignees[i].fullName + '" class="profile-image-sm rounded-circle" alt="' + assignees[i].fullName + '">' +
                                            '</a>' +
                                            ' </div>';
                                    }
                                    else {
                                        html3 += '<div class="user-avatar sm bg-primary">' +
                                            '<span>"' + assignees[i].name.charAt(0).toUpperCase() + ' " "' + assignees[i].surname.charAt(0).toUpperCase() + '"</span>' +
                                            '</div>';
                                    }

                                    html3 += '<div class="user-name">' +
                                        ' <span class="tb-lead">' + assignees[i].fullName + '</span>' +
                                        '  </div>' +
                                        '  </div>' +
                                        ' </li>';
                                }
                            }


                            return html + html1 + html3 + '</ul>' +
                                '</div>';


                        }
                        else {
                            return "";

                        }

                    }
                },


            ]
        });

        var dataTable2 = _$shareProjectsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _projectsService.getAllShared,
                inputFilter: function () {
                    return {
                        filter: $('#ProjectsTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minAccessTypeFilter: $('#MinAccessTypeFilterId').val(),
                        maxAccessTypeFilter: $('#MaxAccessTypeFilterId').val(),
                        iconFilter: $('#IconFilterId').val(),
                        colorFilter: $('#ColorFilterId').val(),
                        //minStartdateFilter: getDateFilter($('#MinStartdateFilterId')),
                        //maxStartdateFilter: getDateFilter($('#MaxStartdateFilterId')),
                        //minEnddateFilter: getDateFilter($('#MinEnddateFilterId')),
                        //maxEnddateFilter: getDateFilter($('#MaxEnddateFilterId'))
                    };
                }
            },
            columnDefs: [
                {
                    //  width: 120,
                    targets: 3,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('GoToFullDetails'),
                                visible: function (full) {
                                    var rev = full.record.assignees;

                                    if (rev.findIndex(x => x.id === abp.session.userId) != -1) {
                                        return true
                                    }

                                    else {
                                        return false;
                                    }

                                },
                                action: function (data) {
                                    if (data.record.project.type == 4) {
                                        _createOrEditModal.open({ id: data.record.project.id, type: 4 });
                                    }

                                    else {
                                        _workManagementModal.open({ id: data.record.project.id });
                                    }
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteProject(data.record.project);
                                }
                            }]

                    }
                },
                {
                    targets: 0,
                    data: "project.name",
                    name: "name",
                    render: (data, type, row, meta) => {
                        if (row.project.type == 2) {
                            return `<a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon" >
                              
<span class="ml-5"><i class="jstree-icon jstree-themeicon ${row.project.icon} text-success jstree-themeicon-custom mr-2 mt-1" role="presentation"></i>${data}</span>
                            </a>
                         `
                        }
                        else if (row.project.type == 3) {
                            return `<a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon" >
                              
<span class="ml-5"><i class="jstree-icon jstree-themeicon ${row.project.icon} text-warning jstree-themeicon-custom mr-2 mt-1" role="presentation"></i>${data}</span>
                            </a>
                         `
                        }
                        else if (row.project.type == 4) {
                            return `<a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon" >
                              
<span class="ml-5"><i class="jstree-icon jstree-themeicon ${row.project.icon} text-info jstree-themeicon-custom mr-2 mt-1" role="presentation"></i>${data}</span>
                            </a>
                         `
                        }
                    }
                },

                {
                    targets: 1,
                    data: "userName",
                    render: function (userName3, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.project.creatorUserId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle mr-2")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName3);
                        return $container[0].outerHTML;
                    }
                },
                {
                    targets: 2,
                    data: "project.creationTime",
                    render: function (creationTime) {
                        return moment(creationTime).format('L');
                    }
                },

            ]
        });

        function getProjects() {
            dataTable.ajax.reload();
        }

        function deleteProject(project) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectsService.delete({
                            id: project.id
                        }).done(function () {
                            getProjects(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $(document).on('keypress', '#submitreply', function (e) {
            if (e.which === 13) {
                e.preventDefault();
                chat.sendAllMessage();
            }
        });
        $(document).on('click', '#submitreply', function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();
            chat.sendAllMessage();
        });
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

        $('#CreateNewProjectButton').click(function () {
            _createOrEditModal.open({ type: 1 });
        });

        $('#ExportToExcelButton').click(function () {
            _projectsService
                .getProjectsToExcel({
                    filter: $('#ProjectsTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    minAccessTypeFilter: $('#MinAccessTypeFilterId').val(),
                    maxAccessTypeFilter: $('#MaxAccessTypeFilterId').val(),
                    iconFilter: $('#IconFilterId').val(),
                    colorFilter: $('#ColorFilterId').val(),
                    //minStartdateFilter: getDateFilter($('#MinStartdateFilterId')),
                    //maxStartdateFilter: getDateFilter($('#MaxStartdateFilterId')),
                    //minEnddateFilter: getDateFilter($('#MinEnddateFilterId')),
                    //maxEnddateFilter: getDateFilter($('#MaxEnddateFilterId'))
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectModalSaved', function () {
            getProjects();
        });

        $('#GetProjectsButton').click(function (e) {
            e.preventDefault();
            getProjects();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getProjects();
            }
        });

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


    });
})();