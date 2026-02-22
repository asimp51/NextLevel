(function ($) {
    app.modals.CreateOrEditTaskModal = function () {
        var _todolistsService = abp.services.app.todolists;
        var _permissions = {
            create: abp.auth.hasPermission('Pages.Todolists.Create'),
            edit: abp.auth.hasPermission('Pages.Todolists.Edit'),
            'delete': abp.auth.hasPermission('Pages.Todolists.Delete')
        };
        var _modalManager;
        var _$todolistInformationForm = null;
        var _$applicationCommentsesTable = $('#Attachement');

        var _applicationCommentsesService = abp.services.app.applicationCommentses;
        var _$todolistsTable = $('#SubTasklistsTable');
        var _AgendaTaskuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaTasks/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_AgendaTaskUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
         var dropDownTreeObj;
        this.init = function (modalManager) {
            //$(document).on("click" ,'#timekeeper-trigger',function () {
            //    debugger
            //});
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();
            var modal = _modalManager.getModal();

            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L',
            });
            debugger;
           
              var _viewActionPlanModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/GetActionPlanModal',
            modalClass: 'ViewActionPlanModal'
        });
                 //   dropDownTreeObj.zIndex = 1150
           debugger
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });
            //$(".js-range-slider").ionRangeSlider({
            //    type: "single",
            //    min: 0,
            //    max: 100,
            //    from: 65,
            //    grid: true,
            //    step:1,
            //   // hide_min_max: true,
            //  //  hide_from_to: true,
            //    skin: "flat",

            //    onFinish: function (data) {
            //        $('#progress-percentage').text(data.from + '% Complete');
            //    }
            //});

            $("#toggle_fullscreen").click(function (e) {
                debugger;
                e.preventDefault();
                debugger;
                var $this = $(this);
                var parentElement = $this.closest('.modal-dialog');
                if (parentElement.hasClass('modal-xl')) {
                    // Remove the class 'existing-class' from the parent element
                    parentElement.removeClass('modal-xl');
                    parentElement.addClass('modal-fullscreen');
                }
                else if (parentElement.hasClass('modal-fullscreen')) {

                    parentElement.removeClass('modal-fullscreen');
                    parentElement.addClass('modal-xl');
                }

            });
           
            //  var newElement="";
            //$(document).on("click", ".AIbutton", function (e) {
            //    // abp.ui.setBusy();
            //    let data = [];
            //    var id = this.id;
            //    var masterId = $(this).attr("data-id");

            //    _viewActionPlanModal.open({ MasterId: masterId });

            //    e.stopImmediatePropagation();

            //    var source = new EventSource(`${abp.appPath}App/Todolists/GetActionPlan?Task=${id}`);
            //    var eventList = document.getElementById("actionplan");

            //    source.onmessage = function (event) {
            //        var val = event.data;

            //        if (["lengthC", "stopC"].includes(val)) {
            //            source.close();
            //            return;
            //        }

            //        var isNumeric = $.isNumeric(val);

            //        if (isNumeric) {
            //            var linebreak = document.createElement("br");
            //            eventList.appendChild(linebreak);
            //        }

            //        var div = document.createElement("div");
            //        div.classList.add("custom-control", "custom-checkbox");
            //        eventList.appendChild(div);

            //        var checkbox = document.createElement("input");
            //        checkbox.type = "checkbox";
            //        checkbox.name = "name";
            //        checkbox.value = val;
            //        checkbox.id = "default" + val;
            //        checkbox.classList.add("custom-control-input", "form-check-input");
            //        div.appendChild(checkbox);

            //        var label = document.createElement("label");
            //        label.setAttribute("for", "default" + val);
            //        label.classList.add("custom-control-label");

            //        // Filter out unwanted characters
            //        if (!isNumeric && val !== "." && val !== ' "') {
            //            label.textContent = val;
            //        }

            //        div.appendChild(label);
            //    };
            //});
            let data = [];


            $(document).on("click", ".AIbutton", function (e) {
                debugger;
                var id = this.id;
                var masterId = $(this).attr("data-id");

                e.stopImmediatePropagation();

                // Open modal and pass callback function for when modal is shown
                _viewActionPlanModal.open(
                    { MasterId: masterId },
                    null, // getResultCallback
                    function (modal) { // onShownCallback - this runs AFTER modal is fully opened
                        // Show AI overlay animation
                        if (typeof TaskAI !== 'undefined' && TaskAI.show) {
                            TaskAI.show();
                        }

                        // Start the stream only after modal is opened
                        var source = new EventSource(`${abp.appPath}App/Todolists/GetActionPlan?Task=${id}`);
                        var eventList = document.getElementById("actionplan");

                        // Create a closure to maintain state between messages
                        var messageProcessor = (function () {
                            var currentTextGroup = "";
                            var isBulletPoint = false;
                            var checkboxCreated = false;

                            return function (event) {
                                var val = event.data;

                                // Track chunk for AI overlay
                                if (typeof TaskAI !== 'undefined' && TaskAI.onChunk) {
                                    TaskAI.onChunk(val);
                                }

                                if (["lengthC", "stopC"].includes(val)) {
                                    // Before closing, add any remaining text to the current label
                                    if (currentTextGroup && checkboxCreated) {
                                        var labels = eventList.querySelectorAll('label');
                                        if (labels.length > 0) {
                                            labels[labels.length - 1].textContent += currentTextGroup;
                                        }
                                        currentTextGroup = "";
                                    }
                                    // Hide AI overlay
                                    if (typeof TaskAI !== 'undefined' && TaskAI.hide) {
                                        TaskAI.hide();
                                    }
                                    source.close();
                                    return;
                                }

                                var isNumeric = $.isNumeric(val);

                                if (isNumeric) {
                                    // Create checkbox container
                                    var div = document.createElement("div");
                                    div.classList.add("custom-control", "custom-checkbox");
                                    eventList.appendChild(div);

                                    // Create checkbox
                                    var checkbox = document.createElement("input");
                                    checkbox.type = "checkbox";
                                    checkbox.name = "name";
                                    checkbox.value = val;
                                    checkbox.id = "default" + val;
                                    checkbox.classList.add("custom-control-input", "form-check-input");
                                    div.appendChild(checkbox);

                                    // Create empty label (text will be added later)
                                    var label = document.createElement("label");
                                    label.setAttribute("for", "default" + val);
                                    label.classList.add("custom-control-label");
                                    div.appendChild(label);

                                    // Add line break after the checkbox div
                                    var linebreak = document.createElement("br");
                                    eventList.appendChild(linebreak);

                                    checkboxCreated = true;
                                    currentTextGroup = ""; // Reset text group for this checkbox
                                }
                                else if (val !== "." && val !== ' "') {
                                    // Accumulate text for the current label
                                    currentTextGroup += val;

                                    // If we have a checkbox, update its label
                                    if (checkboxCreated) {
                                        var labels = eventList.querySelectorAll('label');
                                        if (labels.length > 0) {
                                            // Remove any leading/trailing whitespace and "-" from the text
                                            labels[labels.length - 1].textContent = currentTextGroup
                                                .replace(/^-/, '') // Remove leading "-"
                                                .trim(); // Remove whitespace
                                        }
                                    }
                                }
                            };
                        })();

                        source.onmessage = messageProcessor;

                        source.onerror = function () {
                            if (typeof TaskAI !== 'undefined' && TaskAI.hide) {
                                TaskAI.hide();
                            }
                            source.close();
                        };
                    }
                );
            });

    $(document).on('change', ".form-check-input", function (e) {
       
                       e.stopImmediatePropagation();
 if(this.checked)
            {
                    var currentRow=$(this).closest("div"); 
                    var col3=currentRow.find("label").text(); // get current row 3rd TD
                     let task = {
                        ParentId: $("#MasterId").val(),
                        MasterRecordId: $("#MasterId").val(),
                        Title: "UnTitled",
                        Description:col3, 
                        ModuleId: $('#ModuleId').val(),
                        AssignedTo: abp.session.userId,
                         Status: 1,
                         Weightage:1
                     };
                    data.push(task)
            }
            else{
                 var currentRow=$(this).closest("div"); 
                    var col3=currentRow.find("label").text(); // get current row 3rd TD
                     let task = {
                         ParentId: $("#MasterId").val(),
                        MasterRecordId: $("#MasterId").val(),

                         Title: "UnTitled",
                         Description: col3,
                         ModuleId: $('#ModuleId').val(),
                         AssignedTo: abp.session.userId,
                         Status: 1,
                         Weightage: 1

                     };
                    data.pop(task)
            }
          
        });
           $(document).on('click', ".save-plan", function (e) {
               abp.ui.setBusy();
               debugger
               e.stopImmediatePropagation();
               var TaskId = $("#MasterId").val();
_todolistsService.createList(data).done(function () {
    _viewActionPlanModal.close();
    debugger
    abp.event.trigger('app.updateDatatable' + TaskId);
    abp.event.trigger('app.UpdateSubtask',  { TaskId: TaskId });
    abp.event.trigger('app.UpdateTodoVC', { TaskId: TaskId, ModuleId: $('#ModuleId').val() });
   

    $("#weightli").show();

                                             

                                            }).always(function () {

                                            });
              
        });

            //modal.find(".Prog").ionRangeSlider({
            //    min: 0,
            //    max: 100,
            //    // from: 550
            //    grid: true,
            //    prefix: "%"
            //});

            _$todolistInformationForm = _modalManager.getModal().find('form[name=TodolistInformationsForm]');
            _$todolistInformationForm.validate();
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
            modal.find(".select2-employee").select2({
                templateResult: formatState,
                templateSelection: formatState,
                dropdownParent: $('#' + modalId)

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

            modal.find(".status-input").select2({
                templateResult: formatState1,
                templateSelection: formatState1,
                dropdownParent: $('#' + modalId)

            });

            function formatState2(state) {
                if (!state.id) {
                    return state.text;
                }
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


        //      $('#assignedTo').on('select2:unselect', function (e) {
        //    debugger
        //    var data = e.params.data;
        //    var Pid = $("#Id").val();

        //         _todoAssigneesService.delete({
        //                   userId: data.id,
        //                   todolistId:Pid
        //                }).done(function () {
                          

        //                    abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                });
            
        //});

            modal.find(".priority-input").select2({
                templateResult: formatState2,
                templateSelection: formatState2,
                dropdownParent: $('#' + modalId)
            });


            abp.event.on('app.updateDocVaultModalSaved', function () {
                getDoclists();
            });


            abp.event.on('app.createOrEditSubTodolistModalSaved', function () {
                getSubTodolists();
            });
        };

        
        function getDoclists() {
            dataTable4.ajax.reload();
        }

        var dataTable4 = _$applicationCommentsesTable.DataTable({
            paging: true,
            serverSide: true,
            bFilter:false,
            processing: true,
            listAction: {
                ajaxFunction: _applicationCommentsesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ApplicationCommentsesTableFilter').val(),
                        commentFilter: $('#CommentFilterId').val(),
                        latitudeFilter: $('#LatitudeFilterId').val(),
                        longitudeFilter: $('#LongitudeFilterId').val(),
                        coordinatesFilter: $('#CoordinatesFilterId').val(),
                        minReadStateFilter: $('#MinReadStateFilterId').val(),
                        maxReadStateFilter: $('#MaxReadStateFilterId').val(),
                        minReceiverReadStateFilter: $('#MinReceiverReadStateFilterId').val(),
                        id:($('#MasterRecordId').val()=="" ? $('#Id').val() :$('#MasterRecordId').val()),
                        moduleId: $('#ModuleId').val(),

                        maxReceiverReadStateFilter: $('#MaxReceiverReadStateFilterId').val(),
                        userNameFilter: $('#UserNameFilterId').val(),
                        userName2Filter: $('#UserName2FilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    targets: 1,
                    data: null,
                    orderable: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('Details'),

                            //    action: function (data) {
                            //        debugger
                            //  //      _viewProjectFileModal.open({ id: data.record.applicationComments.masterRecordId });

                            //    }
                            //},
                            {
                                text: app.localize('Download'),

                                action: function (data) {
                                    DownloadFile(data);
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    //  return _permissions.delete;
                                },
                                action: function (data) {
                                    //  deleteProject(data.record.project);
                                }
                            }]
                    }

               
                },
                {
                    targets: 0,
                    data: "applicationComments.fileName",
                    name: "fileName"
                },
         

            ]
        });
     
        function getSubTodolists() {
            dataTable5.ajax.reload();
        }

       

        var dataTable5 = _$todolistsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _todolistsService.getSubTask,
                inputFilter: function () {
                    return {
                        filter: $('#TodolistsTableFilter').val(),
                        id: $('#Id').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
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
                //{
                //    //   width: 120,
                //    targets: 7,
                //    data: null,
                //    orderable: false,
                //    autoWidth: false,
                //    defaultContent: '',
                //    rowAction: {
                //        cssClass: '',
                //        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                //        items: [
                //            //{
                //            //    text: app.localize('View'),
                //            //    action: function (data) {
                //            //        window.location = "/App/Todolists/ViewTodolist/" + data.record.todolist.id;
                //            //    }
                //            //},
                //            {
                //                text: app.localize('Edit'),
                //                visible: function (full) {
                //                    var rev = full.record.assignees.map(function (index, dom) { return index.id })
                //                    // const toNumbers = rev.map((i) => Number(i));
                //                    // var cir = rev.split(',');
                //                    //const toNumbers1 = cir.map((i) => Number(i));
                //                    //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                //                    //    alert("hello")
                //                    //}
                //                    if ((($.inArray(abp.session.userId, rev) != -1) || _permissions.edit == true)) {
                //                        return true
                //                    }

                //                    else {
                //                        return false;
                //                    }
                //                    // return _permissions.edit;
                //                },
                //                action: function (data) {
                //                    _createOrEditModal.open({ id: data.record.todolist.id });
                //                }
                //            },

                //            {
                //                text: app.localize('Delete'),
                //                visible: function (full) {
                //                    var rev = full.record.assignees.map(function (index, dom) { return index.id })
                //                    // const toNumbers = rev.map((i) => Number(i));
                //                    // var cir = rev.split(',');
                //                    //const toNumbers1 = cir.map((i) => Number(i));
                //                    //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                //                    //    alert("hello")
                //                    //}
                //                    if ((($.inArray(abp.session.userId, rev) != -1) || _permissions.delete == true)) {
                //                        return true
                //                    }

                //                    else {
                //                        return false;
                //                    }
                //                    // return _permissions.edit;
                //                },
                //                action: function (data) {
                //                    deleteTodolist(data.record.todolist.id);
                //                }
                //            }]
                //    }
                //},
                {
                    targets: 0,
                    data: "todolist.title",
                    name: "title",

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
                            return moment.utc(dueDate).local().format('L');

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
                    targets: 4,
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
                            var profilePicture1 = "/Profile/GetDefaultProfilePicture";
                            html += '<a href="#" class="btn-m-s"><img src = "' + profilePicture1 + '" class="profile-image-sm rounded-circle">  </a >';
                            return html;

                        }

                    }


                },
                {
                    targets: 6,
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



        function DownloadFile(data) {
            debugger;
            var xhr = new XMLHttpRequest();
            xhr.open("GET", abp.appPath + "App/Todolists/DownloadFile/?id=" + data.record.applicationComments.id, true);
            xhr.responseType = "blob";
            xhr.onload = function (e) {
                if (this.status == 200) {
                    var blob = this.response;

                    /* Get filename from Content-Disposition header */
                    var filename = "";
                    var disposition = xhr.getResponseHeader('Content-Disposition');
                    if (disposition && disposition.indexOf('attachment') !== -1) {
                        var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                        var matches = filenameRegex.exec(disposition);
                        if (matches != null && matches[1]) filename = matches[1].replace(/['"]/g, '');
                    }

                    // This does the trick
                    var a = document.createElement('a');
                    a.href = window.URL.createObjectURL(blob);
                    a.download = filename;
                    a.dispatchEvent(new MouseEvent('click'));
                }
            }
            xhr.send();

        };
        $(document).on("click", ".addKR", function (e) {
            debugger;
            e.stopImmediatePropagation();
            var transformedValues = [];
            transformedValues.push(abp.session.userId)
            var ModuleId = $('#ModuleId').val();
            var Id = this.id;
            _todolistsService.createOrEdit({
                ParentId: this.id,
                MasterRecordId: this.id,
                ModuleId: $('#ModuleId').val(),
                Description: $('#TodoTitle').val(),
                Title: "UnTitled",
                Weightage: 1,
                User: transformedValues,
                Status: 1
            }).done(function (result) {
                $("#TodoTitle").val("");
                $(".progress-percentage").text(result.progress+ "%");

                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.UpdateTodoVC', { TaskId: Id, ModuleId: ModuleId});


            }).always(function () {
            });
        //    _createOrEditModal.open({ ParentId: this.id, MasterRecordId: this.id, ModuleId: 10 });
        });



        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskModal'
        });
        $('#OpenUserLookupTableButton').click(function () {

            var todolist = _$todolistInformationForm.serializeFormToObject();

            _TodolistuserLookupTableModal.open({ id: todolist.assignedTo, displayName: todolist.userName }, function (data) {
                _$todolistInformationForm.find('input[name=userName]').val(data.displayName);
                _$todolistInformationForm.find('input[name=assignedTo]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$todolistInformationForm.find('input[name=userName]').val('');
            _$todolistInformationForm.find('input[name=assignedTo]').val('');
        });
       abp.event.on('app.UpdateTodoTVC', function (data) {
           UpdateTodoTVC(data);
       });

        abp.event.on('app.UpdateSubtask', function (data) {
            UpdateSubtask(data);
        });
        abp.event.on('app.UpdateWeightage', function (data) {
            UpdateWeightage(data);
        });
       function UpdateTodoTVC(data) {
            debugger;
           _modalManager.setBusy(true);

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Objectives/UpdateTodoVC',
                dataType: "html",
               // contentType: "application/json; charset=utf-8",
                data: { TaskId: data.TaskId, ModuleId: data.ModuleId },
                success: function (data) {
                    debugger;
                    $("#taskManagement").html("");
                    $("#taskManagement").html(data);


                    _modalManager.setBusy(false);

                },
                error: function (data) {
                    abp.ui.clearBusy();

               },
            });

        }

        function UpdateSubtask(data) {
            debugger;
            _modalManager.setBusy(true);

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Todolists/GetSubTasks',
                dataType: "html",
                // contentType: "application/json; charset=utf-8",
                data: { TaskId: data.TaskId},
                success: function (data) {
                    debugger;
                    $("#SubTaskList").html("");
                    $("#SubTaskList").html(data);


                    _modalManager.setBusy(false);

                },
                error: function (data) {
                    abp.ui.clearBusy();

                },
            });

        }


        function UpdateWeightage(data) {
            debugger;
            _modalManager.setBusy(true);

            _todolistsService.updateWeightage({
                id: data.id,
                weightage: data.weightage
            }).done(function (result) {

                $(".progress-percentage").text(result.progress+ "%");

            }).always(function () {
                _modalManager.setBusy(false);

            });
          

        }

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            debugger;

            if (target == "#Tree") {
                _modalManager.setBusy(true);

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Todolists/GetTodoTree',
                    dataType: "html",
                    data: { id: $("#Id").val() },
                    async: false,
                    success: function (response) {
                        debugger
                        _modalManager.setBusy(false);

                        try {
                            const json = JSON.parse(response);
                            const tododata = json.result[0];
                            const data = transformTodoItem(tododata);
                            // Initialize Highcharts Organization Chart
                            // Flatten nested tree data to Highcharts format
                            var flatNodes = [];
                            var connections = [];

                            function flattenTodoTree(node, parentId) {
                                var d = node.data || {};
                                var nodeId = 'todo_' + node.id;

                                var dueDate = d.dueDate ? new Date(d.dueDate).toLocaleDateString() : 'No due date';
                                var status = d.isCompleted ? 'Completed' : 'In Progress';
                                var statusColor = d.isCompleted ? '#10B981' : (d.progress > 50 ? '#F59E0B' : '#EF4444');
                                var priorityColors = { 1: '#EF4444', 2: '#F59E0B', 3: '#10B981', 4: '#3B82F6' };
                                var priorityText = ['High', 'Medium', 'Low'][d.priority - 1] || 'Not Set';
                                var priorityColor = priorityColors[d.priority] || priorityColors[4];
                                var nodeColor = d.isCompleted ? '#2ecc71' : (d.progress > 50 ? '#f39c12' : '#e74c3c');

                                flatNodes.push({
                                    id: nodeId,
                                    title: d.title || 'Untitled Task',
                                    description: d.description || '',
                                    progress: d.progress || 0,
                                    dueDate: dueDate,
                                    status: status,
                                    statusColor: statusColor,
                                    priorityText: priorityText,
                                    priorityColor: priorityColor,
                                    nodeColor: nodeColor,
                                    assignedToName: d.assignedToName || '',
                                    isCompleted: d.isCompleted
                                });

                                if (parentId) {
                                    connections.push([parentId, nodeId]);
                                }

                                if (node.children && node.children.length > 0) {
                                    node.children.forEach(function(child) {
                                        flattenTodoTree(child, nodeId);
                                    });
                                }
                            }

                            flattenTodoTree(data, null);

                            // Build Highcharts organization chart
                            Highcharts.chart('chart', {
                                chart: { type: 'organization', inverted: true, height: 700 },
                                title: { text: '' },
                                credits: { enabled: false },
                                series: [{
                                    type: 'organization',
                                    name: 'Task Hierarchy',
                                    keys: ['from', 'to'],
                                    data: connections,
                                    nodes: flatNodes.map(function(n) {
                                        return {
                                            id: n.id,
                                            color: '#ffffff',
                                            dataLabels: {
                                                useHTML: true,
                                                nodeFormatter: function() {
                                                    var progressBarColor = n.isCompleted ? '#10B981' : (n.progress > 50 ? '#F59E0B' : '#3B82F6');
                                                    var html = '<div style="text-align:left;padding:12px 14px;font-family:Segoe UI,sans-serif;border-left:4px solid ' + n.statusColor + ';min-height:120px;">';
                                                    // Header: Title + Status badge
                                                    html += '<div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:6px;">';
                                                    html += '<b style="font-size:13px;color:#1F2937;max-width:160px;overflow:hidden;text-overflow:ellipsis;white-space:nowrap;">' + n.title + '</b>';
                                                    html += '<span style="background:' + n.statusColor + ';color:#fff;padding:2px 8px;border-radius:10px;font-size:10px;font-weight:600;white-space:nowrap;">' + n.status + '</span>';
                                                    html += '</div>';
                                                    // Description
                                                    if (n.description) {
                                                        html += '<div style="font-size:11px;color:#6B7280;margin-bottom:8px;overflow:hidden;text-overflow:ellipsis;white-space:nowrap;">' + n.description + '</div>';
                                                    }
                                                    // Progress bar
                                                    html += '<div style="margin-bottom:8px;">';
                                                    html += '<div style="display:flex;justify-content:space-between;font-size:10px;color:#6B7280;margin-bottom:3px;"><span>Progress</span><span style="font-weight:600;">' + n.progress + '%</span></div>';
                                                    html += '<div style="height:5px;background:#E5E7EB;border-radius:3px;overflow:hidden;">';
                                                    html += '<div style="height:100%;width:' + n.progress + '%;background:' + progressBarColor + ';border-radius:3px;transition:width 0.3s;"></div>';
                                                    html += '</div></div>';
                                                    // Footer: Due date + Priority
                                                    html += '<div style="display:flex;justify-content:space-between;font-size:10px;color:#9CA3AF;">';
                                                    html += '<span>Due: <span style="color:#4B5563;font-weight:500;">' + n.dueDate + '</span></span>';
                                                    html += '<span>Priority: <span style="color:' + n.priorityColor + ';font-weight:600;">' + n.priorityText + '</span></span>';
                                                    html += '</div>';
                                                    html += '</div>';
                                                    return html;
                                                }
                                            }
                                        };
                                    }),
                                    colorByPoint: false,
                                    nodeWidth: 280,
                                    borderColor: '#E5E7EB',
                                    borderRadius: 8,
                                    shadow: true
                                }],
                                tooltip: {
                                    outside: true,
                                    useHTML: true,
                                    formatter: function() {
                                        var n = flatNodes.find(function(x) { return x.id === this.point.id; }.bind(this));
                                        if (!n) return this.point.name;
                                        var html = '<div style="padding:10px 12px;max-width:280px;font-family:Segoe UI,sans-serif;">';
                                        html += '<div style="font-size:13px;font-weight:600;color:#1F2937;margin-bottom:4px;">' + n.title + '</div>';
                                        if (n.description) html += '<div style="color:#6B7280;font-size:11px;margin-bottom:8px;">' + n.description + '</div>';
                                        html += '<div style="font-size:11px;color:#4B5563;line-height:1.8;">';
                                        html += '<div><b>Status:</b> <span style="color:' + n.statusColor + ';font-weight:600;">' + n.status + '</span></div>';
                                        html += '<div><b>Progress:</b> ' + n.progress + '%</div>';
                                        html += '<div><b>Due:</b> ' + n.dueDate + '</div>';
                                        html += '<div><b>Priority:</b> <span style="color:' + n.priorityColor + ';">' + n.priorityText + '</span></div>';
                                        html += '</div></div>';
                                        return html;
                                    }
                                }
                            });

                            // Layout direction change buttons
                            var layoutBtns = {
                                'layoutTop': true,     // inverted = true (top-down)
                                'layoutBottom': true,   // inverted = true, reversed
                                'layoutLeft': false,    // inverted = false (left-right)
                                'layoutRight': false    // inverted = false, reversed
                            };
                            ['layoutTop', 'layoutBottom', 'layoutLeft', 'layoutRight'].forEach(function(btnId) {
                                var btn = document.getElementById(btnId);
                                if (btn) {
                                    btn.addEventListener('click', function() {
                                        var chart = Highcharts.charts.find(function(c) { return c && c.renderTo && c.renderTo.id === 'chart'; });
                                        if (chart) {
                                            var inverted = (btnId === 'layoutTop' || btnId === 'layoutBottom');
                                            chart.update({ chart: { inverted: inverted } });
                                        }
                                    });
                                }
                            });


                        }
                        catch (error) {
                            console.error('Error loading todo tree:', error);
                        }


                    },
                    error: function (data) {

                    },
                });


            }
            if (target == "#Timer") {
                $('#floating-timekeeper').show();

            }
        });

        function transformTodoItem(item) {
            return {
                id: item.id,
                data: {
                    title: item.title,
                    description: item.description,
                    dueDate: item.dueDate,
                    status: item.status,
                    isCompleted: item.isCompleted,
                    progress: item.progress,
                    priority: item.priority,

                },
              //  assignee: item.assigneeToName,
              //  comments: item.commentCount,
                // other properties...
                children: item.children ? item.children.map(transformTodoItem) : []
            };
        }


        $(document).on("change", '#Progress', function (e) {
            e.stopImmediatePropagation();
            _todolistsService.updateProgress({
                id:$("#Id").val(),
                progress:this.value
            }).done(function () {
                abp.event.trigger('app.UpdateKanbanBoard');

            }).always(function () {
            });
        });

        $(document).on("click", '#alarm-close', function (e) {
            e.stopImmediatePropagation();
            debugger
            var historyItems = [];

            // Loop through each history-item (assuming they are siblings or grouped)
            $('.history-item').each(function () {
                var time = $(this).find('.history-item-time').text().trim();
                var duration = $(this).find('.history-item-duration').text().trim();
                var agendaType = $(this).find('.history-agenda-type').text().trim() 
                if (time && duration) {
                    historyItems.push({
                        time: time,
                        duration: duration,
                        description: agendaType
                    });
                }
            });

            // Convert to JSON
            var jsonData = historyItems;
            _todolistsService.updateTaskHistory({
                TaskHistory: jsonData,
                id: $("#Id").val()

            }).done(function () {

            }).always(function () {
            });
        });

        //$(document).on("change", '#consent', function () {
        //    if (this.checked) {
        //        if (!_$todolistInformationForm.valid()) {
        //            return;
        //        }
        //        if ($('#Todolist_AssignedTo').prop('required') && $('#Todolist_AssignedTo').val() == '') {
        //            abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
        //            return;
        //        }

        //        var todolist = _$todolistInformationForm.serializeFormToObject();

        //        _modalManager.setBusy(true);
        //        _todolistsService.createOrEdit(
        //            todolist
        //        ).done(function () {
        //            abp.notify.info(app.localize('SavedSuccessfully'));
        //            _modalManager.close();
        //            debugger;
        //            abp.event.trigger('app.UpdateKanbanBoard');
        //            abp.event.trigger('app.createOrEditTodoModalSaved');
        //            abp.event.trigger('app.UpdateTodoVC', { TaskId: $('#keyresultId').val() });
        //            abp.event.trigger('app.createOrEditTodolist' + $('#hazardId').val());


        //        }).always(function () {
        //            _modalManager.setBusy(false);
        //        });
        //    }
        //});

        $("#isCompleted").click(function () {
            if (this.checked) {
                $("#status").val('4');
            } else {
                $("#status").val($("#oldStatus").val());
            }
        });

        this.save = function () {
            debugger;

            if (!_$todolistInformationForm.valid()) {
                return;
            }
            if ($("#subTCount").val() > 0 && $("#status").val() == "4") {
                abp.message.warn('You cannot complete this task manually!');

            }
            debugger;
            var IsEditMode = $('#IsEditMode').val();
            if (IsEditMode != "false")
            {
                var Mid = $('#MasterRecordId').val();
                if (typeof CKEDITOR !== 'undefined' && CKEDITOR.instances['comment' + Mid])
                {
                var messageLength = CKEDITOR.instances['comment' + Mid].getData().trim().length;

            if (messageLength != 0) {
                abp.message.warn('Please post the comment before saving');
                return;
            }
            }
        }
            //if (($('#OldProgress').val() != undefined && $('#OldProgress').val() == $('#Progress').val())) {
            //    abp.message.warn("Progress is same.Do you want to update the progess");
            //    return;
            //}
            //if ($('#Todolist_AssignedTo').val() == '') {
            //    abp.message.info(app.localize('{0}IsRequired', app.localize('User')));
            //    return;
            //}
                        var todolist = _$todolistInformationForm.serializeFormToObject();

            debugger
                    var element = document.getElementById('assigned');  
                    if (element) { 
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('assigned'), 'dropdowntree');
            if(dropDownTreeInstance.value!=null)
            {
            var selectedIds = dropDownTreeInstance.value;
          var transformedValues = selectedIds.map(function (val) {  
    var parts = val.split('-');  
    return parts.length > 1 ? parts[1] : null;  
}).filter(function (val) {  
    return val !== null;  
}); 
            
            //todolist.assignedTo = $("#assignedTo").val()
            todolist.User = transformedValues
            }
            }
            var ModuleId = $('#ModuleId').val();
            var Id = $('#Id').val();
            _modalManager.setBusy(true);
            _todolistsService.createOrEdit(
                todolist
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                debugger;
                $("#status").val("")
                $("#Incident_Status").val(3);
                $("#Save-incident").val(3);
                
                $("#TaskH").show();
                 var currentUrl = window.location.href;

            // Check if "Incident" is not present in the URL  
                if (!currentUrl.includes("Incidents") && !currentUrl.includes("Risks")) {
                abp.event.trigger('app.UpdateKanbanBoard');
                abp.event.trigger('app.createOrEditTodoModalSaved');
                abp.event.trigger('app.createOrEditTodolistModalSaved');
               
                if ($('#ModuleId').val() == "3" && currentUrl.includes("Objectives"))
                {
                abp.event.trigger('app.updateDatatable' + $('#keyresultId').val());
                 abp.event.trigger('app.UpdateTodoVC', { TaskId: $('#keyresultId').val(), ModuleId: ModuleId });

                }
                else
                {
                    if ($('#Id').val() != undefined)
                    abp.event.trigger('app.UpdateTodoTVC', { TaskId: $('#Id').val(), ModuleId: ModuleId });

                }
               
               
                }
                abp.event.trigger('app.createOrEditTodolist' + $('#hazardId').val());

                abp.event.trigger('app.createOrEditTodolist');
                abp.event.trigger('app.ShowHideClosure');


            }).always(function () {
                _modalManager.setBusy(false);
            });
        };


        debugger;
        const measure = $('select#measure')
        const ammount = $('input#num')
        const timer = $('#timer')
        const s = $(timer).find('.seconds')
        const m = $(timer).find('.minutes')
        const h = $(timer).find('.hours')

        var seconds = 0
        var minutes = 0
        var hours = 0

        var interval = null;

        var clockType = undefined;

        $('button#start-countdown').on('click', function () {
            if ($(ammount).val() != '' && $(ammount).val() > 0 && $(measure).val() != 0) {
                clockType = 'countdown'
                startClock()
            }
            else if ($(ammount).val() == '') {
                alert('Type in the Ammount')
            }
            else if ($(measure).val() == 0) {
                alert('Select the Unit')
            }
        })

        $('button#start-cronometer').on('click', function () {
            clockType = 'cronometer'
            if ($(ammount).val() != '' && $(measure).val() == 0) {
                alert('Select the Unit')
            } else if ($(ammount).val() > -1) {
                startClock()
            }
        })

        $('button#stop-timer').on('click', function () {
            pauseClock()
        })

        $('button#reset-timer').on('click', function () {
            restartClock()
        })

        $('button#resume-timer').on('click', function () {
            $('button#resume-timer').fadeOut(100)
            $('button#reset-timer').fadeOut(100)
            switch (clockType) {
                case 'countdown':
                    countdown()
                    break
                case 'cronometer':
                    cronometer()
                    break
                default:
                    break;
            }
        })

        function pad(d) {
            return (d < 10) ? '0' + d.toString() : d.toString()
        }

        function startClock() {
            hasStarted = false
            hasEnded = false

            seconds = 0
            minutes = 0
            hours = 0

            switch ($(measure).val()) {
                case 's':
                    if ($(ammount).val() > 3599) {
                        let hou = Math.floor($(ammount).val() / 3600)
                        hours = hou
                        let min = Math.floor(($(ammount).val() - (hou * 3600)) / 60)
                        minutes = min;
                        let sec = ($(ammount).val() - (hou * 3600)) - (min * 60)
                        seconds = sec
                    }
                    else if ($(ammount).val() > 59) {
                        let min = Math.floor($(ammount).val() / 60)
                        minutes = min
                        let sec = $(ammount).val() - (min * 60)
                        seconds = sec
                    }
                    else {
                        seconds = $(ammount).val()
                    }
                    break
                case 'm':
                    if ($(ammount).val() > 59) {
                        let hou = Math.floor($(ammount).val() / 60)
                        hours = hou
                        let min = $(ammount).val() - (hou * 60)
                        minutes = min
                    }
                    else {
                        minutes = $(ammount).val()
                    }
                    break
                case 'h':
                    hours = $(ammount).val()
                    break
                default:
                    break
            }

            if (seconds <= 10 && clockType == 'countdown' && minutes == 0 && hours == 0) {
                $(timer).find('span').addClass('red')
            }

            refreshClock()

            $('.input-wrapper').slideUp(350)
            setTimeout(function () {
                $('#timer').fadeIn(350)
                $('#stop-timer').fadeIn(350)

            }, 350)

            switch (clockType) {
                case 'countdown':
                    countdown()
                    break
                case 'cronometer':
                    cronometer()
                    break
                default:
                    break;
            }
        }

        function restartClock() {
            clear(interval)
            hasStarted = false
            hasEnded = false

            seconds = 0
            minutes = 0
            hours = 0

            $(s).text('00')
            $(m).text('00')
            $(h).text('00')

            $(timer).find('span').removeClass('red')

            $('#timer').fadeOut(350)
            $('#stop-timer').fadeOut(100)
            $('button#resume-timer').fadeOut(100)
            $('button#reset-timer').fadeOut(100)
            setTimeout(function () {
                $('.input-wrapper').slideDown(350)
            }, 350)
        }

        function pauseClock() {
            clear(interval)
            $('#resume-timer').fadeIn()
            $('#reset-timer').fadeIn()
        }

        var hasStarted = false
        var hasEnded = false
        if (hours == 0 && minutes == 0 && seconds == 0 && hasStarted == true) {
            hasEnded = true
        }

        function countdown() {
            hasStarted = true
            interval = setInterval(() => {
                if (hasEnded == false) {
                    if (seconds <= 11 && minutes == 0 && hours == 0) {
                        $(timer).find('span').addClass('red')
                    }

                    if (seconds == 0 && minutes == 0 || (hours > 0 && minutes == 0 && seconds == 0)) {
                        hours--
                        minutes = 59
                        seconds = 60
                        refreshClock()
                    }

                    if (seconds > 0) {
                        seconds--
                        refreshClock()
                    }
                    else if (seconds == 0) {
                        minutes--
                        seconds = 59
                        refreshClock()
                    }
                }
                else {
                    restartClock()
                }

            }, 1000)
        }

        function cronometer() {
            hasStarted = true
            interval = setInterval(() => {
                if (seconds < 59) {
                    seconds++
                    refreshClock()
                }
                else if (seconds == 59) {
                    minutes++
                    seconds = 0
                    refreshClock()
                }

                if (minutes == 60) {
                    hours++
                    minutes = 0
                    seconds = 0
                    refreshClock()
                }

            }, 1000)
        }

        function refreshClock() {
            $(s).text(pad(seconds))
            $(m).text(pad(minutes))
            if (hours < 0) {
                $(s).text('00')
                $(m).text('00')
                $(h).text('00')
            } else {
                $(h).text(pad(hours))
            }

            if (hours == 0 && minutes == 0 && seconds == 0 && hasStarted == true) {
                hasEnded = true
                alert('The Timer has Ended !')
            }
        }

        function clear(intervalID) {
            clearInterval(intervalID)
            console.log('cleared the interval called ' + intervalID)
        }
    };
   

})(jQuery);



