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


        $(".select2-employee").select2({
            templateResult: formatState,
            templateSelection: formatState

        });
        var dataTable = _$todolistsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _todolistsService.getAll,
                inputFilter: function () {
                    return {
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
                                    window.location = "/App/Todolists/ViewTodolist/" + data.record.todolist.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/Todolists/CreateOrEdit/" + data.record.todolist.id;
                                }
                            },
                            {
                                text: app.localize('History'),
                                visible: function () {
                                    return entityHistoryIsEnabled();
                                },
                                action: function (data) {
                                    _entityTypeHistoryModal.open({
                                        entityTypeFullName: _entityTypeFullName,
                                        entityId: data.record.todolist.id
                                    });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteTodolist(data.record.todolist);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "todolist.title",
                    name: "title"
                },
                {
                    targets: 2,
                    data: "todolist.description",
                    name: "description"
                },
                {
                    targets: 3,
                    data: "todolist.dueDate",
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
                    data: "todolist.taskId",
                    name: "taskId"
                },
                {
                    targets: 5,
                    data: "todolist.progress",
                    name: "progress"
                },
                {
                    targets: 6,
                    data: "todolist.isCompleted",
                    name: "isCompleted",
                    render: function (isCompleted) {
                        if (isCompleted) {
                            return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
                        }
                        return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
                    }

                },
                {
                    targets: 7,
                    data: "userName",
                    name: "assignedToFk.name"
                }
            ]
        });

        function getTodolists() {
            dataTable.ajax.reload();
        }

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
                data: { Assignedto: $("#assignedTo").val(), Status: $("#status").val(), Priority: $("#priority").val() },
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
                click: function (el) {
                    // when an item is clicked
                    debugger;
                    var data = parseInt(el.getAttribute('data-creatorid'))
                    var data1 = parseInt(el.getAttribute('data-userid'))

                    if (data == abp.session.userId || data1 == abp.session.userId)
                        _createOrEditModal.open({ id: el.getAttribute('data-eid') });

                },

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
                    debugger;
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
                                abp.notify.info(app.localize('SavedSuccessfully'));
                                debugger;
                                abp.event.trigger('app.UpdateTodoVC', { TaskId: id });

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
        });

        function deleteTodolist(todolist) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _todolistsService.delete({
                            id: todolist.id
                        }).done(function () {
                            getTodolists(true);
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
            click: function (el) {
                // when an item is clicked
                debugger;
                var data = parseInt(el.getAttribute('data-creatorid'))
                var data1 = parseInt(el.getAttribute('data-userid'))

                if (data == abp.session.userId || data1 == abp.session.userId)
                    _createOrEditModal.open({ id: el.getAttribute('data-eid') });

            },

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
                            abp.notify.info(app.localize('SavedSuccessfully'));
                            debugger;
                            abp.event.trigger('app.UpdateTodoVC', { TaskId: id });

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
            //[{
            //    'id': '_backlog',
            //    'title': 'Backlog',
            //    'class': 'light-dark',
            //    'item': [{
            //        'title': `
            //                    <div class="d-flex align-items-center">
            //            	        <div class="symbol symbol-success mr-3">
            //            	            <img alt="Pic" src="assets/media/users/300_24.jpg" />
            //            	        </div>
            //            	        <div class="d-flex flex-column align-items-start">
            //            	            <span class="text-dark-50 font-weight-bold mb-1">SEO Optimization</span>
            //            	            <span class="label label-inline label-light-success font-weight-bold">In progress</span>
            //            	        </div>
            //            	    </div>
            //                `,
            //    },
            //    {
            //        'title': `
            //                    <div class="d-flex align-items-center">
            //            	        <div class="symbol symbol-success mr-3">
            //            	            <span class="symbol-label font-size-h4">A.D</span>
            //            	        </div>
            //            	        <div class="d-flex flex-column align-items-start">
            //            	            <span class="text-dark-50 font-weight-bold mb-1">Finance</span>
            //            	            <span class="label label-inline label-light-danger font-weight-bold">Pending</span>
            //            	        </div>
            //            	    </div>
            //                `,
            //    }
            //    ]
            //},
            //{
            //    'id': '_todo',
            //    'title': 'To Do',
            //    'class': 'light-danger',
            //    'item': [{
            //        'title': `
            //                    <div class="d-flex align-items-center">
            //            	        <div class="symbol symbol-success mr-3">
            //            	            <img alt="Pic" src="assets/media/users/300_16.jpg" />
            //            	        </div>
            //            	        <div class="d-flex flex-column align-items-start">
            //            	            <span class="text-dark-50 font-weight-bold mb-1">Server Setup</span>
            //            	            <span class="label label-inline label-light-dark font-weight-bold">Completed</span>
            //            	        </div>
            //            	    </div>
            //                `,
            //    },
            //    {
            //        'title': `
            //                    <div class="d-flex align-items-center">
            //            	        <div class="symbol symbol-success mr-3">
            //            	            <img alt="Pic" src="assets/media/users/300_15.jpg" />
            //            	        </div>
            //            	        <div class="d-flex flex-column align-items-start">
            //            	            <span class="text-dark-50 font-weight-bold mb-1">Report Generation</span>
            //            	            <span class="label label-inline label-light-warning font-weight-bold">Due</span>
            //            	        </div>
            //            	    </div>
            //                `,
            //    }
            //    ]
            //},
            //{
            //    'id': '_working',
            //    'title': 'Working',
            //    'class': 'light-primary',
            //    'item': [{
            //        'title': `
            //                    <div class="d-flex align-items-center">
            //            	        <div class="symbol symbol-success mr-3">
            //                	         <img alt="Pic" src="assets/media/users/300_24.jpg" />
            //            	        </div>
            //            	        <div class="d-flex flex-column align-items-start">
            //            	            <span class="text-dark-50 font-weight-bold mb-1">Marketing</span>
            //            	            <span class="label label-inline label-light-danger font-weight-bold">Planning</span>
            //            	        </div>
            //            	    </div>
            //                `,
            //    },
            //    {
            //        'title': `
            //                    <div class="d-flex align-items-center">
            //            	        <div class="symbol symbol-light-info mr-3">
            //            	            <span class="symbol-label font-size-h4">A.P</span>
            //            	        </div>
            //            	        <div class="d-flex flex-column align-items-start">
            //            	            <span class="text-dark-50 font-weight-bold mb-1">Finance</span>
            //            	            <span class="label label-inline label-light-primary font-weight-bold">Done</span>
            //            	        </div>
            //            	    </div>
            //                `,
            //    }
            //    ]
            //},
            //{
            //    'id': '_done',
            //    'title': 'Done',
            //    'class': 'light-success',
            //    'item': [{
            //        'title': `
            //                    <div class="d-flex align-items-center">
            //            	        <div class="symbol symbol-success mr-3">
            //            	            <img alt="Pic" src="assets/media/users/300_11.jpg" />
            //            	        </div>
            //            	        <div class="d-flex flex-column align-items-start">
            //            	            <span class="text-dark-50 font-weight-bold mb-1">SEO Optimization</span>
            //            	            <span class="label label-inline label-light-success font-weight-bold">In progress</span>
            //            	        </div>
            //            	    </div>
            //                `,
            //    },
            //    {
            //        'title': `
            //                    <div class="d-flex align-items-center">
            //            	        <div class="symbol symbol-success mr-3">
            //            	            <img alt="Pic" src="assets/media/users/300_20.jpg" />
            //            	        </div>
            //            	        <div class="d-flex flex-column align-items-start">
            //            	            <span class="text-dark-50 font-weight-bold mb-1">Product Team</span>
            //            	            <span class="label label-inline label-light-danger font-weight-bold">In progress</span>
            //            	        </div>
            //            	    </div>
            //                `,
            //    }
            //    ]
            //},
            //{
            //    'id': '_deploy',
            //    'title': 'Deploy',
            //    'class': 'light-primary',
            //    'item': [{
            //        'title': `
            //                    <div class="d-flex align-items-center">
            //            	        <div class="symbol symbol-light-warning mr-3">
            //            	            <span class="symbol-label font-size-h4">D.L</span>
            //            	        </div>
            //            	        <div class="d-flex flex-column align-items-start">
            //            	            <span class="text-dark-50 font-weight-bold mb-1">SEO Optimization</span>
            //            	            <span class="label label-inline label-light-success font-weight-bold">In progress</span>
            //            	        </div>
            //            	    </div>
            //                `,
            //    },
            //    {
            //        'title': `
            //                    <div class="d-flex align-items-center">
            //            	        <div class="symbol symbol-light-danger mr-3">
            //            	            <span class="symbol-label font-size-h4">E.K</span>
            //            	        </div>
            //            	        <div class="d-flex flex-column align-items-start">
            //            	            <span class="text-dark-50 font-weight-bold mb-1">Requirement Study</span>
            //            	            <span class="label label-inline label-light-warning font-weight-bold">Scheduled</span>
            //            	        </div>
            //            	    </div>
            //                `,
            //    }
            //    ]
            //}
            //    ]
        });
        debugger
        // kanban.findBoard(2).innerText("auohdoaihdi ");
        //var toDoButton = document.getElementById('addToDo');
        //toDoButton.addEventListener('click', function () {
        //    kanban.addElement(
        //        '_todo', {
        //        'title': `
        //                <div class="d-flex align-items-center">
        //                    <div class="symbol symbol-light-primary mr-3">
        //                        <img alt="Pic" src="assets/media/users/300_14.jpg" />
        //                    </div>
        //                    <div class="d-flex flex-column align-items-start">
        //                        <span class="text-dark-50 font-weight-bold mb-1">Requirement Study</span>
        //                        <span class="label label-inline label-light-success font-weight-bold">Scheduled</span>
        //                    </div>
        //                </div>
        //            `
        //    }
        //    );
        //});

        //var addBoardDefault = document.getElementById('addDefault');
        //addBoardDefault.addEventListener('click', function () {
        //    kanban.addBoards(
        //        [{
        //            'id': '_default',
        //            'title': 'New Board',
        //            'class': 'primary-light',
        //            'item': [{
        //                'title': `
        //                        <div class="d-flex align-items-center">
        //                            <div class="symbol symbol-success mr-3">
        //                                <img alt="Pic" src="assets/media/users/300_13.jpg" />
        //                            </div>
        //                            <div class="d-flex flex-column align-items-start">
        //                                <span class="text-dark-50 font-weight-bold mb-1">Payment Modules</span>
        //                                <span class="label label-inline label-light-primary font-weight-bold">In development</span>
        //                            </div>
        //                        </div>
        //                `}, {
        //                'title': `
        //                        <div class="d-flex align-items-center">
        //                            <div class="symbol symbol-success mr-3">
        //                                <img alt="Pic" src="assets/media/users/300_12.jpg" />
        //                            </div>
        //                            <div class="d-flex flex-column align-items-start">
        //                            <span class="text-dark-50 font-weight-bold mb-1">New Project</span>
        //                            <span class="label label-inline label-light-danger font-weight-bold">Pending</span>
        //                        </div>
        //                    </div>
        //                `}
        //            ]
        //        }]
        //    )
        //});

        //var removeBoard = document.getElementById('removeBoard');
        //removeBoard.addEventListener('click', function () {
        //    kanban.removeBoard('_done');
        //});
    }

    // Public functions
    return {
        init: function () {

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