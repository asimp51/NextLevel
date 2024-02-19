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


        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskModal'
        });

        var _viewTodolistModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/ViewtodolistModal',
            modalClass: 'ViewTodolistModal'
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


        $("#assignedTo1").select2({
            templateResult: formatState,
            templateSelection: formatState

        });


        function formatState1(state) {
            if (!state.id) {
                return state.text;
            }
            var profileId;
            if (state.id == 1) {
                profileId = '<span>🆕 ' + state.text + '</span>'

            }
            else if (state.id == 2) {
                profileId = '<span>🏃‍ ' + state.text + '</span>'

            }
            else if (state.id == 3) {
                profileId = '<span>🚩 ' + state.text + '</span>'

            }
            else if (state.id == 4) {
                profileId = '<span>✅  ' + state.text + '</span>'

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

        $(document).on("change", "input[type='radio'][name='WorkingDays']", function () {
            debugger;
            var Kdata;
            if (this.value == 1) {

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
                        $("#kt_kanban_4").html("")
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
                    element: '#kt_kanban_4',
                    gutter: '0',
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

                        var data = parseInt(el.getAttribute('data-userid'))
                        if (data != abp.session.userId)
                            kanban.drake.cancel(true);
                        return;
                    },

                    dragendEl: function (el) {
                        // when an item stops dragging
                        //  var data = parseInt(el.getAttribute('data-userid'))
                        //  if (data == abp.session.userId)

                    },

                    dropEl: function (el, target, source, sibling) {
                        // when an item is dropped
                        var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                            targetId = $(target).closest("div.kanban-board").attr("data-id");
                        var data = parseInt(el.getAttribute('data-userid'));
                        var id = el.getAttribute('data-eid');
                        if (targetId == "5") {
                            kanban.drake.cancel(true);
                        }
                        else if (data == abp.session.userId)
                            if (source === target) {
                                kanban.drake.cancel(true);
                            }
                            else {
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
                        debugger;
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
                        $("#kt_kanban_4").html("")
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
                    element: '#kt_kanban_4',
                    gutter: '0',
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

                        var data = parseInt(el.getAttribute('data-userid'))
                        if (data != abp.session.userId)
                            kanban.drake.cancel(true);
                        return;
                    },

                    dragendEl: function (el) {
                        // when an item stops dragging
                        //  var data = parseInt(el.getAttribute('data-userid'))
                        //  if (data == abp.session.userId)

                    },

                    dropEl: function (el, target, source, sibling) {
                        // when an item is dropped
                        var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                            targetId = $(target).closest("div.kanban-board").attr("data-id");
                        var data = parseInt(el.getAttribute('data-userid'));
                        var id = el.getAttribute('data-eid');
                        if (targetId == "5") {
                            kanban.drake.cancel(true);
                        }
                        else if (data == abp.session.userId)
                            if (source === target) {
                                kanban.drake.cancel(true);
                            }
                            else {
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
                        debugger;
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
                        $("#kt_kanban_4").html("")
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
                    element: '#kt_kanban_4',
                    gutter: '0',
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

                        var data = parseInt(el.getAttribute('data-userid'))
                        if (data != abp.session.userId)
                            kanban.drake.cancel(true);
                        return;
                    },

                    dragendEl: function (el) {
                        // when an item stops dragging
                        //  var data = parseInt(el.getAttribute('data-userid'))
                        //  if (data == abp.session.userId)

                    },

                    dropEl: function (el, target, source, sibling) {
                        // when an item is dropped
                        var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                            targetId = $(target).closest("div.kanban-board").attr("data-id");
                        var data = parseInt(el.getAttribute('data-userid'));
                        var id = el.getAttribute('data-eid');
                        if (targetId == "5") {
                            kanban.drake.cancel(true);
                        }
                        else if (data == abp.session.userId)
                            if (source === target) {
                                kanban.drake.cancel(true);
                            }
                            else {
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
                        debugger;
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
                const today = new Date();

                // ✅ Get the first day of the current week (Sunday)
                const firstDay = new Date(
                    today.setDate(today.getDate() - today.getDay()),
                );

                // ✅ Get the last day of the current week (Saturday)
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
                        $("#kt_kanban_4").html("")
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
                    element: '#kt_kanban_4',
                    gutter: '0',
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

                        var data = parseInt(el.getAttribute('data-userid'))
                        if (data != abp.session.userId)
                            kanban.drake.cancel(true);
                        return;
                    },

                    dragendEl: function (el) {
                        // when an item stops dragging
                        //  var data = parseInt(el.getAttribute('data-userid'))
                        //  if (data == abp.session.userId)

                    },

                    dropEl: function (el, target, source, sibling) {
                        // when an item is dropped
                        var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                            targetId = $(target).closest("div.kanban-board").attr("data-id");
                        var data = parseInt(el.getAttribute('data-userid'));
                        var id = el.getAttribute('data-eid');
                        if (targetId == "5") {
                            kanban.drake.cancel(true);
                        }
                        else if (data == abp.session.userId)
                            if (source === target) {
                                kanban.drake.cancel(true);
                            }
                            else {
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
                        debugger;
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
                        $("#kt_kanban_4").html("")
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
                    element: '#kt_kanban_4',
                    gutter: '0',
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

                        var data = parseInt(el.getAttribute('data-userid'))
                        if (data != abp.session.userId)
                            kanban.drake.cancel(true);
                        return;
                    },

                    dragendEl: function (el) {
                        // when an item stops dragging
                        //  var data = parseInt(el.getAttribute('data-userid'))
                        //  if (data == abp.session.userId)

                    },

                    dropEl: function (el, target, source, sibling) {
                        // when an item is dropped
                        var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                            targetId = $(target).closest("div.kanban-board").attr("data-id");
                        var data = parseInt(el.getAttribute('data-userid'));
                        var id = el.getAttribute('data-eid');
                        if (targetId == "5") {
                            kanban.drake.cancel(true);
                        }
                        else if (data == abp.session.userId)
                            if (source === target) {
                                kanban.drake.cancel(true);
                            }
                            else {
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
                        debugger;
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

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Todolists/GetTasks',
                    dataType: "json",
                    traditional: true,
                    async: false,
                    // contentType: "application/json; charset=utf-8",
                    // data: { MyTask: null },
                    success: function (data) {
                        debugger;
                        abp.ui.clearBusy();
                        // var array = JSON.parse(@Newtonsoft.Json.JsonConvert.SerializeObject('+data+')'.replace(/&quot;/g, "\""));
                        $("#kt_kanban_4").html("")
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
                    element: '#kt_kanban_4',
                    gutter: '0',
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

                        var data = parseInt(el.getAttribute('data-userid'))
                        if (data != abp.session.userId)
                            kanban.drake.cancel(true);
                        return;
                    },

                    dragendEl: function (el) {
                        // when an item stops dragging
                        //  var data = parseInt(el.getAttribute('data-userid'))
                        //  if (data == abp.session.userId)

                    },

                    dropEl: function (el, target, source, sibling) {
                        // when an item is dropped
                        var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                            targetId = $(target).closest("div.kanban-board").attr("data-id");
                        var data = parseInt(el.getAttribute('data-userid'));
                        var id = el.getAttribute('data-eid');
                        if (targetId == "5") {
                            kanban.drake.cancel(true);
                        }
                        else if (data == abp.session.userId)
                            if (source === target) {
                                kanban.drake.cancel(true);
                            }
                            else {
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
                        debugger;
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
            var Kdata;
            debugger;
            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Todolists/GetTasks',
                dataType: "json",
                traditional: true,
                async: false,
                // contentType: "application/json; charset=utf-8",
                data: { Assignedto: $("#assignedTo1").val(), Status: $("#status").val(), Priority: $("#priority").val(), From: $("#From").val(), To: $("#To").val(), MyTask: $("#MyTask").is(':checked') ? true : null },
                success: function (data) {
                    debugger;
                    abp.ui.clearBusy();
                    // var array = JSON.parse(@Newtonsoft.Json.JsonConvert.SerializeObject('+data+')'.replace(/&quot;/g, "\""));
                    $("#kt_kanban_4").html("")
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
                element: '#kt_kanban_4',
                gutter: '0',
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

                    var data = parseInt(el.getAttribute('data-userid'))
                    if (data != abp.session.userId)
                        kanban.drake.cancel(true);
                    return;
                },

                dragendEl: function (el) {
                    // when an item stops dragging
                    //  var data = parseInt(el.getAttribute('data-userid'))
                    //  if (data == abp.session.userId)

                },

                dropEl: function (el, target, source, sibling) {
                    // when an item is dropped
                    var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                        targetId = $(target).closest("div.kanban-board").attr("data-id");
                    var data = parseInt(el.getAttribute('data-userid'));
                    var id = el.getAttribute('data-eid');
                    if (targetId == "5") {
                        kanban.drake.cancel(true);
                    }
                    else if (data == abp.session.userId)
                        if (source === target) {
                            kanban.drake.cancel(true);
                        }
                        else {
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
                    debugger;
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
                            abp.event.trigger('app.UpdateKanbanBoard');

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
        $(document).on("click", ".editdata", function (e) {

            var data = parseInt($(this).attr('data-creator'))
            var data1 = parseInt($(this).attr('data-userid'))

            if (data == abp.session.userId || data1 == abp.session.userId)
                _createOrEditModal.open({ id: this.id });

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
    });
})();

var KTKanbanBoardDemo = function () {
    // Private functions
    var _todolistsService = abp.services.app.todolists;

    var _createOrEditModal = new app.ModalManager({
        viewUrl: abp.appPath + 'App/Todolists/CreateOrEditModal',
        scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
        modalClass: 'CreateOrEditTaskModal'
    });
    var _demo4 = function () {
        var Kdata;
        debugger;
        kanbanEl = document.querySelector('#kt_kanban_4');
        abp.ui.setBusy();

        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/Todolists/GetTasks',
            dataType: "json",
            traditional: true,
            async: false,
            // contentType: "application/json; charset=utf-8",
            //data: { Assignedto: $("#assignedTo").val(), Status: $("#status").val(), Prioritys: $("#priority").val() },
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
            element: '#kt_kanban_4',
            gutter: '0',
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
                debugger;
                document.addEventListener('mousemove', isDragging);

                var data = parseInt(el.getAttribute('data-userid'))
                if (data != abp.session.userId)
                    kanban.drake.cancel(true);
                return;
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
                var id = el.getAttribute('data-eid');
                if (targetId == "5") {
                    kanban.drake.cancel(true);
                }
                else if (data == abp.session.userId)
                    if (source === target) {
                        kanban.drake.cancel(true);
                    }
                    else {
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
                debugger;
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
            element = '#kt_docs_jkanban_fixed_height';
            kanbanEl = document.querySelector(element);
            _demo4();


            debugger;
            //alert(kanban.getBoardElements(2));
            // if ($(".kanban-board").data("id") == 2 || $(".kanban-board").data("id") == 3 || $(".kanban-board").data("id") == 4) {
            // $(".kanban-board > .kanban-title-button").hide();
            // }
        }
    };
}();

jQuery(document).ready(function () {
    KTKanbanBoardDemo.init();

});