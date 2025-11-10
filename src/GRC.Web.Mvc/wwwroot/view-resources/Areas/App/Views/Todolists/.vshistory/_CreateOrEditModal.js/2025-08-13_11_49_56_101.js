ï»¿(function ($) {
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


            $(document).on("click", ".AIbutton", function (e) {
                debugger;
                let data = [];
                var id = this.id;
                var masterId = $(this).attr("data-id");

                e.stopImmediatePropagation();

                // Open modal and pass callback function for when modal is shown
                _viewActionPlanModal.open(
                    { MasterId: masterId },
                    null, // getResultCallback
                    function (modal) { // onShownCallback - this runs AFTER modal is fully opened
                        debugger;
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

                                if (["lengthC", "stopC"].includes(val)) {
                                    // Before closing, add any remaining text to the current label
                                    if (currentTextGroup && checkboxCreated) {
                                        var labels = eventList.querySelectorAll('label');
                                        if (labels.length > 0) {
                                            labels[labels.length - 1].textContent += currentTextGroup;
                                        }
                                        currentTextGroup = "";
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
                            // Initialize ApexCharts
                            //const data = {
                            //    id: 'ms',
                            //    data: {
                            //        imageURL: 'https://i.pravatar.cc/300?img=68',
                            //        name: 'Margret Swanson',
                            //    },
                            //    options: {
                            //        nodeBGColor: '#cdb4db',
                            //        nodeBGColorHover: '#cdb4db',
                            //    },
                            //    children: [
                            //        {
                            //            id: 'mh',
                            //            data: {
                            //                imageURL: 'https://i.pravatar.cc/300?img=69',
                            //                name: 'Mark Hudson',
                            //            },
                            //            options: {
                            //                nodeBGColor: '#ffafcc',
                            //                nodeBGColorHover: '#ffafcc',
                            //            },
                            //            children: [
                            //                {
                            //                    id: 'kb',
                            //                    data: {
                            //                        imageURL: 'https://i.pravatar.cc/300?img=65',
                            //                        name: 'Karyn Borbas',
                            //                    },
                            //                    options: {
                            //                        nodeBGColor: '#f8ad9d',
                            //                        nodeBGColorHover: '#f8ad9d',
                            //                    },
                            //                },
                            //                {
                            //                    id: 'cr',
                            //                    data: {
                            //                        imageURL: 'https://i.pravatar.cc/300?img=60',
                            //                        name: 'Chris Rup',
                            //                    },
                            //                    options: {
                            //                        nodeBGColor: '#c9cba3',
                            //                        nodeBGColorHover: '#c9cba3',
                            //                    },
                            //                },
                            //            ],
                            //        },
                            //        {
                            //            id: 'cs',
                            //            data: {
                            //                imageURL: 'https://i.pravatar.cc/300?img=59',
                            //                name: 'Chris Lysek',
                            //            },
                            //            options: {
                            //                nodeBGColor: '#00afb9',
                            //                nodeBGColorHover: '#00afb9',
                            //            },
                            //            children: [
                            //                {
                            //                    id: 'Noah_Chandler',
                            //                    data: {
                            //                        imageURL: 'https://i.pravatar.cc/300?img=57',
                            //                        name: 'Noah Chandler',
                            //                    },
                            //                    options: {
                            //                        nodeBGColor: '#84a59d',
                            //                        nodeBGColorHover: '#84a59d',
                            //                    },
                            //                },
                            //                {
                            //                    id: 'Felix_Wagner',
                            //                    data: {
                            //                        imageURL: 'https://i.pravatar.cc/300?img=52',
                            //                        name: 'Felix Wagner',
                            //                    },
                            //                    options: {
                            //                        nodeBGColor: '#0081a7',
                            //                        nodeBGColorHover: '#0081a7',
                            //                    },
                            //                },
                            //            ],
                            //        },
                            //    ],
                            //};

                            // Initialize ApexTree with documentation-compliant configuration
                            const options = {
                                width: 1050,
                                height: 700,
                                direction: 'top',
                                enableExpandCollapse: true,
                                contentKey: 'data', // Changed to match your data's title property
                                siblingSpacing: 30,
                                childrenSpacing: 70,
                                highlightOnHover: true,
                                nodeWidth: 300,
                                nodeHeight: 200,
         //                       nodeTemplate: (content) =>
         //                           `<div style='display: flex;flex-direction: column;gap: 10px;justify-content: center;align-items: center;height: 100%;'>
         // <img style='width: 50px;height: 50px;border-radius: 50%;' src='${content.imageURL}' alt='' />
         // <div style="font-weight: bold; font-family: Arial; font-size: 14px">${content.name}</div>
         //</div>`,
                                canvasStyle: 'background: #f6f6f6;',
                                enableToolbar: true,
                                nodeTemplate: (node) => {
                                    // Format dates and status
                                    const dueDate = node.dueDate ? new Date(node.dueDate).toLocaleDateString() : "No due date";
                                    const status = node.isCompleted ? "Completed" : "In Progress";
                                    const statusColor = node.isCompleted ? "#10B981" : (node.progress > 50 ? "#F59E0B" : "#EF4444");
                                    const priorityColors = {
                                        1: "#EF4444", // High - Red
                                        2: "#F59E0B", // Medium - Orange
                                        3: "#10B981", // Low - Green
                                        4: "#3B82F6"  // Default - Blue
                                    };
                                    const priorityText = ["High", "Medium", "Low"][node.priority - 1] || "Not Set";
                                    const priorityColor = priorityColors[node.priority] || priorityColors[4];

                                    return `
    <div style="
        height: 100%;
        display: flex;
        flex-direction: column;
        padding: 16px;
        background: white;
        border-radius: 10px;
        box-shadow: 0 4px 12px rgba(0,0,0,0.15);
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        color: #374151;
        border-left: 5px solid ${priorityColor};
        transition: transform 0.2s ease-in-out;
    ">
        <!-- Title Row -->
        <div style="
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 10px;
        ">
            <h3 style="
                margin: 0;
                font-size: 16px;
                font-weight: 600;
                color: #111827;
            ">${node.title || 'Untitled Task'}</h3>
            
            <span style="
                background: ${statusColor};
                color: white;
                padding: 4px 10px;
                border-radius: 12px;
                font-size: 12px;
                font-weight: 500;
            ">${status}</span>
        </div>
        
        <!-- Description -->
        ${node.description ? `
        <div style="
            font-size: 13px;
            color: #6B7280;
            margin-bottom: 12px;
            line-height: 1.5;
        ">${node.description}</div>
        ` : ''}

        <!-- Progress Bar -->
        <div style="margin-bottom: 12px;">
            <div style="
                display: flex;
                justify-content: space-between;
                margin-bottom: 6px;
                font-size: 12px;
                font-weight: 500;
            ">
                <span>Progress</span>
                <span>${node.progress || 0}%</span>
            </div>
            <div style="
                height: 8px;
                background: #E5E7EB;
                border-radius: 4px;
                overflow: hidden;
            ">
                <div style="
                    height: 100%;
                    width: ${node.progress || 0}%;
                    background: ${statusColor};
                    border-radius: 4px;
                "></div>
            </div>
        </div>
        
        <!-- Metadata Row -->
        <div style="
            display: flex;
            justify-content: space-between;
            font-size: 12px;
            color: #6B7280;
        ">
            <!-- Left Column -->
            <div>
                <div style="margin-bottom: 6px;">
                    <span style="display: inline-block; width: 70px; font-weight: 500;">Due:</span>
                    <strong>${dueDate}</strong>
                </div>
                <div>
                    <span style="display: inline-block; width: 70px; font-weight: 500;">Priority:</span>
                    <strong style="color: ${priorityColor}">${priorityText}</strong>
                </div>
            </div>
            
            <!-- Right Column -->
            <div style="text-align: right;">
                ${node.assignedToName ? `
                <div style="
                    display: flex;
                    align-items: center;
                    justify-content: flex-end;
                    margin-bottom: 6px;
                ">
                    <span style="margin-right: 8px;">Assigned to:</span>
                    <div style="
                        width: 24px;
                        height: 24px;
                        border-radius: 50%;
                        background: #E5E7EB;
                        display: flex;
                        align-items: center;
                        justify-content: center;
                        color: #6B7280;
                        font-size: 12px;
                        font-weight: bold;
                    ">${node.assignedToName.charAt(0).toUpperCase()}</div>
                </div>
                ` : ''}
                
                ${node.commentCount > 0 ? `
                <div>
                    <span>${node.commentCount} comment${node.commentCount !== 1 ? 's' : ''}</span>
                </div>
                ` : ''}
            </div>
        </div>
    </div>
    `;


                                   
                                },
                                nodeBGColor: (nodeData) => {
                                    return nodeData.isCompleted ? "#2ecc71" :
                                        nodeData.progress > 50 ? "#f39c12" : "#e74c3c";
                                },
                                nodeBGColorHover: (nodeData) => {
                                    return nodeData.isCompleted ? "#27ae60" :
                                        nodeData.progress > 50 ? "#e67e22" : "#c0392b";
                                },
                                borderWidth: 1,
                                borderStyle: 'solid',
                                borderRadius: '5px',
                                borderColor: '#ffffff',
                                borderColorHover: '#ffffff',
                                edgeColor: '#bdc3c7',
                                edgeColorHover: '#95a5a6',
                                enableTooltip: true,
                                tooltipTemplate: (nodeData) => {
                                    const dueDate = nodeData.dueDate ? new Date(nodeData.dueDate).toLocaleDateString() : "No due date";
                                    const status = nodeData.isCompleted ? "Completed" :
                                        nodeData.progress > 0 ? "In Progress" : "Not Started";

                                    return `
      <div style="padding: 10px; background: white; border-radius: 5px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); max-width: 250px">
        <div style="font-weight: bold; margin-bottom: 5px; color: #2c3e50">${nodeData.title || 'Untitled'}</div>
        ${nodeData.description ? `<div style="color: #7f8c8d; margin-bottom: 8px">${nodeData.description}</div>` : ''}
        <div><strong>Status:</strong> <span style="color: ${status === "Completed" ? "#2ecc71" :
                                            status === "In Progress" ? "#f39c12" : "#e74c3c"
                                        }">${status}</span></div>
        <div><strong>Progress:</strong> ${nodeData.progress || 0}%</div>
        <div><strong>Due Date:</strong> ${dueDate}</div>
        <div><strong>Priority:</strong> ${nodeData.priority || "N/A"}</div>
        ${nodeData.weightage ? `<div><strong>Weightage:</strong> ${nodeData.weightage} (${nodeData.weightagePercentage}%)</div>` : ''}
      </div>
    `;
                                },
                                tooltipMaxWidth: 300,
                                tooltipBorderColor: '#bdc3c7',
                                tooltipBGColor: '#ffffff',
                                fontSize: '14px',
                                fontFamily: 'Segoe UI, Tahoma, Geneva, Verdana, sans-serif',
                                fontWeight: 400,
                                fontColor: '#ffffff'
                            };

                            const tree = new ApexTree(document.getElementById('chart'), options);
                           // const transformedData = transformTodoItem(tododata);

                            const graph = tree.render(data);
                            document.getElementById('layoutTop').addEventListener('click', (e) => {
                                graph.changeLayout('top');
                            });
                            document.getElementById('layoutBottom').addEventListener('click', (e) => {
                                graph.changeLayout('bottom');
                            });

                            document.getElementById('layoutLeft').addEventListener('click', (e) => {
                                graph.changeLayout('left');
                            });
                            document.getElementById('layoutRight').addEventListener('click', (e) => {
                                graph.changeLayout('right');
                            });

                                // Center and fit the tree initially
                                //setTimeout(() => {
                                //    tree.zoomToFit();
                                //}, 100);
                            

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
               
               
                abp.event.trigger('app.createOrEditTodolist' + $('#hazardId').val());
                }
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



