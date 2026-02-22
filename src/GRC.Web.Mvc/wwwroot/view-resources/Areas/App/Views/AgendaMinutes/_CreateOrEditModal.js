(function ($) {
    app.modals.CreateOrEditAgendaMinuteModal = function () {
        debugger
        var _agendaMinutesService = abp.services.app.agendaMinutes;
        var _$todolistsTable = $('#AllTasks');
        var _todolistsService = abp.services.app.todolists;

        var _managementReviewAgendasService = abp.services.app.managementReviewAgendas;
        var _managementReviewsService = abp.services.app.managementReviews;

        var _agendaTasksService = abp.services.app.agendaTasks;
        //var _$agendaTaskInformationForm = $('form[name=AgendaTaskInformationsForm]');
        //_$agendaTaskInformationForm.validate();

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AgendaTasks.Create'),
            edit: abp.auth.hasPermission('Pages.AgendaTasks.Edit'),
            'delete': abp.auth.hasPermission('Pages.AgendaTasks.Delete')
        };
        var _modalManager;
        var _$agendaMinuteInformationForm = null;



        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();
            debugger;
            modal.find('.modal-title').html("").append($("#agendatitle").val());
            debugger;
            //$("[name='assignTask']").bootstrapSwitch();
            //$("input[name='assignTask']").on('switchChange.bootstrapSwitch', function (event, state) {
            //    if (state) {
            //        $("#kt_repeater_2").show();
            //    } else {
            //        $("#kt_repeater_2").hide();
            //    }
            //})
           // $(".selectpicker").selectpicker();

            $("input[name='assignTask']").on('change', function (event, state) {
                debugger;
                if (event.target.checked) {
                    
                    if ($("#minuteId").val() == "" || $("#minuteId").val() == "0") {
                        abp.notify.warn(app.localize('PleaseSaveTheMinutes'));
                        $("input[name='assignTask']").prop("checked", false)
                    }
                    else {

                        $("#agendatask").show();
                        $("#taskDiv").show();
                        abp.event.trigger('app.UpdateAssign', {
                            id: $("#minuteId").val(),
                            AssignTask:true
                        });
                    }
                }
                else {
                    $("#agendatask").hide();
                    $("#taskDiv").hide();
                    abp.event.trigger('app.UpdateAssign', {
                        id: $("#minuteId").val(),
                        AssignTask: false,
                    });
                }
            })
            debugger
            new PerfectScrollbar('.modal-body');

            //var modal = _modalManager.getModal();
            //modal.find('.date-picker').datetimepicker({
            //    locale: abp.localization.currentLanguage.name,
            //    format: 'L'
            //});
            //  $(".selectpicker").selectpicker();
            CKEDITOR.replace('notes', {
                /**
       Configure CKWebSpeech default settings, if this line is not added 
       by default starts with English-United States (en-us)
       **/
                //ckwebspeech = {
                //    'culture': 'en-us',
                //    'commandvoice': 'okay', // trigger command listener
                //    'commands': [            // action list
                //        // {'[action]': '['text to trigger action']'}
                //        { 'newline': 'new line' },
                //        { 'newparagraph': 'new paragraph' },
                //        { 'undo': 'undo' },
                //        { 'redo': 'redo' }
                //    ]
                //}
            });
            //ClassicEditor
            //    .create(document.querySelector('#AgendaMinute_Notes'))
            //    .then(editor => {
            //        console.log(editor);
            //    })
            //    .catch(error => {
            //        console.error(error);
            //    });
            //ClassicEditor
            //    .create(document.querySelector('#AgendaMinute_Notes'))
            //    .then(editor => {
            //        const toolbarContainer = document.querySelector('.document-editor__toolbar');

            //        toolbarContainer.appendChild(editor.ui.view.toolbar.element);
            //    })
            //    .catch(error => {
            //        console.error(error);
            //    });
            //$('#agendatask').repeater({
            //    initEmpty: false,

            //    show: function () {
            //        $(this).find('.date-picker').datetimepicker({
            //            locale: abp.localization.currentLanguage.name,
            //            format: 'L'
            //        });
            //        $(".selectpicker").selectpicker();

            //        //  $(this).find(".selectpicker").selectpicker('destroy');
            //      //  $('.selectpicker').selectpicker('refresh');
            //        $(this).slideDown();

            //    },

            //    hide: function (deleteElement) {
            //        debugger;

            //        var agendaMinuteid = $(this).find("a").attr("id")
            //        abp.message.confirm(
            //            '',
            //            app.localize('AreYouSure'),
            //            function (isConfirmed) {
            //                if (isConfirmed) {
            //                    _agendaMinutesService.delete({
            //                        id: agendaMinuteid
            //                    }).done(function () {
            //                        $(this).slideUp(deleteElement);
            //                        abp.notify.success(app.localize('SuccessfullyDeleted'));
            //                    });
            //                }
            //            }
            //        );

            //    }
            //});

            //const Dashboard = Uppy.Dashboard;

            //const Webcam = Uppy.Webcam;
            //var options = {
            //    proudlyDisplayPoweredByUppy: false,
            //    target: "#drag-drop-area",
            //    inline: true,
            //    replaceTargetContent: true,
            //    showProgressDetails: true,
            //    note: 'No filetype restrictions.',
            //    height: 100,
            //    metaFields: [
            //        { id: 'name', name: 'Name', placeholder: 'file name' },
            //        { id: 'caption', name: 'Caption', placeholder: 'describe what the image is about' }
            //    ],
            //    browserBackButtonClose: true
            //}

            //var uppyDashboard = Uppy.Core({
            //    autoProceed: true,
            //    restrictions: {
            //        maxFileSize: 5000000, // 5mb
            //        maxNumberOfFiles: 1,
            //        minNumberOfFiles: 1
            //    }
            //});

            //uppyDashboard.use(Dashboard, options);
            //uppyDashboard.use(Webcam, { target: Dashboard });



            _$agendaMinuteInformationForm = _modalManager.getModal().find('form[name=AgendaMinuteInformationsForm]');
            _$agendaMinuteInformationForm.validate();
        };

        //$("input[name='assignTask']").on('switchChange.bootstrapSwitch', function (event, state) {
        //    if (state) {
        //        alert("hello")
        //    } else {
        //        alert("hello not")
        //    }
        //})

        //function deleteAgendaMinute(agendaMinuteid) {
        //    abp.message.confirm(
        //        '',
        //        app.localize('AreYouSure'),
        //        function (isConfirmed) {
        //            if (isConfirmed) {
        //                _agendaMinutesService.delete({
        //                    id: agendaMinuteid
        //                }).done(function () {
        //                    abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                });
        //            }
        //        }
        //    );
        //}
        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAgendaTaskModal'
        });

        var _viewAgendaTaskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaTasks/ViewagendaTaskModal',
            modalClass: 'ViewAgendaTaskModal'
        });

        //var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
        //function entityHistoryIsEnabled() {
        //    return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
        //        abp.custom.EntityHistory &&
        //        abp.custom.EntityHistory.IsEnabled &&
        //        _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        //}

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$todolistsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _todolistsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#TodolistsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        maxMasterRecordIdFilter: $('#minuteId').val(),
                        maxModuleIdFilter:1
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 6,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    orderable: false,
                    render: function (data, type, full, meta) {

                        return `
                            <div class='d-flex'>
                            <a href='javascript:void(0);' class='btn btn-sm  btn-icon btn-inline-block mr-1 deletedata' title='Delete Record' data-id="${full.todolist.id}">
                                 <i class=\"fal fa-trash\"></i>
                             </a>
                            <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata' data-id="${full.todolist.id}" >
                                 <i class=\"fal fa-edit\"></i>
                            </a>
                       
                        </div>`;

                    }
                //    rowAction: {
                //        cssClass: 'btn btn-brand dropdown-toggle',
                //        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                //        items: [
                //            {
                //                text: app.localize('View'),
                //                action: function (data) {
                //                    window.location = "/App/Todolists/ViewTodolist/" + data.record.todolist.id;
                //                }
                //            },
                //            {
                //                text: app.localize('Edit'),
                //                visible: function () {
                //                    return _permissions.edit;
                //                },
                //                action: function (data) {
                //                    window.location = "/App/Todolists/CreateOrEdit/" + data.record.todolist.id;
                //                }
                //            },
                //            //{
                //            //    text: app.localize('History'),
                //            //    visible: function () {
                //            //        return entityHistoryIsEnabled();
                //            //    },
                //            //    action: function (data) {
                //            //        _entityTypeHistoryModal.open({
                //            //            entityTypeFullName: _entityTypeFullName,
                //            //            entityId: data.record.todolist.id
                //            //        });
                //            //    }
                //            //},
                //            {
                //                text: app.localize('Delete'),
                //                visible: function () {
                //                    return _permissions.delete;
                //                },
                //                action: function (data) {
                //                    deleteTodolist(data.record.todolist);
                //                }
                //            }]
                //    }
                },
                {
                    targets: 0,
                    data: "todolist.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "todolist.description",
                    name: "description"
                },
                {
                    targets: 2,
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
                    targets: 3,
                    data: "todolist.status",
                    name: "Status",
                    render: function (Status) {
                        if (Status == 1) {
                            return "New";
                        }
                        if (Status == 2) {
                            return "In Progress";
                        }
                        if (Status == 3) {
                            return "On Hold";
                        }
                         if (Status == 4) {
                            return "Completed";
                        }
                        else
                        return "On Hold";

                        //   return Status + " %";
                    }


                },
                {
                    targets: 4,
                    data: "todolist.priority",
                    name: "Priority",
                    render: function (Priority) {
                        if (Priority == 1) {
                            return '<span><i style="color: rgb(216, 216, 216)" class="fas fa-flag mr-1"></i> Low</span>';
                        }
                        if (Priority == 2) {
                            return '<span><i style="color: rgb(111, 221, 255)" class="fas fa-flag mr-1"></i> Medium</span>';
                        }
                        if (Priority == 3) {
                            return '<span><i style="color: rgb(255, 204, 0)" class="fas fa-flag mr-1"></i> High</span>';
                        }
                        else
                            return '<span><i style="color: rgb(245, 0, 0)" class="fas fa-flag mr-1"></i> Urgent</span>';

                        //   return Status + " %";
                    }
                },
              
               
                {
                    targets: 5,
                    data: "userName",
                    name: "assignedToFk.name"
                }
            ]
        });

         $(document).on('click', '.deletedata', function () {
            var userId = $(this).attr("data-id");

             deleteTodolist(userId);
        });
        function deleteTodolist(todolist) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _todolistsService.delete({
                            id: todolist
                        }).done(function () {
                            getTodolists(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        function getTodolists() {
            dataTable.ajax.reload();
        }

        abp.event.on('app.createOrEditTodoModalSaved', function () {
            getTodolists();
        });


//        var dataTable = _$agendaTasksTable.DataTable({
//            paging: true,
//            serverSide: true,
//            processing: true,
//            searching:false,
//            ajax: function (data, callback, settings) {
//                debugger

//                var filter = $('#AgendaMinuteInformationsForm').serializeFormToObject(true);
//                filter.maxResultCount = data.length;
//                filter.skipCount = data.start;
//                abp.ui.setBusy(_$agendaTasksTable);
//                _agendaTasksService.getAll(filter).done(function (result) {
//                    callback({
//                        recordsTotal: result.totalCount,
//                        recordsFiltered: result.totalCount,
//                        data: result.items
//                    });
//                }).always(function () {
//                    abp.ui.clearBusy(_$agendaTasksTable);
//                });

//            },
//            //listAction: {
//            //    ajaxFunction: _agendaTasksService.getAll,
//            //    inputFilter: function () {
//            //        return {
//            //            filter: $('#AgendaTasksTableFilter').val(),
//            //            minTaskStatusFilter: $('#MinTaskStatusFilterId').val(),
//            //            maxTaskStatusFilter: $('#MaxTaskStatusFilterId').val(),
//            //            minTaskPriorityFilter: $('#MinTaskPriorityFilterId').val(),
//            //            maxTaskPriorityFilter: $('#MaxTaskPriorityFilterId').val(),
//            //            filePathFilter: $('#minuteId').val(),
//            //            taskTitleFilter: $('#TaskTitleFilterId').val(),
//            //            minModuleIdFilter: $('#MinModuleIdFilterId').val(),
//            //            maxModuleIdFilter: $('#MaxModuleIdFilterId').val(),
//            //            minProgressFilter: $('#MinProgressFilterId').val(),
//            //            maxProgressFilter: $('#MaxProgressFilterId').val()
//            //        };
//            //    }
//            //},
//            columnDefs: [
//                {
//                    targets: 5,
//                    title: 'Actions',
//                    orderable: false,
//                    render: function (data, type, full, meta) {
//                        debugger
//                        /*
//                        -- ES6
//                        -- convert using https://babeljs.io online transpiler
//                        return `
//                        <div class='d-flex mt-2'>
//                            <a href='javascript:void(0);' class='btn btn-sm btn-outline-danger mr-2' title='Delete Record'>
//                                <i class="fal fa-times"></i> Delete Record
//                            </a>
//                            <a href='javascript:void(0);' class='btn btn-sm btn-outline-primary mr-2' title='Edit'>
//                                <i class="fal fa-edit"></i> Edit
//                            </a>
//                            <div class='dropdown d-inline-block'>
//                                <a href='#'' class='btn btn-sm btn-outline-primary mr-2' data-toggle='dropdown' aria-expanded='true' title='More options'>
//                                    <i class="fal fa-plus"></i>
//                                </a>
//                                <div class='dropdown-menu'>
//                                    <a class='dropdown-item' href='javascript:void(0);'>Change Status</a>
//                                    <a class='dropdown-item' href='javascript:void(0);'>Generate Report</a>
//                                </div>
//                            </div>
//                        </div>`;
                        	
//                        ES5 example below:	
    
//                        */
//                        return `
//                            <div class='d-flex demo'>
//                            <a href='javascript:void(0);' class='btn btn-sm btn-outline-danger btn-icon btn-inline-block mr-1 deletedata' title='Delete Record' data-id="${full.agendaTask.id}">
//                                 <i class=\"fal fa-times\"></i>
//                             </a>
//                            <a href='javascript:void(0);' class='btn btn-sm btn-outline-primary btn-icon btn-inline-block mr-1 editdata' data-id="${full.agendaTask.id}" title='Edit'>
//                                 <i class=\"fal fa-edit\"></i>
//                            </a>
//`;
//                        //  < div class='dropdown d-inline-block' >\n\t\t\t\t\t\t\t\t < a href = '#' class='btn btn-sm btn-outline-primary btn-icon' data - toggle='dropdown' aria - expanded='true' title = 'More options' > <i class=\"fal fa-plus\"></i></a><div class='dropdown-menu'><a class='dropdown-item' href='javascript:void(0);'>Change Status</a><a class='dropdown-item' href='javascript:void(0);'>Generate Report</a></div></div></div>

//                    }
//                },
//                //{
//                //    width: 120,
//                //    targets: 0,
//                //    data: null,
//                //    orderable: false,
//                //    autoWidth: false,
//                //    defaultContent: '',
//                //    rowAction: {
//                //        cssClass: 'btn btn-brand dropdown-toggle',
//                //        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
//                //        items: [
//                //            {
//                //                text: app.localize('View'),
//                //                action: function (data) {
//                //                    _viewAgendaTaskModal.open({ id: data.record.agendaTask.id });
//                //                }
//                //            },
//                //            {
//                //                text: app.localize('Edit'),
//                //                visible: function () {
//                //                    return _permissions.edit;
//                //                },
//                //                action: function (data) {
//                //                    _createOrEditModal.open({ id: data.record.agendaTask.id,ModuleId:1 });
//                //                }
//                //            },
//                //            {
//                //                text: app.localize('History'),
//                //                visible: function () {
//                //                    return entityHistoryIsEnabled();
//                //                },
//                //                action: function (data) {
//                //                    _entityTypeHistoryModal.open({
//                //                        entityTypeFullName: _entityTypeFullName,
//                //                        entityId: data.record.agendaTask.id
//                //                    });
//                //                }
//                //            },
//                //            {
//                //                text: app.localize('Delete'),
//                //                visible: function () {
//                //                    return _permissions.delete;
//                //                },
//                //                action: function (data) {
//                //                    deleteAgendaTask(data.record.agendaTask);
//                //                }
//                //            }]
//                //    }
//                //},
//                {
//                    targets: 0,
//                    data: "agendaTask.taskTitle",
//                    name: "taskTitle"
//                },
//                {
//                    targets: 1,
//                    data: "agendaTask.taskDetail",
//                    name: "taskDetail"
//                },
//                {
//                    targets: 2,
//                    data: "agendaTask.taskStatus",
//                    name: "taskStatus",
//                    render: function (Status) {
//                        if (Status == 1) {
//                            return "New";
//                        }
//                        if (Status == 2) {
//                            return "In Progress";
//                        }
//                        else
//                            return "Done";

//                            //   return Status + " %";
//                        }

                    
//                },
//                {
//                    targets: 3,
//                    data: "agendaTask.taskPriority",
//                    name: "taskPriority",
//                    render: function (Priority) {
//                        if (Priority == 1) {
//                            return "Low";
//                        }
//                        if (Priority == 2) {
//                            return "Medium";
//                        }
//                        else
//                            return "High";

//                        //   return Status + " %";
//                    }
//                },
//                //{
//                //    targets: 3,
//                //    data: "agendaTask.fileName",
//                //    name: "fileName",
//                //    render: function (Progress) {
//                //        if (Progress) {
//                //            return "<div class='progress progress-xs' data-progressbar-value='" + Progress + "' %><div class='progress-bar'></div></div>";
//                //            //   return Status + " %";
//                //        }

//                //        return "";
//                //    }
//                //},
               
//                {
//                    targets: 4,
//                    data: "userName",
//                    name: "assignedToFk.name"
//                },
//                //{
//                //    targets: 7,
//                //    data: "agendaTask.progress",
//                //    name: "progress",
//                //    render: function (Progress) {
//                //        if (Progress) {
//                //            return "<div class='progress progress-xs' data-progressbar-value='" + Progress + "' %><div class='progress-bar'></div></div>";
//                //            //   return Status + " %";
//                //        }

//                //        return "<div class='progress progress-xs' data-progressbar-value='0'><div class='progress-bar'></div></div>";
//                //    }
//                //}
               
//            ]
//        });

//        function getAgendaTasks() {
//            dataTable.ajax.reload();
//        }

//        abp.event.on('app.createOrEditManagementReviewModalSaved', function () {
//            getAgendaTasks();
//        });
//        $(document).on('click', '.deletedata', function () {
//            var userId = $(this).attr("data-id");

//            deleteAgendaTask(userId);
//        });
//        function deleteAgendaTask(agendaTask) {
//            abp.message.confirm(
//                '',
//                app.localize('AreYouSure'),
//                function (isConfirmed) {
//                    if (isConfirmed) {
//                        _agendaTasksService.delete({
//                            id: agendaTask
//                        }).done(function () {
//                            getAgendaTasks(true);
//                            abp.notify.success(app.localize('SuccessfullyDeleted'));
//                        });
//                    }
//                }
//            );
//        }
        

      

        $(document).on("submit", "#AgendaTaskInformationsForm", function (e) {
            debugger;
            _modalManager.setBusy(true);
            //var options = {
            //    dataType: "html",
            //    data: { summaryItems: getAllTasks() } ,
            //    success: function (response) {
            //        debugger
            //        if (response.success) {
            //            //you can get result and use it now.
            //            abp.message.success(app.localize("FileSavedSuccessfully", response.result));
            //        } else {
            //            abp.message.error(response.error.message);
            //        }
            //    }
            //};
            // inside event callbacks 'this' is the DOM element so we first
            // wrap it in a jQuery object and then invoke ajaxSubmit
            $(this).ajaxSubmit({
                dataType: "html",
                data: { summaryItems: getAllTasks() },
                success: function (response) {
                    debugger
                    _modalManager.setBusy(false);
                    $("#AllTasks").html("");
                    $("#AllTasks").html(response);
                    $("#AgendaTaskInformationsForm")[0].reset();
                    $('.date-picker').val('');

                    $('.date-picker').datetimepicker({
                        locale: abp.localization.currentLanguage.name,
                        format: 'L'
                    });
                    //if (response.success) {
                    //    //you can get result and use it now.
                    //    abp.message.success(app.localize("FileSavedSuccessfully", response.result));
                    //} else {
                    //    abp.message.error(response.error.message);
                    //}
                }
            });

            // !!! Important !!!
            // always return false to prevent standard browser submit and page navigation
           return false;
        });

        //$(document).on("click", "#saveMinBtn", function (e) {
        //    e.preventDefault();
        //    if (!$('form[name=AgendaTaskInformationsForm]').valid()) {
        //        return;
        //    }
        //    var task = getAllTasks();

        //    debugger;
                        
        //    abp.ajax({
        //        type: "POST",
        //        url: abp.appPath + 'App/AgendaTasks/AddTasks',
        //        dataType: "html",
        //        contentType: "application/json; charset=utf-8",
        //        data: JSON.stringify({
        //            "summaryItems": task,

        //        }),
        //        success: function (data) {
        //            //    hideProgress();
        //            $("#AllTasks").html("");
        //            $("#AllTasks").html(data);
        //            //  $("#form2")[0].reset();
        //        },
        //        error: function (data) {


        //        }
        //    });
        //});


        function AddTask() {
            debugger;
            var task = getAllTasks();
         //   showProgress();
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/AgendaTasks/AddTasks',
                dataType: "html",
                contentType: "application/json; charset=utf-8",
                data: JSON.stringify({
                    "summaryItems": task,

                }),
                success: function (data) {
                //    hideProgress();
                    $("#AllTasks").html("");
                    $("#AllTasks").html(data);
                  //  $("#form2")[0].reset();
                },
                error: function (data) {


                }
         });
    }

    

    function getAllTasks() {
        var Tasks = [];
        debugger;
        var count = 0;

        $(".purchaseitemlisttrs").each(function () {
            var current = $(this);
            NewPurchaseItemExist = {
                "MasterRecordId": $("#MasterRecordId" + count).val(),//_Data.variantcode,
                "ModuleId": $("#ModuleId" + count).val(),//_Data.variantcode,
                "TaskStatus": $("#TaskStatus" + count).val(),//_Data.variantcode,
                "TaskTitle": $("#TaskTitle" + count).val(),//_Data.variantcode,
                "TaskDetail": $("#TaskDetail" + count).val(),//_Data.variantcode,
                "TargetDate": $("#TargetDate" + count).val(),//_Data.variantcode,
                "AssignedTo": $("#AssignedTo" + count).val(),//_Data.variantcode,
                "TaskPriority": $("#TaskPriority" + count).val(),//_Data.variantcode,
                "FilePath": $("#FilePath" + count).val(),//_Data.variantcode,
                "IsFile": $("#IsFile" + count).val(),//_Data.variantcode,
                "FileExt": $("#FileExt" + count).val(),//_Data.variantcode,
                "FileName": $("#FileName" + count).val(),//_Data.variantcode,
                "Progress": $("#Progress" + count).val(),//_Data.variantcode,
            };

            count++;

            console.log(NewPurchaseItemExist);
            Tasks.push(NewPurchaseItemExist);
        });
        var agendaTask = $('form[name=AgendaTaskInformationsForm]').serializeFormToObject();
        Tasks.push(agendaTask);
       
        return Tasks;
        }
        var _createOrEditKR = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskModal'
        });

        // AgendaMinutes AI Overlay Helper
        if (typeof AgmAI === 'undefined') {
            var AgmAI = (function () {
                var _tipInterval = null;
                var _progressInterval = null;
                var _currentStep = 1;
                var _overlayCreated = false;

                function _ensureOverlay() {
                    if (_overlayCreated) return;
                    var overlayHtml = '<div id="AgmAIOverlay" style="display:none;position:fixed;top:0;left:0;right:0;bottom:0;background:rgba(255,255,255,0.95);z-index:10500;align-items:center;justify-content:center;">' +
                        '<div style="text-align:center;padding:40px;max-width:420px;">' +
                        '<div style="position:relative;width:120px;height:120px;margin:0 auto 30px;">' +
                        '<div style="position:absolute;top:50%;left:50%;transform:translate(-50%,-50%);width:80px;height:80px;background:linear-gradient(135deg,#667eea 0%,#764ba2 100%);border-radius:50%;display:flex;align-items:center;justify-content:center;z-index:2;box-shadow:0 10px 40px rgba(102,126,234,0.4);">' +
                        '<i class="fas fa-brain" style="font-size:36px;color:white;"></i>' +
                        '</div></div>' +
                        '<h5 id="AgmAITitle" style="color:#333;font-weight:600;">' + app.localize('ZakiIsThinking') + '</h5>' +
                        '<p id="AgmAIStatus" class="text-muted mb-3" style="font-size:14px;">' + app.localize('AIGeneratingMinutes') + '</p>' +
                        '<div style="margin-top:20px;"><div style="height:4px;background:#e9ecef;border-radius:4px;overflow:hidden;margin-bottom:20px;">' +
                        '<div id="AgmAIProgressFill" style="height:100%;background:linear-gradient(90deg,#667eea 0%,#764ba2 100%);border-radius:4px;width:0%;transition:width 0.5s ease;"></div>' +
                        '</div></div>' +
                        '<div style="padding:15px;background:#f8f9fa;border-radius:8px;margin-top:15px;">' +
                        '<small class="text-muted"><i class="fas fa-lightbulb text-warning mr-1"></i> <span id="AgmAITipText">' + app.localize('AITipMinutes') + '</span></small>' +
                        '</div></div></div>';
                    $('body').append(overlayHtml);
                    _overlayCreated = true;
                }

                var _tips = [app.localize('AITipMinutes'), app.localize('AITipAnalyzing'), app.localize('AIStreamingResponse')];

                function _cycleTips() {
                    var idx = 0;
                    _tipInterval = setInterval(function () {
                        idx = (idx + 1) % _tips.length;
                        $('#AgmAITipText').text(_tips[idx]);
                    }, 3500);
                }

                function _autoProgress() {
                    _progressInterval = setInterval(function () {
                        if (_currentStep < 3) {
                            _currentStep++;
                            var pct = Math.min(((_currentStep - 1) / 4) * 100 + 10, 95);
                            $('#AgmAIProgressFill').css('width', pct + '%');
                        } else {
                            clearInterval(_progressInterval);
                        }
                    }, 3000);
                }

                return {
                    show: function (title, statusText) {
                        _ensureOverlay();
                        _currentStep = 1;
                        $('#AgmAITitle').text(title || app.localize('ZakiIsThinking'));
                        $('#AgmAIStatus').text(statusText || app.localize('AIGeneratingMinutes'));
                        $('#AgmAIProgressFill').css('width', '10%');
                        $('#AgmAIOverlay').css('display', 'flex').hide().fadeIn(300);
                        _cycleTips();
                        _autoProgress();
                    },
                    hide: function () {
                        _currentStep = 4;
                        $('#AgmAIProgressFill').css('width', '100%');
                        clearInterval(_tipInterval);
                        clearInterval(_progressInterval);
                        setTimeout(function () {
                            $('#AgmAIOverlay').fadeOut(300);
                        }, 500);
                    }
                };
            })();
        }

        $(document).on("click", ".AIbutton", function (e) {
            e.stopImmediatePropagation();
            if (typeof AgmAI !== 'undefined') { AgmAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingMinutes')); } else { abp.ui.setBusy(); }
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/AgendaMinutes/GetAIData",
                datatype: 'json',
                async: true,
                data: { Notes: CKEDITOR.instances.Notes.getData(), IsGrammer: false },
                success: function (response) {
                    CKEDITOR.instances.Notes.setData(response.result);
                }
            }).always(function () {
                if (typeof AgmAI !== 'undefined') { AgmAI.hide(); } else { abp.ui.clearBusy(); }
            });
        });

        $(document).on("click", ".AIbutton1", function (e) {
            e.stopImmediatePropagation();
            if (typeof AgmAI !== 'undefined') { AgmAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingMinutes')); } else { abp.ui.setBusy(); }
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/AgendaMinutes/GetAIData",
                datatype: 'json',
                async: true,
                data: { Notes: CKEDITOR.instances.Notes.getData(), IsGrammer: true },
                success: function (response) {
                    CKEDITOR.instances.Notes.setData(response.result);
                }
            }).always(function () {
                if (typeof AgmAI !== 'undefined') { AgmAI.hide(); } else { abp.ui.clearBusy(); }
            });
        });



        $(document).on('click', '.editdata', function (e) {
            e.preventDefault()
            e.stopImmediatePropagation()

            var Id = $(this).attr("data-id");

            var id = $("#minuteId").val();
            _createOrEditKR.open({ id: Id, MasterRecordId: id, ModuleId: 1 });
        });
        $('#agendatask').click(function (e) {
            debugger;
            e.preventDefault()
            var id = $("#minuteId").val();
            _createOrEditKR.open({id:null, MasterRecordId: id , ModuleId:1 });

            //$.ajax({
            //    type: "POST",
            //    url: abp.appPath + 'App/AgendaTasks/CreateOrEditModal',
            //    dataType: "html",
            //    contentType: "application/json; charset=utf-8",
            //    //data: JSON.stringify({
            //    //    "id": $(this).data("template-id")
            //    //}),
            //    success: function (data) {
            //        debugger;
            //        $(".agenda").html("");
            //        $(".agenda").html(data);
                   
            //        $(".Prog").ionRangeSlider({
            //            min: 0,
            //            max: 100,
            //            // from: 550
            //            grid: true,
            //            prefix: "%"
            //        });
            //        $('.date-picker').datetimepicker({
            //            locale: abp.localization.currentLanguage.name,
            //            format: 'L'
            //        });
            //        $(".selectpicker").selectpicker();

            //        //$('html, body').animate({
            //        //    'scrollTop': $(".anidiv").offset().top
            //        //}, 500);
            //    },
            //    error: function (data) {

            //    },
            //});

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
                    maxProgressFilter: $('#MaxProgressFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAgendaTaskModalSaved', function () {
            getAgendaTasks();
        });


        abp.event.on('app.UpdateAgendaProgress', function (id) {
            debugger;
            UpdateAgendaProgress(id);
        });
        abp.event.on('app.UpdateMRMProgress', function (id) {
            debugger;
            UpdateMRMProgress(id);
        });
        abp.event.on('app.UpdateAssign', function (data) {
            debugger;
            UpdateIsAssign(data);
        });


        function UpdateIsAssign(data) {
            debugger;

            _agendaMinutesService.updateTask({

                id:data.id,
                assignTask: data.AssignTask
            }).done(function (data) {
                //debugger;
                ////  abp.notify.info(app.localize('SavedSuccessfully'));
                ////$("#P" + data.id).attr("data-percent", data.progress.toString());
                //$("#S" + data.id).html(data.progress)
                //$("#P" + data.id).data('easyPieChart').update(data.progress);


            })

        }

        function UpdateAgendaProgress(itm) {
            debugger;
            
            _managementReviewAgendasService.update({
                id: itm.id
            }).done(function (data) {
                debugger;
              //  abp.notify.info(app.localize('SavedSuccessfully'));
                $("#MeetingAgenda" + data.id).addClass("is-valid");
            //    $("#S" + data.id).html(data.progress)
             //   $("#P" + data.id).data('easyPieChart').update(data.progress);


            })
        
        }


        function UpdateMRMProgress(itm) {
            debugger;

            _managementReviewsService.update({
                id: itm.id
            }).done(function (data) {
                debugger;
                //  abp.notify.info(app.localize('SavedSuccessfully'));
                //$("#P" + data.id).attr("data-percent", data.progress.toString());
                $("#MRMProgress").css("width", data.progress + "%").text(data.progress + "%")
               // $("#P" + data.id).data('easyPieChart').update(data.progress);


            })

        }



        $('#GetAgendaTasksButton').click(function (e) {
            e.preventDefault();
            getAgendaTasks();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getAgendaTasks();
            }
        });


        function getAllTask() {
            var Tasks = [];
            debugger;
            var count = 0;

            $(".purchaseitemlisttrs").each(function () {
                var current = $(this);
                NewPurchaseItemExist = {
                    "masterRecordId": $("#MasterRecordId" + count).val(),//_Data.variantcode,
                    "moduleId": $("#ModuleId" + count).val(),//_Data.variantcode,
                    "taskStatus": $("#TaskStatus" + count).val(),//_Data.variantcode,
                    "taskTitle": $("#TaskTitle" + count).val(),//_Data.variantcode,
                    "taskDetail": $("#TaskDetail" + count).val(),//_Data.variantcode,
                    "targetDate": $("#TargetDate" + count).val(),//_Data.variantcode,
                    "assignedTo": $("#AssignedTo" + count).val(),//_Data.variantcode,
                    "taskPriority": $("#TaskPriority" + count).val(),//_Data.variantcode,
                    "filePath": $("#FilePath" + count).val(),//_Data.variantcode,
                    "isFile": $("#IsFile" + count).val(),//_Data.variantcode,
                    "fileExt": $("#FileExt" + count).val(),//_Data.variantcode,
                    "fileName": $("#FileName" + count).val(),//_Data.variantcode,
                    "progress": $("#Progress" + count).val(),//_Data.variantcode,
                };

                count++;

                console.log(NewPurchaseItemExist);
                Tasks.push(NewPurchaseItemExist);
            });
            //var agendaTask = $('form[name=AgendaTaskInformationsForm]').serializeFormToObject();
            //Tasks.push(agendaTask);

            return Tasks;
        }


        this.save = function () {
            if (!_$agendaMinuteInformationForm.valid()) {
                return;
            }
            debugger;
            $("#Notes").val(CKEDITOR.instances.Notes.getData())
            var agendaMinute = _$agendaMinuteInformationForm.serializeFormToObject();
          //  agendaMinute.agendaTask = getAllTask();
            //debugger;
            //for (i in agendaMinute.Repeated) {
            //    var json = {};
            //    json["Id"] = agendaMinute.Repeated[i].id || '';
            //    json["TaskDetail"] = agendaMinute.Repeated[i].taskDetail || '';
            //    json["TargetDate"] = agendaMinute.Repeated[i].targetDate || '';
            //    json["AssignedTo"] = agendaMinute.Repeated[i].assignedTo || '';

            //    agendaActivity.push(json);
            //}
            //agendaMinute.agendaActivity = agendaActivity,
                _modalManager.setBusy(true);
            _agendaMinutesService.createOrEdit(
                agendaMinute
            ).done(function (data) {
                debugger;
                abp.notify.info(app.localize('SavedSuccessfully'));
                debugger;
             //   _modalManager.close();
                var agid = $("#agendaNoteId").val();
                $("a[id='"+ agid+"'").html("<i class='fal fa-sticky-note'></i> Edit Note");

                $("#minuteId").val(data.id);
               

                
                abp.event.trigger('app.createOrEditTodoModalSaved');
                abp.event.trigger('app.UpdateAgendaProgress', {
                    id: data.agendaId,
                });
                abp.event.trigger('app.UpdateMRMProgress', {
                    id: $("#id").val(),
                });

            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);

