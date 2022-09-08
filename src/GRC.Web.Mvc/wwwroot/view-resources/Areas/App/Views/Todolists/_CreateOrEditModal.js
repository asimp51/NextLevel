(function ($) {
    app.modals.CreateOrEditTaskModal = function () {
        debugger;
        var _todolistsService = abp.services.app.todolists;

        var _modalManager;
        var _$todolistInformationForm = null;

        var _AgendaTaskuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaTasks/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_AgendaTaskUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
        debugger;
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
            debugger;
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
                debugger;
                var profileId;
                if (state.id == 1) {
                     profileId = '<span style="background: rgb(198, 217, 255); color: rgb(32, 68, 141);">🆕 ' + state.text + '</span>'

                }
                else if (state.id == 2) {
                    profileId = '<span style="background: rgb(251, 240, 209); color: rgb(130, 96, 18);">🏃‍ ' + state.text + '</span>'

                }
                else if (state.id == 3) {
                    profileId = '<span style="background: #d36969; color: rgb(35, 109, 56);">🚩 ' + state.text + '</span>'

                }
                else {
                    profileId = '<span style="background: rgb(169, 255, 193); color: rgb(35, 109, 56);">✅  ' + state.text + '</span>'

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
                    profileId = '<span style="background: rgb(169, 255, 193); color: rgb(35, 109, 56);"> ' + state.text + '</span>'

                }
                else if (state.id == 2) {
                    profileId = '<span style="background: rgb(198, 217, 255); color: rgb(32, 68, 141);"> ' + state.text + '</span>'

                }
                else  {
                    profileId = '<span style="background: rgb(251, 240, 209); color: rgb(130, 96, 18);"> ' + state.text + '</span>'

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

            _createOrEditModal.open({ ParentId: this.id, MasterRecordId: this.id, ModuleId: 10 });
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

        this.save = function () {
            if (!_$todolistInformationForm.valid()) {
                return;
            }
            if ($('#Todolist_AssignedTo').prop('required') && $('#Todolist_AssignedTo').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var todolist = _$todolistInformationForm.serializeFormToObject();

            _modalManager.setBusy(true);
            _todolistsService.createOrEdit(
                todolist
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                debugger;
                abp.event.trigger('app.UpdateKanbanBoard');
                abp.event.trigger('app.createOrEditTodoModalSaved');
                abp.event.trigger('app.UpdateTodoVC', { TaskId: $('#Id').val(), ModuleId: $('#ModuleId').val() }); 
                if ($('#ModuleId').val()!="10")
                abp.event.trigger('app.UpdateTodoVC', { TaskId: $('#keyresultId').val(), ModuleId: 2});
                abp.event.trigger('app.createOrEditTodolist' + $('#hazardId').val());


            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);