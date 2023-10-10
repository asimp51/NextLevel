(function ($) {
    app.modals.CreateOrEditTaskModal = function () {
        var _todolistsService = abp.services.app.todolists;

        var _modalManager;
        var _$todolistInformationForm = null;

        var _AgendaTaskuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaTasks/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_AgendaTaskUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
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
            modalId = _modalManager.getModalId();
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

            modal.find(".priority-input").select2({
                templateResult: formatState2,
                templateSelection: formatState2,
                dropdownParent: $('#' + modalId)
            });
        };
        $(document).on("click", ".addKR", function (e) {
            debugger;
            e.stopImmediatePropagation();
            var ModuleId = $('#ModuleId').val();
            var Id = this.id;
            _todolistsService.createOrEdit({
                ParentId: this.id,
                MasterRecordId: this.id,
                ModuleId: $('#ModuleId').val(),
                Title: $('#Title').val(),
                AssignedTo :abp.session.userId,
                Status: 1
            }).done(function () {
                $("#Title").val("");
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.UpdateTodoTVC', { TaskId: Id, ModuleId: ModuleId});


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

       function UpdateTodoTVC(data) {
            debugger;
           abp.ui.setBusy();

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
                    abp.ui.clearBusy();

                },
                error: function (data) {
                    abp.ui.clearBusy();

               },
            });

        }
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
            if ($('#Todolist_AssignedTo').prop('required') && $('#Todolist_AssignedTo').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var todolist = _$todolistInformationForm.serializeFormToObject();
            todolist.assignedTo = $("#assignedTo").val()
            var ModuleId = $('#ModuleId').val();
            _modalManager.setBusy(true);
            _todolistsService.createOrEdit(
                todolist
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                debugger;
                abp.event.trigger('app.UpdateKanbanBoard');
                abp.event.trigger('app.createOrEditTodoModalSaved');
                if ($('#ModuleId').val()=="3")
                {
                abp.event.trigger('app.updateDatatable' + $('#keyresultId').val());
                 abp.event.trigger('app.UpdateTodoVC', { TaskId: $('#keyresultId').val(), ModuleId: ModuleId });

                }
                else
                {
                    abp.event.trigger('app.UpdateTodoTVC', { TaskId: $('#Id').val(), ModuleId: ModuleId });

                }
               
               
                abp.event.trigger('app.createOrEditTodolist' + $('#hazardId').val());


            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);