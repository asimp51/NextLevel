ï»¿(function ($) {
    app.modals.SubTaskModal = function () {
        var _todolistsService = abp.services.app.todolists;

        var _modalManager;
        var _$todolistsTable = $('#SubTasklistsTable');


        this.init = function (modalManager) {
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();
            debugger;
            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L',
            });

            var _viewActionPlanModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/Todolists/GetActionPlanModal',
                modalClass: 'ViewActionPlanModal'
            });

            var _EditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/EditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_EditModal.js',
            modalClass: 'EditTaskModal'
        });

            abp.event.on('app.UpdateSubTaskTodolistModalSaved', function () {
                UpdateSubTaskTodolists();
            });

            function UpdateSubTaskTodolists() {
                dataTable.ajax.reload();
            }
            var dataTable = _$todolistsTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                listAction: {
                    ajaxFunction: _todolistsService.getSubTask,
                    inputFilter: function () {
                        return {
                            filter: $('#TodolistsTableFilter').val(),
                            id: $('#SubTaskId').val(),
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
                    {
                        //   width: 120,
                        targets: 7,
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
                                        debugger
                                        var rev = full.record.assignees.map(function (index, dom) { return index.id })
                                        // const toNumbers = rev.map((i) => Number(i));
                                        // var cir = rev.split(',');
                                        //const toNumbers1 = cir.map((i) => Number(i));
                                        //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                                        //    alert("hello")
                                        //}
                                        if ((($.inArray(abp.session.userId, rev) != -1) || full.record.todolist.creatorUserId == abp.session.userId)) {
                                            return true
                                        }

                                        else {
                                            return false;
                                        }
                                        // return _permissions.edit;
                                    },
                                    action: function (data) {
                                        _EditModal.open({ id: data.record.todolist.id });
                                    }
                                },
                        
                                {
                                    text: app.localize('Delete'),
                                    visible: function (full) {
                                        debugger
                                        var rev = full.record.assignees.map(function (index, dom) { return index.id })
                                        // const toNumbers = rev.map((i) => Number(i));
                                        // var cir = rev.split(',');
                                        //const toNumbers1 = cir.map((i) => Number(i));
                                        //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                                        //    alert("hello")
                                        //}
                                        if ((($.inArray(abp.session.userId, rev) != -1) || full.record.todolist.creatorUserId == abp.session.userId)) {
                                            return true
                                        }

                                        else {
                                            return false;
                                        }
                                        // return _permissions.edit;
                                    },
                                    action: function (data) {
                                        deleteTodolist(data.record.todolist);
                                    }
                                }]
                        }
                    },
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


        }

    }
})(jQuery);



