(function () {
    $(function () {

        var _$agendaTasksTable = $('#AgendaTasksTable');
        var _agendaTasksService = abp.services.app.agendaTasks;
        var _entityTypeFullName = 'GRC.MRM.AgendaTask';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AgendaTasks.Create'),
            edit: abp.auth.hasPermission('Pages.AgendaTasks.Edit'),
            'delete': abp.auth.hasPermission('Pages.AgendaTasks.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaTasks/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAgendaTaskModal'
        });

        var _viewAgendaTaskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaTasks/ViewagendaTaskModal',
            modalClass: 'ViewAgendaTaskModal'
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

        var dataTable = _$agendaTasksTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _agendaTasksService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#AgendaTasksTableFilter').val(),
                        minTaskStatusFilter: $('#MinTaskStatusFilterId').val(),
                        maxTaskStatusFilter: $('#MaxTaskStatusFilterId').val(),
                        minTaskPriorityFilter: $('#MinTaskPriorityFilterId').val(),
                        maxTaskPriorityFilter: $('#MaxTaskPriorityFilterId').val(),
                        filePathFilter: $('#FilePathFilterId').val(),
                        taskTitleFilter: $('#TaskTitleFilterId').val(),
                        minModuleIdFilter: $('#MinModuleIdFilterId').val(),
                        maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
                        minProgressFilter: $('#MinProgressFilterId').val(),
                        maxProgressFilter: $('#MaxProgressFilterId').val(),
                        minMasterRecordIdFilter: $('#minuteId').val(),
                        maxMasterRecordIdFilter: $('#MaxMasterRecordIdFilterId').val(),
                        scoreFilter: $('#ScoreFilterId').val(),
                        minResultTypeFilter: $('#MinResultTypeFilterId').val(),
                        maxResultTypeFilter: $('#MaxResultTypeFilterId').val(),
                        resultTypeNameFilter: $('#ResultTypeNameFilterId').val(),
                        startValueFilter: $('#StartValueFilterId').val(),
                        targetValueFilter: $('#TargetValueFilterId').val(),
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
                                    _viewAgendaTaskModal.open({ id: data.record.agendaTask.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.agendaTask.id });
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
                                        entityId: data.record.agendaTask.id
                                    });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteAgendaTask(data.record.agendaTask);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "agendaTask.taskStatus",
                    name: "taskStatus"
                },
                {
                    targets: 2,
                    data: "agendaTask.taskPriority",
                    name: "taskPriority"
                },
                {
                    targets: 3,
                    data: "agendaTask.filePath",
                    name: "filePath"
                },
                {
                    targets: 4,
                    data: "agendaTask.taskTitle",
                    name: "taskTitle"
                },
                {
                    targets: 5,
                    data: "agendaTask.moduleId",
                    name: "moduleId"
                },
                {
                    targets: 6,
                    data: "agendaTask.progress",
                    name: "progress"
                },
                {
                    targets: 7,
                    data: "agendaTask.masterRecordId",
                    name: "masterRecordId"
                },
                {
                    targets: 8,
                    data: "agendaTask.score",
                    name: "score"
                },
                {
                    targets: 9,
                    data: "agendaTask.resultType",
                    name: "resultType"
                },
                {
                    targets: 10,
                    data: "agendaTask.resultTypeName",
                    name: "resultTypeName"
                },
                {
                    targets: 11,
                    data: "agendaTask.startValue",
                    name: "startValue"
                },
                {
                    targets: 12,
                    data: "agendaTask.targetValue",
                    name: "targetValue"
                },
                {
                    targets: 13,
                    data: "userName",
                    name: "assignedToFk.name"
                }
            ]
        });

        function getAgendaTasks() {
            dataTable.ajax.reload();
        }

        function deleteAgendaTask(agendaTask) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _agendaTasksService.delete({
                            id: agendaTask.id
                        }).done(function () {
                            getAgendaTasks(true);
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

        $('#CreateNewAgendaTaskButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _agendaTasksService
                .getAgendaTasksToExcel({
                    filter: $('#AgendaTasksTableFilter').val(),
                    minTaskStatusFilter: $('#MinTaskStatusFilterId').val(),
                    maxTaskStatusFilter: $('#MaxTaskStatusFilterId').val(),
                    minTaskPriorityFilter: $('#MinTaskPriorityFilterId').val(),
                    maxTaskPriorityFilter: $('#MaxTaskPriorityFilterId').val(),
                    filePathFilter: $('#FilePathFilterId').val(),
                    taskTitleFilter: $('#TaskTitleFilterId').val(),
                    minModuleIdFilter: $('#MinModuleIdFilterId').val(),
                    maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
                    minProgressFilter: $('#MinProgressFilterId').val(),
                    maxProgressFilter: $('#MaxProgressFilterId').val(),
                    minMasterRecordIdFilter: $('#MinMasterRecordIdFilterId').val(),
                    maxMasterRecordIdFilter: $('#MaxMasterRecordIdFilterId').val(),
                    scoreFilter: $('#ScoreFilterId').val(),
                    minResultTypeFilter: $('#MinResultTypeFilterId').val(),
                    maxResultTypeFilter: $('#MaxResultTypeFilterId').val(),
                    resultTypeNameFilter: $('#ResultTypeNameFilterId').val(),
                    startValueFilter: $('#StartValueFilterId').val(),
                    targetValueFilter: $('#TargetValueFilterId').val(),
                    userNameFilter: $('#UserNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAgendaTaskModalSaved', function () {
            getAgendaTasks();
        });

        $('#GetAgendaTasksButton').click(function (e) {
            e.preventDefault();
            getAgendaTasks();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getAgendaTasks();
            }
        });
    });
})();

