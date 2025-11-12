ï»¿(function (factory) {
    typeof define === 'function' && define.amd ? define(factory) :
        factory();
})((function () {
    'use strict';

    // Global kanban instance management
    var globalKanbanInstance = null;
    var globalIsDraggingHandler = null;

    // Cleanup function for kanban instances
    function cleanupKanbanInstance() {
        if (globalKanbanInstance && globalKanbanInstance.drake) {
            // Remove existing event listeners
            if (globalIsDraggingHandler) {
                document.removeEventListener('mousemove', globalIsDraggingHandler);
            }

            // Destroy the existing instance
            if (typeof globalKanbanInstance.destroy === 'function') {
                globalKanbanInstance.destroy();
            }

            globalKanbanInstance = null;
            globalIsDraggingHandler = null;
        }
    }

    // Create a reusable isDragging function
    function createIsDraggingHandler(kanbanEl) {
        return function (e) {
            const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
            allBoards.forEach(board => {
                const dragItem = board.querySelector('.gu-transit');
                if (!dragItem) {
                    return;
                }

                const containerRect = board.getBoundingClientRect();
                const itemSize = dragItem.offsetHeight;
                const dragMirror = document.querySelector('.gu-mirror');

                if (!dragMirror) return;

                const mirrorRect = dragMirror.getBoundingClientRect();
                const topDiff = mirrorRect.top - containerRect.top;
                const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                if (topDiff <= itemSize) {
                    board.scroll({
                        top: board.scrollTop - 3,
                    });
                } else if (bottomDiff <= itemSize) {
                    board.scroll({
                        top: board.scrollTop + 3,
                    });
                }
            });
        };
    }

    (function () {
        $(function () {

            var _$todolistsTable = $('#TodolistsTable');
            var _todolistsService = abp.services.app.todolists;
            var _entityTypeFullName = 'GRC.MRM.Todolist';
            var _todoStatusesService = abp.services.app.todoStatuses;


            var _createOrEditModal1 = new app.ModalManager({
                viewUrl: abp.appPath + 'App/TodoStatuses/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TodoStatuses/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditTodoStatusModal'
            });

            var _addImageModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/Todolists/AddImageModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_AddImageModal.js',
                modalClass: 'AddImageModal'
            });


            var _sendEmailModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/Todolists/SendEmail',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviews/MinutesView.js',
                modalClass: 'SendEmailModal'
            });

            var _EditModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/Todolists/EditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_EditModal.js',
                modalClass: 'EditTaskModal'
            });

            $(document).on("click", ".edittask", function (e) {
                $("#keyresultId").val($(this).attr('data-id'))
                _EditModal.open({ id: this.id });

            });
            abp.event.on('app.SendEmail', function () {
                debugger
                _sendEmailModal.open();
            });

            $('#AddBoard').click(function () {
                _createOrEditModal1.open();
            });
            $('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            var _permissions = {
                create: abp.auth.hasPermission('Pages.Todolists.Create'),
                edit: abp.auth.hasPermission('Pages.Todolists.Edit'),
                'delete': abp.auth.hasPermission('Pages.Todolists.Delete')
            };

            $(document).on("click", "#addTask", function () {
                debugger;
                _createOrEditModal.open();
            });
            abp.event.on('app.UpdateTodoVC', function (data) {
                UpdateTodoVC(data);
            });
            abp.event.on('app.UpdateProgress', function (data) {
                UpdateProgress(data);
            });
            function UpdateProgress(data) {
                debugger;
                abp.ui.setBusy();
                _todolistsService.updateTaskProgress({
                    Id: data.Id
                }).done(function (data) {
                    $(".progress-percentage").text(data.progress + "%");

                    //getTodolists(true);
                    abp.ui.clearBusy();


                });

            }

            function UpdateTodoVC(data) {
                debugger;
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Todolists/UpdateTodoVC',
                    dataType: "html",
                    // contentType: "application/json; charset=utf-8",
                    data: { TaskId: data.TaskId, ModuleId: data.ModuleId },
                    success: function (data) {
                        debugger;
                        $("#taskManagement").html("");
                        $("#taskManagement").html(data);
                        abp.ui.clearBusy();

                    },
                    error: function (data) {
                        abp.ui.clearBusy();

                    },
                });

            }
            var date = new Date();
            date.setDate(date.getDate() + 1);
            var dataTable = _$todolistsTable.DataTable({
                paging: true,
                bFilter: false,
                serverSide: true,
                processing: true,
                order: [[6, 'asc']],
                listAction: {
                    ajaxFunction: _todolistsService.getAll,
                    inputFilter: function () {
                        debugger;
                        return {
                            filter: $('#TodolistsTableFilter').val(),
                            assignedto: ($("input[type='radio'][name='WorkingDays']:checked").val() == "5" ? $("#assignedTo1").val() : abp.session.userId),
                            status: $("#status").val(),
                            priority: $("#priority").val(),
                            from: $("#From").val(),
                            to: $("#To").val(),
                            title: $("#Title").val(),
                            dueFrom: ($("input[type='radio'][name='WorkingDays']:checked").val() == "2" ? new Date().toJSON().slice(0, 10) : $("input[type='radio'][name='WorkingDays']:checked").val() == "3" ? new Date(new Date().setDate(new Date().getDate() + 1)).toJSON().slice(0, 10) : $("input[type='radio'][name='WorkingDays']:checked").val() == "4" ? new Date(new Date().setDate(new Date().getDate() - new Date().getDay())).toJSON().slice(0, 10) : ""),
                            dueTo: ($("input[type='radio'][name='WorkingDays']:checked").val() == "2" ? new Date().toJSON().slice(0, 10) : $("input[type='radio'][name='WorkingDays']:checked").val() == "3" ? new Date(new Date().setDate(new Date().getDate() + 1)).toJSON().slice(0, 10) : $("input[type='radio'][name='WorkingDays']:checked").val() == "4" ? new Date(new Date().setDate(new Date().getDate() - new Date().getDay() + 6)).toJSON().slice(0, 10) : ""),
                            assignedby: ($("input[type='radio'][name='WorkingDays']:checked").val() == "6" ? abp.session.userId : ""),
                            isCompletedFilter: $('#IsCompletedFilterId').val(),
                            userNameFilter: $('#UserNameFilterId').val()
                        };
                    }
                },
                columnDefs: [
                    {
                        //   width: 120,
                        targets: 6,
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
                                //        window.location = "/App/Todolists/ViewTodolist/" + data.record.todolist.id;
                                //    }
                                //},
                                {
                                    text: app.localize('Edit'),
                                    visible: function (full) {
                                        //   var rev = full.record.assignees.map(function (index, dom) { return index.id })
                                        //  // const toNumbers = rev.map((i) => Number(i));
                                        //  // var cir = rev.split(',');
                                        //   //const toNumbers1 = cir.map((i) => Number(i));
                                        //   //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                                        //   //    alert("hello")
                                        //   //}
                                        //    if ((($.inArray(abp.session.userId, rev) != -1) || full.record.todolist.creatorUserId == abp.session.userId)) {
                                        //        return true
                                        //    }

                                        //    else {
                                        //       return false;
                                        //  }
                                        return _permissions.edit;
                                    },
                                    action: function (full) {
                                        var rev = full.record.assignees.map(function (index, dom) { return index.id })

                                        if ((($.inArray(abp.session.userId, rev) != -1) || full.record.todolist.creatorUserId == abp.session.userId)) {
                                            _createOrEditModal.open({ id: full.record.todolist.id });
                                        }


                                    }
                                },
                                //{
                                //    text: app.localize('History'),
                                //    visible: function () {
                                //        return entityHistoryIsEnabled();
                                //    },
                                //    action: function (data) {
                                //        _entityTypeHistoryModal.open({
                                //            entityTypeFullName: _entityTypeFullName,
                                //            entityId: data.record.todolist.id
                                //        });
                                //    }
                                //},
                                {
                                    text: app.localize('Delete'),
                                    visible: function (full) {
                                        //     var rev = full.record.assignees.map(function (index, dom) { return index.id })

                                        //     if ((($.inArray(abp.session.userId, rev) != -1) || full.record.todolist.creatorUserId == abp.session.userId)) {
                                        //        return true
                                        //    }

                                        //else {
                                        //   return false;
                                        // }
                                        return _permissions.delete;
                                    },
                                    action: function (full) {
                                        var rev = full.record.assignees.map(function (index, dom) { return index.id })

                                        if ((($.inArray(abp.session.userId, rev) != -1) || full.record.todolist.creatorUserId == abp.session.userId)) {
                                            deleteTodolist(full.record.todolist.id);
                                        }

                                    }
                                }]
                        }
                    },
                    {
                        targets: 0,
                        data: "todolist.title",
                        name: "title",
                        render: function (title, type, row, meta) {
                            var rev = row.assignees.map(function (index, dom) { return index.id })

                            if ((($.inArray(abp.session.userId, rev) != -1) || row.todolist.creatorUserId == abp.session.userId)) {
                                return title;
                            }
                            else {
                                if (title != "") {
                                    var encrypted = CryptoJS.AES.encrypt("Message", title);
                                    // alert(encrypted.toString());
                                    return "<span class='text-blur'>" + encrypted + "</span>";
                                }
                                else {
                                    return title;
                                }
                            }
                        }
                    },
                    //{
                    //    targets: 1,
                    //    data: "todolist.description",
                    //    name: "description",
                    //    render: function (description, type, row, meta) {

                    //        var rev = row.assignees.map(function (index, dom) { return index.id })

                    //    if((($.inArray(abp.session.userId, rev) != -1) || row.todolist.creatorUserId == abp.session.userId)) {
                    //            if (description != "") {
                    //                var encrypted = CryptoJS.AES.encrypt("Message", description);
                    //                // alert(encrypted.toString());
                    //                return "<span class='text-blur'>" + encrypted + "</span>";
                    //            }
                    //            else {
                    //                return description;
                    //            }
                    //        }
                    //        else {
                    //            return description;
                    //        }
                    //    }
                    //},
                    {
                        targets: 1,
                        data: "todolist.dueDate",
                        name: "dueDate",
                        render: function (dueDate) {
                            if (dueDate) {
                                return moment.utc(dueDate).local().format('L');

                            }
                            return "";
                        }

                    },
                    {
                        targets: 2,
                        data: "todolist.status",
                        name: "Status",
                        render: function (Status) {
                            if (Status == 1) {
                                return '<span>ðŸ†• New</span>';
                            }
                            if (Status == 2) {
                                return '<span>ðŸƒâ€ In Progress</span>';
                            }
                            if (Status == 3) {
                                return '<span>ðŸš© On Hold</span>';
                            }
                            if (Status == 4) {
                                return '<span>âœ…  Completed</span>';
                            }
                            else {
                                return '<span>â°  Overdue</span>';
                            }


                            //   return Status + " %";
                        }


                    },
                    {
                        targets: 3,
                        data: "todolist.priority",
                        name: "Priority",
                        render: function (Priority) {
                            if (Priority == 1) {
                                return '<span><i style="color: rgb(216, 216, 216)" class="fas fa-flag mr-1"></i> Low</span>';
                            }
                            if (Priority == 2) {
                                return '<span> <i style="color: rgb(111, 221, 255)" class="fas fa-flag mr-1"></i> Medium</span>';
                            }
                            if (Priority == 3) {
                                return '<span> <i style="color: rgb(255, 204, 0)" class="fas fa-flag mr-1"></i>High</span>';
                            }

                            if (Priority == 4) {
                                return '<span> <i style="color: rgb(245, 0, 0)" class="fas fa-flag mr-1"></i>Urgent</span>';
                            }
                            else {
                                return "";
                            }
                            //   return Status + " %";
                        }
                    },


                    {
                        targets: 4,
                        data: "assignees",
                        name: "assignees",
                        orderable: false,
                        render: function (assignees, type, row, meta) {
                            var html = "<div class='dropdown fs-sm d-flex align-items-center'>";
                            var html1 = '<div class="dropdown-menu dropdown-md">' +
                                '<ul class="link-list-opt no-bdr">';
                            var html3 = "";
                            if (assignees.length > 0) {
                                for (var i = 0; i < assignees.length; i++) {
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
                                var profilePicture1 = "/Profile/GetDefaultProfilePicture";
                                html += '<a href="#" class="btn-m-s"><img src = "' + profilePicture1 + '" class="profile-image-sm rounded-circle">  </a >';
                                return html;

                            }

                        }


                    },
                    {
                        targets: 5,
                        data: "todolist.progress",
                        name: "progress",
                        render: function (progress) {
                            if (progress) {
                                return "<small class='mb-1 d-block'></small><div class='progress '><div class='progress-bar bg-primary' role='progressbar' style='width:" + progress + "%;' aria-valuenow='" + progress + "' aria-valuemin='0' aria-valuemax='100'>" + progress + "%</div></div>";
                                //   return Status + " %";
                            }

                            return "<small class='mb-1 d-block'></small><div class='progress ' data-progressbar-value='0'><div class='progress-bar bg-primary'></div></div>";
                        }
                    },
                    //    {
                    //        targets: 7,
                    //        data: "todolist.isCompleted",
                    //        name: "isCompleted",
                    //        render: function (isCompleted) {
                    //            if (isCompleted) {
                    //                return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
                    //            }
                    //            return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
                    //        }

                    ////    },
                ]
            });

            var _createOrEditModal = new app.XLModalManager({
                viewUrl: abp.appPath + 'App/Todolists/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditTaskModal'
            });

            var _viewTodolistModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/Todolists/ViewSubTasklist',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_SubTaskModal.js',
                modalClass: 'SubTaskModal'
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
            function formatState(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId = (state.element.title == "" ? null : state.element.title)
                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

                var $state = $(
                    '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
                );
                return $state;

            }
            function formatState2(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId = (state.element.title == "" ? null : state.element.title)
                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

                var $state = $(
                    '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
                );
                return $state;

            }


            $(document).on('click', '.fav', function () {

                _todolistsService.updateFavorite({
                    id: this.id,
                    favorite: true
                }).done(function () {
                    //   abp.event.trigger('app.createOrEditFormBuilderModalSaved');
                    abp.event.trigger('app.UpdateKanbanBoard');


                }).always(function () {

                });
            });

            $(document).on('click', '.mysub', function () {

                $("#SubTaskId").val(this.id);
                _viewTodolistModal.open();

            });
            $(document).on('click', '.myimg', function () {

                $("#ImgTaskId").val(this.id);
                _addImageModal.open();

            });




            $(document).on('click', '.notfav', function () {

                _todolistsService.updateFavorite({
                    id: this.id,
                    favorite: false
                }).done(function () {
                    //   abp.event.trigger('app.createOrEditFormBuilderModalSaved');
                    abp.event.trigger('app.UpdateKanbanBoard');


                }).always(function () {

                });
            });

            var _OpenAIModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/Todolists/GetPrioritizeModal',
                modalClass: 'OpenAIModal'
            });

            $(document).on("click", ".AIbutton1", function (e) {
                _OpenAIModal.open();

                var source = new EventSource(abp.appPath + "App/Todolists/GetPriority");

                source.onmessage = function (event) {
                    debugger;
                    if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {
                        source.close(); // stop retry
                    }
                    if (event.data == ":") {
                        CKEDITOR.instances['Summary'].insertHtml(event.data)

                        //  CKEDITOR.instances['Summary'].insertHtml("<br>");
                        CKEDITOR.instances['Summary'].insertHtml("<br>");

                    }
                    //else if (event.data.indexOf("Recomme") != -1) {
                    //    CKEDITOR.instances['Summary'].insertHtml("<br>");
                    //    CKEDITOR.instances['Summary'].insertHtml("<br>");

                    //    CKEDITOR.instances['Summary'].insertHtml(event.data)

                    //}
                    //else if ($.isNumeric(event.data)) {
                    //    CKEDITOR.instances['Summary'].insertHtml("<br>");

                    //    CKEDITOR.instances['Summary'].insertHtml(event.data)

                    //}
                    else if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {

                    }
                    else {
                        CKEDITOR.instances['Summary'].insertHtml(event.data)

                    }

                    //                     var e = CKEDITOR.instances['Summary'];
                    //  if(e){
                    //       e.value += event.data;
                    // }
                    // document.getElementById("Summary").innerHTML+=e.data 

                }




            });

            $("#assignedTo1").select2({
                templateResult: formatState,
                templateSelection: formatState

            });
            $("#Assignedby").select2({
                templateResult: formatState,
                templateSelection: formatState

            });


            function formatState1(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId;
                if (state.id == 1) {
                    profileId = '<span>ðŸ†• ' + state.text + '</span>'

                }
                else if (state.id == 2) {
                    profileId = '<span>ðŸƒâ€ ' + state.text + '</span>'

                }
                else if (state.id == 3) {
                    profileId = '<span>ðŸš© ' + state.text + '</span>'

                }
                else if (state.id == 4) {
                    profileId = '<span>âœ…  ' + state.text + '</span>'

                }
                else {

                    profileId = '<span>â°  ' + state.text + '</span>';

                }

                var $state = $(
                    profileId
                );
                return $state;

            }

            $("#status").select2({
                templateResult: formatState1,
                templateSelection: formatState1,

            });

            function formatState2(state) {
                if (!state.id) {
                    return state.text;
                }
                debugger;
                var profileId;
                if (state.id == 1) {
                    profileId = '<span><i style="color: rgb(216, 216, 216)" class="fas fa-flag mr-1"></i> ' + state.text + '</span>'

                }
                else if (state.id == 2) {
                    profileId = '<span> <i style="color: rgb(111, 221, 255)" class="fas fa-flag mr-1"></i>' + state.text + '</span>'

                }
                else if (state.id == 3) {
                    profileId = '<span> <i style="color: rgb(255, 204, 0)" class="fas fa-flag mr-1"></i>' + state.text + '</span>'

                }
                else if (state.id == 4) {
                    profileId = '<span> <i style="color: rgb(245, 0, 0)" class="fas fa-flag mr-1"></i>' + state.text + '</span>'

                }



                var $state = $(
                    profileId
                );
                return $state;

            }

            $("#priority").select2({
                templateResult: formatState2,
                templateSelection: formatState2,
            });
            function getTodolists() {
                dataTable.ajax.reload();
            }

            $(document).on("change", "input[type='radio'][name='WorkingDays']", function () {
                debugger;
                var Kdata;
                if (this.value == 1) {
                    dataTable.ajax.reload();
                    debugger;
                    abp.ui.setBusy();

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Todolists/GetTasks',
                        dataType: "json",
                        traditional: true,
                        async: false,
                        // contentType: "application/json; charset=utf-8",
                        data: { Assignedto: abp.session.userId },
                        success: function (data) {
                            debugger;
                            abp.ui.clearBusy();
                            // var array = JSON.parse(@Newtonsoft.Json.JsonConvert.SerializeObject('+data+')'.replace(/&quot;/g, "\""));
                            $("[data-kanban-container]").html("")
                            //  Kdata = JSON.parse(data.result);
                            Kdata = JSON.parse(data.result);
                            //   Kdata = JSON.parse(Kdata);
                            // Activity = [];

                            //for (i in data.result) {
                            //    var json = {};
                            //    json["id"] = data.result[i].id;
                            //    json["title"] = data.result[i].title;
                            //    for (j in data.result[i].item) {
                            //        var json2 = {};
                            //        json2["id"] = data.result[i].item[j].id;
                            //        json2["title"] = data.result[i].item[j].title;
                            //        json2["userId"] = data.result[i].item[j].UserId;
                            //        Activity.push(json2);

                            //    }
                            //    json["item"] = Activity;
                            //    Kdata.push(json);
                            //}

                        },
                        error: function (data) {
                            abp.ui.clearBusy();

                        },
                    });

                    var kanban = new jKanban({
                        element: '[data-kanban-container]',
                        gutter: '1rem',
                        dragItems: true,                                         // if false, all items are not draggable
                        dragBoards: false,
                        addItemButton: false,
                        buttonContent: '+',
                        buttonClick: function (el, boardId) {
                            debugger;
                            console.log(el);
                            console.log(boardId);
                            // create a form to enter element
                            //  var formItem = document.createElement("form");
                            //formItem.setAttribute("class", "itemform");
                            //formItem.innerHTML =
                            //    '<div class="form-group"><textarea class="form-control" rows="2" autofocus></textarea></div><div class="form-group"><button type="submit" class="btn btn-primary btn-xs pull-right">Submit</button><button type="button" id="CancelBtn" class="btn btn-default btn-xs pull-right">Cancel</button></div>';
                            //kanban.addForm(boardId, formItem);
                            //formItem.addEventListener("submit", function (e) {
                            //    e.preventDefault();
                            //    var text = e.target[0].value;
                            //    kanban.addElement(boardId, {
                            //        title: text
                            //    });
                            //    formItem.parentNode.removeChild(formItem);
                            //});
                            //document.getElementById("CancelBtn").onclick = function () {
                            //    formItem.parentNode.removeChild(formItem);
                            //};
                        },
                        //click: function (el) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))
                        //    var data1 = parseInt(el.getAttribute('data-userid'))

                        //    if (data == abp.session.userId || data1 == abp.session.userId)
                        //        _createOrEditModal.open({ id: el.getAttribute('data-eid') });

                        //},
                        //context: function (el, event) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))

                        //    if (data == abp.session.userId)
                        //        deleteTodolist(el.getAttribute('data-eid'))

                        //},

                        dragEl: function (el, source) {
                            //  when an item is dragging
                            document.addEventListener('mousemove', globalIsDraggingHandler);
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id");
                            var subtaskcount = parseInt(el.getAttribute('data-subtaskcount'))
                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                            const toNumbers = str.map((i) => Number(i));
                            if ((toNumbers.indexOf(abp.session.userId) == -1) || subtaskcount > 0) {
                                kanban.drake.cancel(true);
                            }
                        },

                        dragendEl: function (el) {
                            debugger;

                            // when an item stops dragging
                            //  var data = parseInt(el.getAttribute('data-userid'))
                            //  if (data == abp.session.userId)
                            document.removeEventListener('mousemove', globalIsDraggingHandler);

                        },

                        dropEl: function (el, target, source, sibling) {
                            // when an item is dropped
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                                targetId = $(target).closest("div.kanban-board").attr("data-id");
                            var data = parseInt(el.getAttribute('data-userid'));
                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));
                            var subtaskcount = parseInt(el.getAttribute('data-subtaskcount'))

                            const toNumbers = str.map((i) => Number(i));
                            var id = el.getAttribute('data-eid');
                            if (targetId == "5" || (targetId == "4" && subtaskcount > 0)) {
                                kanban.drake.cancel(true);
                            }

                            else if ((toNumbers.indexOf(abp.session.userId) > -1) || CreatorId == abp.session.userId) {
                                _todolistsService.update({
                                    id: id,
                                    status: targetId
                                }).done(function (data) {
                                    abp.notify.success(app.localize('SavedSuccessfully'));
                                    debugger;
                                    abp.event.trigger('app.UpdateTodoVC', { TaskId: id, ModuleId: 10 });
                                    // Trigger kanban board update after successful drop
                                    setTimeout(function () {
                                        abp.event.trigger('app.UpdateKanbanBoard');
                                    }, 100);


                                }).always(function () {
                                    abp.ui.clearBusy();
                                });
                            }

                        },

                        dragBoard: function (el, source) {
                            // when a board is dragging
                        },

                        dragendBoard: function (el) {
                            // when a board stops dragging
                        },
                        boards: Kdata

                    });

                    var x = document.getElementsByClassName("kanban-container");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " full-height");
                    }

                    var x = document.getElementsByClassName("kanban-board");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " board-full-height");
                    }

                    var x = document.getElementsByClassName("kanban-drag");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " drag-full-height");
                    }
                    const kanbanHeight = kanbanEl.getAttribute('data-kt-jkanban-height');

                    const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                    allBoards.forEach(board => {
                        board.style.maxHeight = kanbanHeight + 'px';
                    });

                    const isDragging = (e) => {
                        const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                        allBoards.forEach(board => {
                            // Get inner item element
                            const dragItem = board.querySelector('.gu-transit');

                            // Stop drag on inactive board
                            if (!dragItem) {
                                return;
                            }

                            // Get jKanban drag container
                            const containerRect = board.getBoundingClientRect();

                            // Get inner item size
                            const itemSize = dragItem.offsetHeight;

                            // Get dragging element position
                            const dragMirror = document.querySelector('.gu-mirror');
                            const mirrorRect = dragMirror.getBoundingClientRect();

                            // Calculate drag element vs jKanban container
                            const topDiff = mirrorRect.top - containerRect.top;
                            const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                            // Scroll container
                            if (topDiff <= itemSize) {
                                // Scroll up if item at top of container
                                board.scroll({
                                    top: board.scrollTop - 3,
                                });
                            } else if (bottomDiff <= itemSize) {
                                // Scroll down if item at bottom of container
                                board.scroll({
                                    top: board.scrollTop + 3,
                                });
                            } else {
                                // Stop scroll if item in middle of container
                                board.scroll({
                                    top: board.scrollTop,
                                });
                            }
                        });
                    }
                }
                else if (this.value == 2) {
                    debugger;
                    dataTable.ajax.reload();
                    abp.ui.setBusy();

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Todolists/GetTasks',
                        dataType: "json",
                        traditional: true,
                        async: false,
                        // contentType: "application/json; charset=utf-8",
                        data: { DueFrom: new Date().toJSON().slice(0, 10), DueTo: new Date().toJSON().slice(0, 10), Assignedto: abp.session.userId },
                        success: function (data) {
                            debugger;
                            abp.ui.clearBusy();
                            // var array = JSON.parse(@Newtonsoft.Json.JsonConvert.SerializeObject('+data+')'.replace(/&quot;/g, "\""));
                            $("[data-kanban-container]").html("")
                            //  Kdata = JSON.parse(data.result);
                            Kdata = JSON.parse(data.result);
                            //   Kdata = JSON.parse(Kdata);
                            // Activity = [];

                            //for (i in data.result) {
                            //    var json = {};
                            //    json["id"] = data.result[i].id;
                            //    json["title"] = data.result[i].title;
                            //    for (j in data.result[i].item) {
                            //        var json2 = {};
                            //        json2["id"] = data.result[i].item[j].id;
                            //        json2["title"] = data.result[i].item[j].title;
                            //        json2["userId"] = data.result[i].item[j].UserId;
                            //        Activity.push(json2);

                            //    }
                            //    json["item"] = Activity;
                            //    Kdata.push(json);
                            //}

                        },
                        error: function (data) {
                            abp.ui.clearBusy();

                        },
                    });

                    var kanban = new jKanban({
                        element: '[data-kanban-container]',
                        gutter: '1rem',
                        dragItems: true,                                         // if false, all items are not draggable
                        dragBoards: false,
                        addItemButton: false,
                        buttonContent: '+',
                        buttonClick: function (el, boardId) {
                            debugger;
                            console.log(el);
                            console.log(boardId);
                            // create a form to enter element
                            //  var formItem = document.createElement("form");
                            //formItem.setAttribute("class", "itemform");
                            //formItem.innerHTML =
                            //    '<div class="form-group"><textarea class="form-control" rows="2" autofocus></textarea></div><div class="form-group"><button type="submit" class="btn btn-primary btn-xs pull-right">Submit</button><button type="button" id="CancelBtn" class="btn btn-default btn-xs pull-right">Cancel</button></div>';
                            //kanban.addForm(boardId, formItem);
                            //formItem.addEventListener("submit", function (e) {
                            //    e.preventDefault();
                            //    var text = e.target[0].value;
                            //    kanban.addElement(boardId, {
                            //        title: text
                            //    });
                            //    formItem.parentNode.removeChild(formItem);
                            //});
                            //document.getElementById("CancelBtn").onclick = function () {
                            //    formItem.parentNode.removeChild(formItem);
                            //};
                        },
                        //click: function (el) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))
                        //    var data1 = parseInt(el.getAttribute('data-userid'))

                        //    if (data == abp.session.userId || data1 == abp.session.userId)
                        //        _createOrEditModal.open({ id: el.getAttribute('data-eid') });

                        //},
                        //context: function (el, event) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))

                        //    if (data == abp.session.userId)
                        //        deleteTodolist(el.getAttribute('data-eid'))

                        //},

                        dragEl: function (el, source) {
                            //  when an item is dragging
                            document.addEventListener('mousemove', globalIsDraggingHandler);
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id");

                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                            const toNumbers = str.map((i) => Number(i));
                            if ((toNumbers.indexOf(abp.session.userId) == -1)) {
                                kanban.drake.cancel(true);
                            }
                        },

                        dragendEl: function (el) {
                            debugger;

                            // when an item stops dragging
                            //  var data = parseInt(el.getAttribute('data-userid'))
                            //  if (data == abp.session.userId)
                            document.removeEventListener('mousemove', globalIsDraggingHandler);

                        },

                        dropEl: function (el, target, source, sibling) {
                            // when an item is dropped
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                                targetId = $(target).closest("div.kanban-board").attr("data-id");
                            var data = parseInt(el.getAttribute('data-userid'));
                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                            const toNumbers = str.map((i) => Number(i));
                            var id = el.getAttribute('data-eid');
                            if (targetId == "5") {
                                kanban.drake.cancel(true);
                            }

                            else if ((toNumbers.indexOf(abp.session.userId) > -1) || CreatorId == abp.session.userId) {
                                _todolistsService.update({
                                    id: id,
                                    status: targetId
                                }).done(function (data) {
                                    abp.notify.success(app.localize('SavedSuccessfully'));
                                    debugger;
                                    abp.event.trigger('app.UpdateTodoVC', { TaskId: id, ModuleId: 10 });
                                    // Trigger kanban board update after successful drop
                                    setTimeout(function () {
                                        abp.event.trigger('app.UpdateKanbanBoard');
                                    }, 100);


                                }).always(function () {
                                    abp.ui.clearBusy();
                                });
                            }

                        },

                        dragBoard: function (el, source) {
                            // when a board is dragging
                        },

                        dragendBoard: function (el) {
                            // when a board stops dragging
                        },
                        boards: Kdata

                    });
                    var x = document.getElementsByClassName("kanban-container");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " full-height");
                    }

                    var x = document.getElementsByClassName("kanban-board");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " board-full-height");
                    }

                    var x = document.getElementsByClassName("kanban-drag");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " drag-full-height");
                    }
                    const kanbanHeight = kanbanEl.getAttribute('data-kt-jkanban-height');

                    const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                    allBoards.forEach(board => {
                        board.style.maxHeight = kanbanHeight + 'px';
                    });

                    const isDragging = (e) => {
                        const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                        allBoards.forEach(board => {
                            // Get inner item element
                            const dragItem = board.querySelector('.gu-transit');

                            // Stop drag on inactive board
                            if (!dragItem) {
                                return;
                            }

                            // Get jKanban drag container
                            const containerRect = board.getBoundingClientRect();

                            // Get inner item size
                            const itemSize = dragItem.offsetHeight;

                            // Get dragging element position
                            const dragMirror = document.querySelector('.gu-mirror');
                            const mirrorRect = dragMirror.getBoundingClientRect();

                            // Calculate drag element vs jKanban container
                            const topDiff = mirrorRect.top - containerRect.top;
                            const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                            // Scroll container
                            if (topDiff <= itemSize) {
                                // Scroll up if item at top of container
                                board.scroll({
                                    top: board.scrollTop - 3,
                                });
                            } else if (bottomDiff <= itemSize) {
                                // Scroll down if item at bottom of container
                                board.scroll({
                                    top: board.scrollTop + 3,
                                });
                            } else {
                                // Stop scroll if item in middle of container
                                board.scroll({
                                    top: board.scrollTop,
                                });
                            }
                        });
                    }
                }
                else if (this.value == 3) {
                    debugger;
                    dataTable.ajax.reload();
                    var date = new Date();
                    date.setDate(date.getDate() + 1);
                    abp.ui.setBusy();

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Todolists/GetTasks',
                        dataType: "json",
                        traditional: true,
                        async: false,
                        // contentType: "application/json; charset=utf-8",
                        data: { DueFrom: date.toJSON().slice(0, 10), DueTo: date.toJSON().slice(0, 10), Assignedto: abp.session.userId },
                        success: function (data) {
                            debugger;
                            abp.ui.clearBusy();
                            // var array = JSON.parse(@Newtonsoft.Json.JsonConvert.SerializeObject('+data+')'.replace(/&quot;/g, "\""));
                            $("[data-kanban-container]").html("")
                            //  Kdata = JSON.parse(data.result);
                            Kdata = JSON.parse(data.result);
                            //   Kdata = JSON.parse(Kdata);
                            // Activity = [];

                            //for (i in data.result) {
                            //    var json = {};
                            //    json["id"] = data.result[i].id;
                            //    json["title"] = data.result[i].title;
                            //    for (j in data.result[i].item) {
                            //        var json2 = {};
                            //        json2["id"] = data.result[i].item[j].id;
                            //        json2["title"] = data.result[i].item[j].title;
                            //        json2["userId"] = data.result[i].item[j].UserId;
                            //        Activity.push(json2);

                            //    }
                            //    json["item"] = Activity;
                            //    Kdata.push(json);
                            //}

                        },
                        error: function (data) {
                            abp.ui.clearBusy();

                        },
                    });

                    var kanban = new jKanban({
                        element: '[data-kanban-container]',
                        gutter: '1rem',
                        dragItems: true,                                         // if false, all items are not draggable
                        dragBoards: false,
                        addItemButton: false,
                        buttonContent: '+',
                        buttonClick: function (el, boardId) {
                            debugger;
                            console.log(el);
                            console.log(boardId);
                            // create a form to enter element
                            //  var formItem = document.createElement("form");
                            //formItem.setAttribute("class", "itemform");
                            //formItem.innerHTML =
                            //    '<div class="form-group"><textarea class="form-control" rows="2" autofocus></textarea></div><div class="form-group"><button type="submit" class="btn btn-primary btn-xs pull-right">Submit</button><button type="button" id="CancelBtn" class="btn btn-default btn-xs pull-right">Cancel</button></div>';
                            //kanban.addForm(boardId, formItem);
                            //formItem.addEventListener("submit", function (e) {
                            //    e.preventDefault();
                            //    var text = e.target[0].value;
                            //    kanban.addElement(boardId, {
                            //        title: text
                            //    });
                            //    formItem.parentNode.removeChild(formItem);
                            //});
                            //document.getElementById("CancelBtn").onclick = function () {
                            //    formItem.parentNode.removeChild(formItem);
                            //};
                        },
                        //click: function (el) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))
                        //    var data1 = parseInt(el.getAttribute('data-userid'))

                        //    if (data == abp.session.userId || data1 == abp.session.userId)
                        //        _createOrEditModal.open({ id: el.getAttribute('data-eid') });

                        //},
                        //context: function (el, event) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))

                        //    if (data == abp.session.userId)
                        //        deleteTodolist(el.getAttribute('data-eid'))

                        //},
                        connectionAdded: function (sourceId, targetId, type) {
                            console.log(`Connection added: ${sourceId} -> ${targetId} (${type})`);
                        },
                        connectionRemoved: function (sourceId, targetId) {
                            console.log(`Connection removed: ${sourceId} -> ${targetId}`);
                        },
                        connectionsShown: function (shown) {
                            console.log(`Connections ${shown ? 'shown' : 'hidden'}`);
                        },
                        dragEl: function (el, source) {
                            //  when an item is dragging
                            document.addEventListener('mousemove', globalIsDraggingHandler);
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id");

                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                            const toNumbers = str.map((i) => Number(i));
                            if ((toNumbers.indexOf(abp.session.userId) == -1)) {
                                kanban.drake.cancel(true);
                            }
                        },

                        dragendEl: function (el) {
                            debugger;

                            // when an item stops dragging
                            //  var data = parseInt(el.getAttribute('data-userid'))
                            //  if (data == abp.session.userId)
                            document.removeEventListener('mousemove', globalIsDraggingHandler);

                        },

                        dropEl: function (el, target, source, sibling) {
                            // when an item is dropped
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                                targetId = $(target).closest("div.kanban-board").attr("data-id");
                            var data = parseInt(el.getAttribute('data-userid'));
                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                            const toNumbers = str.map((i) => Number(i));
                            var id = el.getAttribute('data-eid');
                            if (targetId == "5") {
                                kanban.drake.cancel(true);
                            }

                            else if ((toNumbers.indexOf(abp.session.userId) > -1) || CreatorId == abp.session.userId) {
                                _todolistsService.update({
                                    id: id,
                                    status: targetId
                                }).done(function (data) {
                                    abp.notify.success(app.localize('SavedSuccessfully'));
                                    debugger;
                                    abp.event.trigger('app.UpdateTodoVC', { TaskId: id, ModuleId: 10 });
                                    // Trigger kanban board update after successful drop
                                    setTimeout(function () {
                                        abp.event.trigger('app.UpdateKanbanBoard');
                                    }, 100);


                                }).always(function () {
                                    abp.ui.clearBusy();
                                });
                            }

                        },

                        dragBoard: function (el, source) {
                            // when a board is dragging
                        },

                        dragendBoard: function (el) {
                            // when a board stops dragging
                        },
                        boards: Kdata

                    });

                    var x = document.getElementsByClassName("kanban-container");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " full-height");
                    }

                    var x = document.getElementsByClassName("kanban-board");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " board-full-height");
                    }

                    var x = document.getElementsByClassName("kanban-drag");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " drag-full-height");
                    }
                    const kanbanHeight = kanbanEl.getAttribute('data-kt-jkanban-height');

                    const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                    allBoards.forEach(board => {
                        board.style.maxHeight = kanbanHeight + 'px';
                    });

                    const isDragging = (e) => {
                        const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                        allBoards.forEach(board => {
                            // Get inner item element
                            const dragItem = board.querySelector('.gu-transit');

                            // Stop drag on inactive board
                            if (!dragItem) {
                                return;
                            }

                            // Get jKanban drag container
                            const containerRect = board.getBoundingClientRect();

                            // Get inner item size
                            const itemSize = dragItem.offsetHeight;

                            // Get dragging element position
                            const dragMirror = document.querySelector('.gu-mirror');
                            const mirrorRect = dragMirror.getBoundingClientRect();

                            // Calculate drag element vs jKanban container
                            const topDiff = mirrorRect.top - containerRect.top;
                            const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                            // Scroll container
                            if (topDiff <= itemSize) {
                                // Scroll up if item at top of container
                                board.scroll({
                                    top: board.scrollTop - 3,
                                });
                            } else if (bottomDiff <= itemSize) {
                                // Scroll down if item at bottom of container
                                board.scroll({
                                    top: board.scrollTop + 3,
                                });
                            } else {
                                // Stop scroll if item in middle of container
                                board.scroll({
                                    top: board.scrollTop,
                                });
                            }
                        });
                    }
                }
                else if (this.value == 4) {
                    debugger;
                    dataTable.ajax.reload();
                    const today = new Date();

                    // âœ… Get the first day of the current week (Sunday)
                    const firstDay = new Date(
                        today.setDate(today.getDate() - today.getDay()),
                    );

                    // âœ… Get the last day of the current week (Saturday)
                    const lastDay = new Date(
                        today.setDate(today.getDate() - today.getDay() + 6),
                    );
                    abp.ui.setBusy();

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Todolists/GetTasks',
                        dataType: "json",
                        traditional: true,
                        async: false,
                        // contentType: "application/json; charset=utf-8",
                        data: { DueFrom: firstDay.toJSON().slice(0, 10), DueTo: lastDay.toJSON().slice(0, 10), Assignedto: abp.session.userId },
                        success: function (data) {
                            debugger;
                            abp.ui.clearBusy();
                            // var array = JSON.parse(@Newtonsoft.Json.JsonConvert.SerializeObject('+data+')'.replace(/&quot;/g, "\""));
                            $("[data-kanban-container]").html("")
                            //  Kdata = JSON.parse(data.result);
                            Kdata = JSON.parse(data.result);
                            //   Kdata = JSON.parse(Kdata);
                            // Activity = [];

                            //for (i in data.result) {
                            //    var json = {};
                            //    json["id"] = data.result[i].id;
                            //    json["title"] = data.result[i].title;
                            //    for (j in data.result[i].item) {
                            //        var json2 = {};
                            //        json2["id"] = data.result[i].item[j].id;
                            //        json2["title"] = data.result[i].item[j].title;
                            //        json2["userId"] = data.result[i].item[j].UserId;
                            //        Activity.push(json2);

                            //    }
                            //    json["item"] = Activity;
                            //    Kdata.push(json);
                            //}

                        },
                        error: function (data) {
                            abp.ui.clearBusy();

                        },
                    });

                    var kanban = new jKanban({
                        element: '[data-kanban-container]',
                        gutter: '1rem',
                        dragItems: true,                                         // if false, all items are not draggable
                        dragBoards: false,
                        addItemButton: false,
                        buttonContent: '+',
                        buttonClick: function (el, boardId) {
                            debugger;
                            console.log(el);
                            console.log(boardId);
                            // create a form to enter element
                            //  var formItem = document.createElement("form");
                            //formItem.setAttribute("class", "itemform");
                            //formItem.innerHTML =
                            //    '<div class="form-group"><textarea class="form-control" rows="2" autofocus></textarea></div><div class="form-group"><button type="submit" class="btn btn-primary btn-xs pull-right">Submit</button><button type="button" id="CancelBtn" class="btn btn-default btn-xs pull-right">Cancel</button></div>';
                            //kanban.addForm(boardId, formItem);
                            //formItem.addEventListener("submit", function (e) {
                            //    e.preventDefault();
                            //    var text = e.target[0].value;
                            //    kanban.addElement(boardId, {
                            //        title: text
                            //    });
                            //    formItem.parentNode.removeChild(formItem);
                            //});
                            //document.getElementById("CancelBtn").onclick = function () {
                            //    formItem.parentNode.removeChild(formItem);
                            //};
                        },
                        //click: function (el) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))
                        //    var data1 = parseInt(el.getAttribute('data-userid'))

                        //    if (data == abp.session.userId || data1 == abp.session.userId)
                        //        _createOrEditModal.open({ id: el.getAttribute('data-eid') });

                        //},
                        //context: function (el, event) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))

                        //    if (data == abp.session.userId)
                        //        deleteTodolist(el.getAttribute('data-eid'))

                        //},

                        dragEl: function (el, source) {
                            //  when an item is dragging
                            document.addEventListener('mousemove', globalIsDraggingHandler);
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id");

                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                            const toNumbers = str.map((i) => Number(i));
                            if ((toNumbers.indexOf(abp.session.userId) == -1)) {
                                kanban.drake.cancel(true);
                            }
                        },

                        dragendEl: function (el) {
                            debugger;

                            // when an item stops dragging
                            //  var data = parseInt(el.getAttribute('data-userid'))
                            //  if (data == abp.session.userId)
                            document.removeEventListener('mousemove', globalIsDraggingHandler);

                        },

                        dropEl: function (el, target, source, sibling) {
                            // when an item is dropped
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                                targetId = $(target).closest("div.kanban-board").attr("data-id");
                            var data = parseInt(el.getAttribute('data-userid'));
                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                            const toNumbers = str.map((i) => Number(i));
                            var id = el.getAttribute('data-eid');
                            if (targetId == "5") {
                                kanban.drake.cancel(true);
                            }

                            else if ((toNumbers.indexOf(abp.session.userId) > -1) || CreatorId == abp.session.userId) {
                                _todolistsService.update({
                                    id: id,
                                    status: targetId
                                }).done(function (data) {
                                    abp.notify.success(app.localize('SavedSuccessfully'));
                                    debugger;
                                    abp.event.trigger('app.UpdateTodoVC', { TaskId: id, ModuleId: 10 });
                                    // Trigger kanban board update after successful drop
                                    setTimeout(function () {
                                        abp.event.trigger('app.UpdateKanbanBoard');
                                    }, 100);


                                }).always(function () {
                                    abp.ui.clearBusy();
                                });
                            }

                        },

                        dragBoard: function (el, source) {
                            // when a board is dragging
                        },

                        dragendBoard: function (el) {
                            // when a board stops dragging
                        },
                        boards: Kdata

                    });

                    var x = document.getElementsByClassName("kanban-container");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " full-height");
                    }

                    var x = document.getElementsByClassName("kanban-board");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " board-full-height");
                    }

                    var x = document.getElementsByClassName("kanban-drag");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " drag-full-height");
                    }
                    const kanbanHeight = kanbanEl.getAttribute('data-kt-jkanban-height');

                    const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                    allBoards.forEach(board => {
                        board.style.maxHeight = kanbanHeight + 'px';
                    });

                    const isDragging = (e) => {
                        const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                        allBoards.forEach(board => {
                            // Get inner item element
                            const dragItem = board.querySelector('.gu-transit');

                            // Stop drag on inactive board
                            if (!dragItem) {
                                return;
                            }

                            // Get jKanban drag container
                            const containerRect = board.getBoundingClientRect();

                            // Get inner item size
                            const itemSize = dragItem.offsetHeight;

                            // Get dragging element position
                            const dragMirror = document.querySelector('.gu-mirror');
                            const mirrorRect = dragMirror.getBoundingClientRect();

                            // Calculate drag element vs jKanban container
                            const topDiff = mirrorRect.top - containerRect.top;
                            const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                            // Scroll container
                            if (topDiff <= itemSize) {
                                // Scroll up if item at top of container
                                board.scroll({
                                    top: board.scrollTop - 3,
                                });
                            } else if (bottomDiff <= itemSize) {
                                // Scroll down if item at bottom of container
                                board.scroll({
                                    top: board.scrollTop + 3,
                                });
                            } else {
                                // Stop scroll if item in middle of container
                                board.scroll({
                                    top: board.scrollTop,
                                });
                            }
                        });
                    }
                }
                else if (this.value == 6) {
                    dataTable.ajax.reload();
                    abp.ui.setBusy();

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Todolists/GetTasks',
                        dataType: "json",
                        traditional: true,
                        async: false,
                        // contentType: "application/json; charset=utf-8",
                        data: { Assignedby: abp.session.userId },
                        success: function (data) {
                            debugger;
                            abp.ui.clearBusy();
                            // var array = JSON.parse(@Newtonsoft.Json.JsonConvert.SerializeObject('+data+')'.replace(/&quot;/g, "\""));
                            $("[data-kanban-container]").html("")
                            //  Kdata = JSON.parse(data.result);
                            Kdata = JSON.parse(data.result);
                            //   Kdata = JSON.parse(Kdata);
                            // Activity = [];

                            //for (i in data.result) {
                            //    var json = {};
                            //    json["id"] = data.result[i].id;
                            //    json["title"] = data.result[i].title;
                            //    for (j in data.result[i].item) {
                            //        var json2 = {};
                            //        json2["id"] = data.result[i].item[j].id;
                            //        json2["title"] = data.result[i].item[j].title;
                            //        json2["userId"] = data.result[i].item[j].UserId;
                            //        Activity.push(json2);

                            //    }
                            //    json["item"] = Activity;
                            //    Kdata.push(json);
                            //}

                        },
                        error: function (data) {
                            abp.ui.clearBusy();

                        },
                    });

                    var kanban = new jKanban({
                        element: '[data-kanban-container]',
                        gutter: '1rem',
                        dragItems: true,                                         // if false, all items are not draggable
                        dragBoards: false,
                        addItemButton: false,
                        buttonContent: '+',
                        buttonClick: function (el, boardId) {
                            debugger;
                            console.log(el);
                            console.log(boardId);
                            // create a form to enter element
                            //  var formItem = document.createElement("form");
                            //formItem.setAttribute("class", "itemform");
                            //formItem.innerHTML =
                            //    '<div class="form-group"><textarea class="form-control" rows="2" autofocus></textarea></div><div class="form-group"><button type="submit" class="btn btn-primary btn-xs pull-right">Submit</button><button type="button" id="CancelBtn" class="btn btn-default btn-xs pull-right">Cancel</button></div>';
                            //kanban.addForm(boardId, formItem);
                            //formItem.addEventListener("submit", function (e) {
                            //    e.preventDefault();
                            //    var text = e.target[0].value;
                            //    kanban.addElement(boardId, {
                            //        title: text
                            //    });
                            //    formItem.parentNode.removeChild(formItem);
                            //});
                            //document.getElementById("CancelBtn").onclick = function () {
                            //    formItem.parentNode.removeChild(formItem);
                            //};
                        },
                        //click: function (el) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))
                        //    var data1 = parseInt(el.getAttribute('data-userid'))

                        //    if (data == abp.session.userId || data1 == abp.session.userId)
                        //        _createOrEditModal.open({ id: el.getAttribute('data-eid') });

                        //},
                        //context: function (el, event) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))

                        //    if (data == abp.session.userId)
                        //        deleteTodolist(el.getAttribute('data-eid'))

                        //},

                        dragEl: function (el, source) {
                            //  when an item is dragging
                            document.addEventListener('mousemove', globalIsDraggingHandler);
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id");

                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                            const toNumbers = str.map((i) => Number(i));
                            if ((toNumbers.indexOf(abp.session.userId) == -1)) {
                                kanban.drake.cancel(true);
                            }
                        },

                        dragendEl: function (el) {
                            debugger;

                            // when an item stops dragging
                            //  var data = parseInt(el.getAttribute('data-userid'))
                            //  if (data == abp.session.userId)
                            document.removeEventListener('mousemove', globalIsDraggingHandler);

                        },

                        dropEl: function (el, target, source, sibling) {
                            // when an item is dropped
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                                targetId = $(target).closest("div.kanban-board").attr("data-id");
                            var data = parseInt(el.getAttribute('data-userid'));
                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                            const toNumbers = str.map((i) => Number(i));
                            var id = el.getAttribute('data-eid');
                            if (targetId == "5") {
                                kanban.drake.cancel(true);
                            }

                            else if ((toNumbers.indexOf(abp.session.userId) > -1) || CreatorId == abp.session.userId) {
                                _todolistsService.update({
                                    id: id,
                                    status: targetId
                                }).done(function (data) {
                                    abp.notify.success(app.localize('SavedSuccessfully'));
                                    debugger;
                                    abp.event.trigger('app.UpdateTodoVC', { TaskId: id, ModuleId: 10 });
                                    // Trigger kanban board update after successful drop
                                    setTimeout(function () {
                                        abp.event.trigger('app.UpdateKanbanBoard');
                                    }, 100);


                                }).always(function () {
                                    abp.ui.clearBusy();
                                });
                            }

                        },

                        dragBoard: function (el, source) {
                            // when a board is dragging
                        },

                        dragendBoard: function (el) {
                            // when a board stops dragging
                        },
                        boards: Kdata

                    });

                    var x = document.getElementsByClassName("kanban-container");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " full-height");
                    }

                    var x = document.getElementsByClassName("kanban-board");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " board-full-height");
                    }

                    var x = document.getElementsByClassName("kanban-drag");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " drag-full-height");
                    }
                    const kanbanHeight = kanbanEl.getAttribute('data-kt-jkanban-height');

                    const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                    allBoards.forEach(board => {
                        board.style.maxHeight = kanbanHeight + 'px';
                    });

                    const isDragging = (e) => {
                        const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                        allBoards.forEach(board => {
                            // Get inner item element
                            const dragItem = board.querySelector('.gu-transit');

                            // Stop drag on inactive board
                            if (!dragItem) {
                                return;
                            }

                            // Get jKanban drag container
                            const containerRect = board.getBoundingClientRect();

                            // Get inner item size
                            const itemSize = dragItem.offsetHeight;

                            // Get dragging element position
                            const dragMirror = document.querySelector('.gu-mirror');
                            const mirrorRect = dragMirror.getBoundingClientRect();

                            // Calculate drag element vs jKanban container
                            const topDiff = mirrorRect.top - containerRect.top;
                            const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                            // Scroll container
                            if (topDiff <= itemSize) {
                                // Scroll up if item at top of container
                                board.scroll({
                                    top: board.scrollTop - 3,
                                });
                            } else if (bottomDiff <= itemSize) {
                                // Scroll down if item at bottom of container
                                board.scroll({
                                    top: board.scrollTop + 3,
                                });
                            } else {
                                // Stop scroll if item in middle of container
                                board.scroll({
                                    top: board.scrollTop,
                                });
                            }
                        });
                    }
                }

                else if (this.value == 5) {
                    debugger;
                    abp.ui.setBusy();
                    dataTable.ajax.reload();
                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Todolists/GetTasks',
                        dataType: "json",
                        traditional: true,
                        async: false,
                        data: { ShowAllForManager: true },
                        success: function (data) {
                            debugger;
                            abp.ui.clearBusy();
                            // var array = JSON.parse(@Newtonsoft.Json.JsonConvert.SerializeObject('+data+')'.replace(/&quot;/g, "\""));
                            $("[data-kanban-container]").html("")
                            //  Kdata = JSON.parse(data.result);
                            Kdata = JSON.parse(data.result);
                            //   Kdata = JSON.parse(Kdata);
                            // Activity = [];

                            //for (i in data.result) {
                            //    var json = {};
                            //    json["id"] = data.result[i].id;
                            //    json["title"] = data.result[i].title;
                            //    for (j in data.result[i].item) {
                            //        var json2 = {};
                            //        json2["id"] = data.result[i].item[j].id;
                            //        json2["title"] = data.result[i].item[j].title;
                            //        json2["userId"] = data.result[i].item[j].UserId;
                            //        Activity.push(json2);

                            //    }
                            //    json["item"] = Activity;
                            //    Kdata.push(json);
                            //}

                        },
                        error: function (data) {
                            abp.ui.clearBusy();

                        },
                    });

                    var kanban = new jKanban({
                        element: '[data-kanban-container]',
                        gutter: '1rem',
                        dragItems: true,                                         // if false, all items are not draggable
                        dragBoards: false,
                        addItemButton: false,
                        buttonContent: '+',
                        buttonClick: function (el, boardId) {
                            debugger;
                            console.log(el);
                            console.log(boardId);
                            // create a form to enter element
                            //  var formItem = document.createElement("form");
                            //formItem.setAttribute("class", "itemform");
                            //formItem.innerHTML =
                            //    '<div class="form-group"><textarea class="form-control" rows="2" autofocus></textarea></div><div class="form-group"><button type="submit" class="btn btn-primary btn-xs pull-right">Submit</button><button type="button" id="CancelBtn" class="btn btn-default btn-xs pull-right">Cancel</button></div>';
                            //kanban.addForm(boardId, formItem);
                            //formItem.addEventListener("submit", function (e) {
                            //    e.preventDefault();
                            //    var text = e.target[0].value;
                            //    kanban.addElement(boardId, {
                            //        title: text
                            //    });
                            //    formItem.parentNode.removeChild(formItem);
                            //});
                            //document.getElementById("CancelBtn").onclick = function () {
                            //    formItem.parentNode.removeChild(formItem);
                            //};
                        },
                        //click: function (el) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))
                        //    var data1 = parseInt(el.getAttribute('data-userid'))

                        //    if (data == abp.session.userId || data1 == abp.session.userId)
                        //        _createOrEditModal.open({ id: el.getAttribute('data-eid') });

                        //},
                        //context: function (el, event) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))

                        //    if (data == abp.session.userId)
                        //        deleteTodolist(el.getAttribute('data-eid'))

                        //},

                        dragEl: function (el, source) {
                            //  when an item is dragging
                            document.addEventListener('mousemove', globalIsDraggingHandler);
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id");

                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                            const toNumbers = str.map((i) => Number(i));
                            if ((toNumbers.indexOf(abp.session.userId) == -1)) {
                                kanban.drake.cancel(true);
                            }
                        },

                        dragendEl: function (el) {
                            debugger;

                            // when an item stops dragging
                            //  var data = parseInt(el.getAttribute('data-userid'))
                            //  if (data == abp.session.userId)
                            document.removeEventListener('mousemove', globalIsDraggingHandler);

                        },

                        dropEl: function (el, target, source, sibling) {
                            // when an item is dropped
                            var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                                targetId = $(target).closest("div.kanban-board").attr("data-id");
                            var data = parseInt(el.getAttribute('data-userid'));
                            var str = el.getAttribute('data-userid').split(',');
                            var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                            const toNumbers = str.map((i) => Number(i));
                            var id = el.getAttribute('data-eid');
                            if (targetId == "5") {
                                kanban.drake.cancel(true);
                            }

                            else if ((toNumbers.indexOf(abp.session.userId) > -1) || CreatorId == abp.session.userId) {
                                _todolistsService.update({
                                    id: id,
                                    status: targetId
                                }).done(function (data) {
                                    abp.notify.success(app.localize('SavedSuccessfully'));
                                    debugger;
                                    abp.event.trigger('app.UpdateTodoVC', { TaskId: id, ModuleId: 10 });
                                    // Trigger kanban board update after successful drop
                                    setTimeout(function () {
                                        abp.event.trigger('app.UpdateKanbanBoard');
                                    }, 100);


                                }).always(function () {
                                    abp.ui.clearBusy();
                                });
                            }

                        },

                        dragBoard: function (el, source) {
                            // when a board is dragging
                        },

                        dragendBoard: function (el) {
                            // when a board stops dragging
                        },
                        boards: Kdata

                    });

                    var x = document.getElementsByClassName("kanban-container");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " full-height");
                    }

                    var x = document.getElementsByClassName("kanban-board");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " board-full-height");
                    }

                    var x = document.getElementsByClassName("kanban-drag");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " drag-full-height");
                    }
                    const kanbanHeight = kanbanEl.getAttribute('data-kt-jkanban-height');

                    const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                    allBoards.forEach(board => {
                        board.style.maxHeight = kanbanHeight + 'px';
                    });

                    const isDragging = (e) => {
                        const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                        allBoards.forEach(board => {
                            // Get inner item element
                            const dragItem = board.querySelector('.gu-transit');

                            // Stop drag on inactive board
                            if (!dragItem) {
                                return;
                            }

                            // Get jKanban drag container
                            const containerRect = board.getBoundingClientRect();

                            // Get inner item size
                            const itemSize = dragItem.offsetHeight;

                            // Get dragging element position
                            const dragMirror = document.querySelector('.gu-mirror');
                            const mirrorRect = dragMirror.getBoundingClientRect();

                            // Calculate drag element vs jKanban container
                            const topDiff = mirrorRect.top - containerRect.top;
                            const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                            // Scroll container
                            if (topDiff <= itemSize) {
                                // Scroll up if item at top of container
                                board.scroll({
                                    top: board.scrollTop - 3,
                                });
                            } else if (bottomDiff <= itemSize) {
                                // Scroll down if item at bottom of container
                                board.scroll({
                                    top: board.scrollTop + 3,
                                });
                            } else {
                                // Stop scroll if item in middle of container
                                board.scroll({
                                    top: board.scrollTop,
                                });
                            }
                        });
                    }
                }
            });
            abp.event.on('app.UpdateKanbanBoard', function () {
                // Clean up current instance before reinitializing
                cleanupKanbanInstance();

                var Kdata;
                debugger;
                var DueFrom;
                var DueTo;
                var Assignedto;
                var Assignedby;
                abp.ui.setBusy();
                var filterId = $("input[type='radio'][name='WorkingDays']:checked").val();
                if (filterId == 1) {
                    Assignedto = abp.session.userId;
                }
                else if (filterId == 2) {
                    DueFrom = new Date().toJSON().slice(0, 10);
                    DueTo = new Date().toJSON().slice(0, 10);
                    Assignedto = abp.session.userId;
                }
                else if (filterId == 3) {
                    var date = new Date();
                    date.setDate(date.getDate() + 1);
                    DueFrom = date.toJSON().slice(0, 10);
                    DueTo = date.toJSON().slice(0, 10);
                    Assignedto = abp.session.userId;
                }
                else if (filterId == 4) {
                    const today = new Date();

                    // âœ… Get the first day of the current week (Sunday)
                    const firstDay = new Date(
                        today.setDate(today.getDate() - today.getDay()),
                    );

                    // âœ… Get the last day of the current week (Saturday)
                    const lastDay = new Date(
                        today.setDate(today.getDate() - today.getDay() + 6),
                    );

                    DueFrom = firstDay.toJSON().slice(0, 10);
                    DueTo = lastDay.toJSON().slice(0, 10);
                    Assignedto = abp.session.userId;
                }
                else if (filterId == 6) {
                    Assignedby = abp.session.userId;
                }
                else if (filterId == 5) {

                }
                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Todolists/GetTasks',
                    dataType: "json",
                    traditional: true,
                    async: false,
                    // contentType: "application/json; charset=utf-8",
                    data: { Assignedto: (filterId == 5 ? $("#assignedTo1").val() : Assignedto), DueFrom: DueFrom, DueTo: DueTo, Status: $("#status").val(), Priority: $("#priority").val(), From: $("#From").val(), To: $("#To").val(), Title: $("#Title").val(), Assignedby: Assignedby, MyTask: $("#MyTask").is(':checked') ? true : null },
                    success: function (data) {
                        debugger;
                        abp.ui.clearBusy();
                        //  abp.event.trigger('app.createOrEditTodoModalSaved');
                        abp.event.trigger('app.createOrEditTodolistModalSaved');
                        // var array = JSON.parse(@Newtonsoft.Json.JsonConvert.SerializeObject('+data+')'.replace(/&quot;/g, "\""));
                        $("[data-kanban-container]").html("")
                        //  Kdata = JSON.parse(data.result);
                        Kdata = JSON.parse(data.result);
                        //   Kdata = JSON.parse(Kdata);
                        // Activity = [];

                        //for (i in data.result) {
                        //    var json = {};
                        //    json["id"] = data.result[i].id;
                        //    json["title"] = data.result[i].title;
                        //    for (j in data.result[i].item) {
                        //        var json2 = {};
                        //        json2["id"] = data.result[i].item[j].id;
                        //        json2["title"] = data.result[i].item[j].title;
                        //        json2["userId"] = data.result[i].item[j].UserId;
                        //        Activity.push(json2);

                        //    }
                        //    json["item"] = Activity;
                        //    Kdata.push(json);
                        //}

                    },
                    error: function (data) {
                        abp.ui.clearBusy();

                    },
                });

                // Create the isDragging handler for this instance
                const kanbanEl = document.querySelector('[data-kanban-container]');
                globalIsDraggingHandler = createIsDraggingHandler(kanbanEl);

                globalKanbanInstance = new jKanban({
                    element: '[data-kanban-container]',
                    gutter: '1rem',
                    dragItems: true,                                         // if false, all items are not draggable
                    dragBoards: false,
                    addItemButton: false,
                    buttonContent: '+',
                    buttonClick: function (el, boardId) {
                        debugger;
                        console.log(el);
                        console.log(boardId);
                        // create a form to enter element
                        //  var formItem = document.createElement("form");
                        //formItem.setAttribute("class", "itemform");
                        //formItem.innerHTML =
                        //    '<div class="form-group"><textarea class="form-control" rows="2" autofocus></textarea></div><div class="form-group"><button type="submit" class="btn btn-primary btn-xs pull-right">Submit</button><button type="button" id="CancelBtn" class="btn btn-default btn-xs pull-right">Cancel</button></div>';
                        //kanban.addForm(boardId, formItem);
                        //formItem.addEventListener("submit", function (e) {
                        //    e.preventDefault();
                        //    var text = e.target[0].value;
                        //    kanban.addElement(boardId, {
                        //        title: text
                        //    });
                        //    formItem.parentNode.removeChild(formItem);
                        //});
                        //document.getElementById("CancelBtn").onclick = function () {
                        //    formItem.parentNode.removeChild(formItem);
                        //};
                    },
                    //click: function (el) {
                    //    // when an item is clicked
                    //    debugger;
                    //    var data = parseInt(el.getAttribute('data-creatorid'))
                    //    var data1 = parseInt(el.getAttribute('data-userid'))

                    //    if (data == abp.session.userId || data1 == abp.session.userId)
                    //        _createOrEditModal.open({ id: el.getAttribute('data-eid') });

                    //},
                    //context: function (el, event) {
                    //    // when an item is clicked
                    //    debugger;
                    //    var data = parseInt(el.getAttribute('data-creatorid'))

                    //    if (data == abp.session.userId)
                    //        deleteTodolist(el.getAttribute('data-eid'))

                    //},

                    dragEl: function (el, source) {
                        //  when an item is dragging
                        document.addEventListener('mousemove', isDragging);
                        var sourceId = $(source).closest("div.kanban-board").attr("data-id");

                        var str = el.getAttribute('data-userid').split(',');
                        var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                        const toNumbers = str.map((i) => Number(i));
                        if ((toNumbers.indexOf(abp.session.userId) == -1)) {
                            kanban.drake.cancel(true);
                        }
                    },

                    dragendEl: function (el) {
                        debugger;

                        // when an item stops dragging
                        //  var data = parseInt(el.getAttribute('data-userid'))
                        //  if (data == abp.session.userId)
                        document.removeEventListener('mousemove', isDragging);

                    },

                    dropEl: function (el, target, source, sibling) {
                        // when an item is dropped
                        var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                            targetId = $(target).closest("div.kanban-board").attr("data-id");
                        var data = parseInt(el.getAttribute('data-userid'));
                        var str = el.getAttribute('data-userid').split(',');
                        var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                        const toNumbers = str.map((i) => Number(i));
                        var id = el.getAttribute('data-eid');
                        if (targetId == "5") {
                            kanban.drake.cancel(true);
                        }

                        else if ((toNumbers.indexOf(abp.session.userId) > -1) || CreatorId == abp.session.userId) {
                            _todolistsService.update({
                                id: id,
                                status: targetId
                            }).done(function (data) {
                                abp.notify.success(app.localize('SavedSuccessfully'));
                                debugger;
                                abp.event.trigger('app.UpdateTodoVC', { TaskId: id, ModuleId: 10 });
                                abp.event.trigger('app.UpdateKanbanBoard');


                            }).always(function () {
                                abp.ui.clearBusy();
                            });
                        }

                    },

                    dragBoard: function (el, source) {
                        // when a board is dragging
                    },

                    dragendBoard: function (el) {
                        // when a board stops dragging
                    },
                    boards: Kdata

                });

                var x = document.getElementsByClassName("kanban-container");
                var i;
                for (i = 0; i < x.length; i++) {
                    var _attribute = x[i].getAttribute("class");
                    x[i].setAttribute("class", _attribute + " full-height");
                }

                var x = document.getElementsByClassName("kanban-board");
                var i;
                for (i = 0; i < x.length; i++) {
                    var _attribute = x[i].getAttribute("class");
                    x[i].setAttribute("class", _attribute + " board-full-height");
                }

                var x = document.getElementsByClassName("kanban-drag");
                var i;
                for (i = 0; i < x.length; i++) {
                    var _attribute = x[i].getAttribute("class");
                    x[i].setAttribute("class", _attribute + " drag-full-height");
                }
                const kanbanHeight = kanbanEl.getAttribute('data-kt-jkanban-height');

                const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                allBoards.forEach(board => {
                    board.style.maxHeight = kanbanHeight + 'px';
                });

                const isDragging = (e) => {
                    const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                    allBoards.forEach(board => {
                        // Get inner item element
                        const dragItem = board.querySelector('.gu-transit');

                        // Stop drag on inactive board
                        if (!dragItem) {
                            return;
                        }

                        // Get jKanban drag container
                        const containerRect = board.getBoundingClientRect();

                        // Get inner item size
                        const itemSize = dragItem.offsetHeight;

                        // Get dragging element position
                        const dragMirror = document.querySelector('.gu-mirror');
                        const mirrorRect = dragMirror.getBoundingClientRect();

                        // Calculate drag element vs jKanban container
                        const topDiff = mirrorRect.top - containerRect.top;
                        const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                        // Scroll container
                        if (topDiff <= itemSize) {
                            // Scroll up if item at top of container
                            board.scroll({
                                top: board.scrollTop - 3,
                            });
                        } else if (bottomDiff <= itemSize) {
                            // Scroll down if item at bottom of container
                            board.scroll({
                                top: board.scrollTop + 3,
                            });
                        } else {
                            // Stop scroll if item in middle of container
                            board.scroll({
                                top: board.scrollTop,
                            });
                        }
                    });
                }

                //$('.kanban-drag').slimScroll({
                //    position: 'right',
                //    height: '500px',
                //    railVisible: true,
                //    alwaysVisible: false
                //});
                //const kanbanHeight = kanbanEl.getAttribute('data-kt-jkanban-height');

                //const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                //allBoards.forEach(board => {
                //    board.style.maxHeight = kanbanHeight + 'px';
                //});

                //const isDragging = (e) => {
                //    const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                //    allBoards.forEach(board => {
                //        // Get inner item element
                //        const dragItem = board.querySelector('.gu-transit');

                //        // Stop drag on inactive board
                //        if (!dragItem) {
                //            return;
                //        }

                //        // Get jKanban drag container
                //        const containerRect = board.getBoundingClientRect();

                //        // Get inner item size
                //        const itemSize = dragItem.offsetHeight;

                //        // Get dragging element position
                //        const dragMirror = document.querySelector('.gu-mirror');
                //        const mirrorRect = dragMirror.getBoundingClientRect();

                //        // Calculate drag element vs jKanban container
                //        const topDiff = mirrorRect.top - containerRect.top;
                //        const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                //        // Scroll container
                //        if (topDiff <= itemSize) {
                //            // Scroll up if item at top of container
                //            board.scroll({
                //                top: board.scrollTop - 3,
                //            });
                //        } else if (bottomDiff <= itemSize) {
                //            // Scroll down if item at bottom of container
                //            board.scroll({
                //                top: board.scrollTop + 3,
                //            });
                //        } else {
                //            // Stop scroll if item in middle of container
                //            board.scroll({
                //                top: board.scrollTop,
                //            });
                //        }
                //    });
                //}
            });

            function deleteTodolist(id) {
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _todolistsService.delete({
                                id: id
                            }).done(function () {
                                //getTodolists(true);
                                debugger;
                                abp.event.trigger('app.UpdateKanbanBoard');
                                abp.event.trigger('app.createOrEditSubTodoModalSaved');
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        }
                    }
                );
            }


            $(document).on("click", ".deletedata", function (e) {
                debugger;
                var data = parseInt($(this).attr('data-creator'))
                if (data == abp.session.userId)
                    deleteTodolist(this.id)
            });

            $(document).on("click", ".subT", function (e) {
                debugger;
                _createOrEditModal.open({ id: this.id });
            });


            $(document).on("click", ".editdata", function (e) {
                debugger;
                var data1 = $(this).attr('data-userid');
                if (data1 == undefined) {
                    _createOrEditModal.open({ id: this.id });

                }
                else {
                    var data = parseInt($(this).attr('data-creator'))
                    var str = data1.split(',');

                    const toNumbers = str.map((i) => Number(i));
                    if ((toNumbers.indexOf(abp.session.userId) > -1) || data == abp.session.userId)
                        _createOrEditModal.open({ id: this.id });
                }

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
            $('#Search').click(function () {
                dataTable.ajax.reload();
                abp.event.trigger('app.UpdateKanbanBoard');
            });



            $('#ExportToExcelButton').click(function () {
                _todolistsService
                    .getTodolistsToExcel({
                        filter: $('#TodolistsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minDueDateFilter: getDateFilter($('#MinDueDateFilterId')),
                        maxDueDateFilter: getDateFilter($('#MaxDueDateFilterId')),
                        minTaskIdFilter: $('#MinTaskIdFilterId').val(),
                        maxTaskIdFilter: $('#MaxTaskIdFilterId').val(),
                        minProgressFilter: $('#MinProgressFilterId').val(),
                        maxProgressFilter: $('#MaxProgressFilterId').val(),
                        isCompletedFilter: $('#IsCompletedFilterId').val(),
                        userNameFilter: $('#UserNameFilterId').val()
                    })
                    .done(function (result) {
                        app.downloadTempFile(result);
                    });
            });

            abp.event.on('app.createOrEditTodolistModalSaved', function () {
                getTodolists();
            });



            $('#isCompleted').on('change', function (e) {
                if ($(this).is(":checked")) {
                    $("#status").val(4);

                }
                else {
                    $("#status").val($("#oldStatus").val())
                }
            });
            $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
                var target = $(e.target).attr("href") // activated tab
                if (target == "#js_pill_border_icon-2") {
                    abp.ui.setBusy();

                    $.ajax({
                        url: abp.appPath + "App/Todolists/GetStatsVC",
                        type: 'POST',
                        datatype: 'html',
                        //data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
                        success: function (data) {
                            abp.ui.clearBusy();

                            $("#js_pill_border_icon-2").html("");
                            $("#js_pill_border_icon-2").html(data);


                        }

                    });

                }
            });

            $('#GetTodolistsButton').click(function (e) {
                e.preventDefault();
                getTodolists();
            });

            $(document).keypress(function (e) {
                if (e.which === 13) {
                    getTodolists();
                }
            });

            // Removed duplicate handler - Show All logic is now integrated into the main handler above
        });
    })();

    var KTKanbanBoardDemo = function () {
        // Private functions
        var _todolistsService = abp.services.app.todolists;
        var element;
        var kanbanEl;

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskModal'
        });
        var _demo4 = function (showAllForManager = false) {
            var Kdata;
            debugger;
            kanbanEl = document.querySelector('[data-kanban-container]');
            abp.ui.setBusy();

            // Prepare data for AJAX call
            var requestData = {
                Assignedto: showAllForManager ? null : $("#assignedTo1").val(), // Don't filter by specific assignee for Show All
                Status: $("#status").val(),
                Priority: $("#priority").val(),
                ShowAllForManager: showAllForManager
            };

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Todolists/GetTasks',
                dataType: "json",
                traditional: true,
                async: false,
                data: requestData,
                success: function (data) {
                    debugger;
                    abp.ui.clearBusy();

                    // var array = JSON.parse(@Newtonsoft.Json.JsonConvert.SerializeObject('+data+')'.replace(/&quot;/g, "\""));

                    //  Kdata = JSON.parse(data.result);
                    debugger
                    Kdata = JSON.parse(data.result);

                    //   Kdata = JSON.parse(Kdata);
                    // Activity = [];

                    //for (i in data.result) {
                    //    var json = {};
                    //    json["id"] = data.result[i].id;
                    //    json["title"] = data.result[i].title;
                    //    for (j in data.result[i].item) {
                    //        var json2 = {};
                    //        json2["id"] = data.result[i].item[j].id;
                    //        json2["title"] = data.result[i].item[j].title;
                    //        json2["userId"] = data.result[i].item[j].UserId;
                    //        Activity.push(json2);

                    //    }
                    //    json["item"] = Activity;
                    //    Kdata.push(json);
                    //}

                },
                error: function (data) {
                    abp.ui.clearBusy();

                },
            });

            var kanban = new jKanban({
                element: '[data-kanban-container]',
                gutter: '1rem',
                dragItems: true,                                         // if false, all items are not draggable
                dragBoards: false,
                addItemButton: false,
                buttonContent: '+',
                buttonClick: function (el, boardId) {
                    debugger;
                    console.log(el);
                    console.log(boardId);
                    // create a form to enter element
                    //  var formItem = document.createElement("form");
                    //formItem.setAttribute("class", "itemform");
                    //formItem.innerHTML =
                    //    '<div class="form-group"><textarea class="form-control" rows="2" autofocus></textarea></div><div class="form-group"><button type="submit" class="btn btn-primary btn-xs pull-right">Submit</button><button type="button" id="CancelBtn" class="btn btn-default btn-xs pull-right">Cancel</button></div>';
                    //kanban.addForm(boardId, formItem);
                    //formItem.addEventListener("submit", function (e) {
                    //    e.preventDefault();
                    //    var text = e.target[0].value;
                    //    kanban.addElement(boardId, {
                    //        title: text
                    //    });
                    //    formItem.parentNode.removeChild(formItem);
                    //});
                    //document.getElementById("CancelBtn").onclick = function () {
                    //    formItem.parentNode.removeChild(formItem);
                    //};
                },
                //click: function (el) {
                //    // when an item is clicked
                //    debugger;
                //    var data = parseInt(el.getAttribute('data-creatorid'))
                //    var data1 = parseInt(el.getAttribute('data-userid'))

                //    if (data == abp.session.userId || data1 == abp.session.userId)
                //        _createOrEditModal.open({ id: el.getAttribute('data-eid') });

                //},
                //context: function (el, event) {
                //    // when an item is clicked
                //    debugger;
                //    var data = parseInt(el.getAttribute('data-creatorid'))

                //    if (data == abp.session.userId)
                //        deleteTodolist(el.getAttribute('data-eid'))

                //},

                dragEl: function (el, source) {
                    //  when an item is dragging
                    document.addEventListener('mousemove', isDragging);
                    var sourceId = $(source).closest("div.kanban-board").attr("data-id");
                    var subtaskcount = parseInt(el.getAttribute('data-subtaskcount'))

                    var str = el.getAttribute('data-userid').split(',');
                    var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                    const toNumbers = str.map((i) => Number(i));
                    if ((toNumbers.indexOf(abp.session.userId) == -1) || subtaskcount > 0) {
                        kanban.drake.cancel(true);
                    }
                },

                dragendEl: function (el) {
                    debugger;

                    // when an item stops dragging
                    //  var data = parseInt(el.getAttribute('data-userid'))
                    //  if (data == abp.session.userId)
                    document.removeEventListener('mousemove', isDragging);

                },

                dropEl: function (el, target, source, sibling) {
                    // when an item is dropped
                    var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                        targetId = $(target).closest("div.kanban-board").attr("data-id");
                    var data = parseInt(el.getAttribute('data-userid'));
                    var str = el.getAttribute('data-userid').split(',');
                    var CreatorId = parseInt(el.getAttribute('data-creatorid'));

                    const toNumbers = str.map((i) => Number(i));
                    var id = el.getAttribute('data-eid');
                    var subtaskcount = parseInt(el.getAttribute('data-subtaskcount'))

                    if (targetId == "5" || (targetId == "4" && subtaskcount > 0)) {
                        kanban.drake.cancel(true);
                    }

                    else if ((toNumbers.indexOf(abp.session.userId) > -1) || CreatorId == abp.session.userId) {
                        _todolistsService.update({
                            id: id,
                            status: targetId
                        }).done(function (data) {
                            abp.notify.success(app.localize('SavedSuccessfully'));
                            debugger;
                            abp.event.trigger('app.UpdateTodoVC', { TaskId: id, ModuleId: 10 });
                            abp.event.trigger('app.UpdateKanbanBoard');


                        }).always(function () {
                            abp.ui.clearBusy();
                        });
                    }

                },

                dragBoard: function (el, source) {
                    // when a board is dragging
                },

                dragendBoard: function (el) {
                    // when a board stops dragging
                },
                boards: Kdata

            });
            //$('.kanban-drag').slimScroll({
            //    position: 'right',
            //    height: '500px',
            //    railVisible: false,
            //    alwaysVisible: true
            //});

            var x = document.getElementsByClassName("kanban-container");
            var i;
            for (i = 0; i < x.length; i++) {
                var _attribute = x[i].getAttribute("class");
                x[i].setAttribute("class", _attribute + " full-height");
            }

            var x = document.getElementsByClassName("kanban-board");
            var i;
            for (i = 0; i < x.length; i++) {
                var _attribute = x[i].getAttribute("class");
                x[i].setAttribute("class", _attribute + " board-full-height");
            }

            var x = document.getElementsByClassName("kanban-drag");
            var i;
            for (i = 0; i < x.length; i++) {
                var _attribute = x[i].getAttribute("class");
                x[i].setAttribute("class", _attribute + " drag-full-height");
            }
            const kanbanHeight = kanbanEl.getAttribute('data-kt-jkanban-height');

            const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
            allBoards.forEach(board => {
                board.style.maxHeight = kanbanHeight + 'px';
            });

            const isDragging = (e) => {
                const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                allBoards.forEach(board => {
                    // Get inner item element
                    const dragItem = board.querySelector('.gu-transit');

                    // Stop drag on inactive board
                    if (!dragItem) {
                        return;
                    }

                    // Get jKanban drag container
                    const containerRect = board.getBoundingClientRect();

                    // Get inner item size
                    const itemSize = dragItem.offsetHeight;

                    // Get dragging element position
                    const dragMirror = document.querySelector('.gu-mirror');
                    const mirrorRect = dragMirror.getBoundingClientRect();

                    // Calculate drag element vs jKanban container
                    const topDiff = mirrorRect.top - containerRect.top;
                    const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                    // Scroll container
                    if (topDiff <= itemSize) {
                        // Scroll up if item at top of container
                        board.scroll({
                            top: board.scrollTop - 3,
                        });
                    } else if (bottomDiff <= itemSize) {
                        // Scroll down if item at bottom of container
                        board.scroll({
                            top: board.scrollTop + 3,
                        });
                    } else {
                        // Stop scroll if item in middle of container
                        board.scroll({
                            top: board.scrollTop,
                        });
                    }
                });
            }





        }

        // Public functions
        return {
            init: function () {
                element = '[data-kanban-container]';
                kanbanEl = document.querySelector(element);
                _demo4();


                debugger;
                //alert(kanban.getBoardElements(2));
                // if ($(".kanban-board").data("id") == 2 || $(".kanban-board").data("id") == 3 || $(".kanban-board").data("id") == 4) {
                // $(".kanban-board > .kanban-title-button").hide();
                // }
            },
            refreshBoard: function (showAllForManager = false) {
                _demo4(showAllForManager);
            }
        };
    }();

    // Initialize collapse functionality for kanban boards
    let collapseListenersInitialized = false;

    const initCollapseListeners = () => {
        if (collapseListenersInitialized) {
            return;
        }

        console.log('Initializing collapse listeners...');
        collapseListenersInitialized = true;

        // Use event delegation on the document level to catch dynamically created elements
        document.addEventListener("click", (event) => {
            const collapseButton = event.target.closest("[data-kanban-collapse]");
            if (collapseButton) {
                console.log('Collapse button clicked:', collapseButton);
                event.preventDefault();
                event.stopPropagation();

                // Find the kanban board (jKanban creates .kanban-board elements)
                const kanbanBoard = collapseButton.closest(".kanban-board");
                if (kanbanBoard) {
                    console.log('Found kanban board:', kanbanBoard);
                    kanbanBoard.classList.toggle("collapsed");

                    // Check if RTL
                    const isRTL = document.documentElement.getAttribute('dir') === 'rtl' ||
                                  document.body.getAttribute('dir') === 'rtl';

                    // Update icon based on direction
                    const icon = collapseButton.querySelector('i');
                    if (icon) {
                        if (kanbanBoard.classList.contains("collapsed")) {
                            if (isRTL) {
                                // RTL: collapsed state - expand to left
                                icon.classList.remove('uil-arrow-right');
                                icon.classList.add('uil-arrow-left');
                            } else {
                                // LTR: collapsed state - expand to right
                                icon.classList.remove('uil-arrow-left');
                                icon.classList.add('uil-arrow-right');
                            }
                        } else {
                            if (isRTL) {
                                // RTL: expanded state - collapse to right
                                icon.classList.remove('uil-arrow-left');
                                icon.classList.add('uil-arrow-right');
                            } else {
                                // LTR: expanded state - collapse to left
                                icon.classList.remove('uil-arrow-right');
                                icon.classList.add('uil-arrow-left');
                            }
                        }
                    }
                }
            }
        });
    };

    const kanbanInit = () => {
        const kanbanContainer = document.querySelector("[data-kanban-container]");
        if (kanbanContainer) {
            console.log('Kanban container found, initializing...');

            // Initialize collapse functionality
            initCollapseListeners();

            // Initialize sortable if available
            if (window.Sortable) {
                kanbanContainer.querySelectorAll("[data-sortable]").forEach((sortableElement) => {
                    const sortableInstance = window.Sortable.get(sortableElement);
                    if (sortableInstance) {
                        sortableInstance.option("onStart", (event) => {
                            document.body.classList.add("sortable-dragging");
                            // Hide any open dropdowns
                            const dropdownMenu = window.Sortable.ghost?.querySelector(".dropdown-menu");
                            if (dropdownMenu) {
                                dropdownMenu.classList.remove("show");
                            }
                            // Hide bootstrap dropdowns
                            const dropdownToggle = event.item.querySelector("[data-bs-toggle='dropdown']");
                            if (dropdownToggle && window.bootstrap?.Dropdown) {
                                const dropdownInstance = window.bootstrap.Dropdown.getInstance(dropdownToggle);
                                if (dropdownInstance) {
                                    dropdownInstance.hide();
                                }
                            }
                        });

                        sortableInstance.option("onEnd", (event) => {
                            document.body.classList.remove("sortable-dragging");
                        });
                    }
                });
            }
        }
    };

    const createBoardInit = () => {
        // Check if phoenix utils exist before using
        if (!window.phoenix || !window.phoenix.utils) {
            console.warn('Phoenix utils not available, skipping createBoardInit');
            return;
        }

        const { getData: e } = window.phoenix.utils,
            t = "[data-create-board]",
            r = "[data-wizard-step]",
            a = "[data-wizard-form]",
            o = "[data-kanban-step]",
            n = "[data-board-prev-btn]",
            c = "[data-custom-color-radio]",
            d = "submit",
            l = "show.bs.tab",
            s = "click",
            u = "change",
            i = document.querySelector(t);
        if (i) {
            const m = i.querySelectorAll(r),
                w = Array.from(m).map((e => window.bootstrap?.Tab?.getOrCreateInstance(e)));
            document.querySelector(n)?.addEventListener('click', function () {
                // Handle board creation prev button
                console.log('Board creation prev button clicked');
            });
            // Note: This function appears incomplete in the provided code
        }
    };

    jQuery(document).ready(function () {
        KTKanbanBoardDemo.init();

        // Initialize kanban functionality
        try {
            const { docReady } = window.phoenix?.utils || {};
            if (docReady && typeof docReady === 'function') {
                docReady(kanbanInit);
                docReady(createBoardInit);
            } else {
                // Fallback if phoenix utils not available
                // console.log('Phoenix docReady not available, using fallback initialization');
                kanbanInit();
                createBoardInit();
            }
        } catch (error) {
            console.error('Error initializing kanban:', error);
            // Fallback initialization
            kanbanInit();
            createBoardInit();
        }

        // Add cleanup on page unload
        $(window).on('beforeunload', function () {
            cleanupKanbanInstance();
        });
    });

}));