//function arrayToObject(arr) {
//    var status = [];
//    for (var i = 0; i < arr.length; ++i) {
//        var obj = {};
//        obj["id"] = arr[i].id;
//        obj["title"] = arr[i].title;
//        var obj2 = {};
//        for (var j = 0; j < arr[i].item.length; ++j) {
//            obj2["id"] = arr[i].item[j].id;
//            obj2["title"] = arr[i].item[j].title;
//            obj2["username"] = arr[i].item[j].username
//            obj["item"] = obj2;
//        }
//        status.push(obj);
//    }
//    return status;
//}
"use strict";

// Class definition

var KTKanbanBoardDemo = function () {
    // Private functions


    var _demo4 = function () {
        var Kdata;
        debugger;
        abp.ui.setBusy();

        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/AgendaTasks/GetTasks',
            dataType: "json",
            traditional: true,
            async: false,
            // contentType: "application/json; charset=utf-8",
            //  data: { MasterRecordId: data.MasterRecordId },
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
            addItemButton: true,
            buttonContent: '+',
            buttonClick: function (el, boardId) {
                debugger;
                console.log(el);
                console.log(boardId);
                // create a form to enter element
                var formItem = document.createElement("form");
                formItem.setAttribute("class", "itemform");
                formItem.innerHTML =
                    '<div class="form-group"><textarea class="form-control" rows="2" autofocus></textarea></div><div class="form-group"><button type="submit" class="btn btn-primary btn-xs pull-right">Submit</button><button type="button" id="CancelBtn" class="btn btn-default btn-xs pull-right">Cancel</button></div>';
                kanban.addForm(boardId, formItem);
                formItem.addEventListener("submit", function (e) {
                    e.preventDefault();
                    var text = e.target[0].value;
                    kanban.addElement(boardId, {
                        title: text
                    });
                    formItem.parentNode.removeChild(formItem);
                });
                document.getElementById("CancelBtn").onclick = function () {
                    formItem.parentNode.removeChild(formItem);
                };
            },
            click: function (el) {
                // when an item is clicked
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
            },

            dropEl: function (el, target, source, sibling) {
                // when an item is dropped
                var data = parseInt(el.getAttribute('data-userid'))
                if (data != abp.session.userId)
                    kanban.drake.cancel(true);
                return;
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
        }
    };
}();

jQuery(document).ready(function () {
    KTKanbanBoardDemo.init();
});
