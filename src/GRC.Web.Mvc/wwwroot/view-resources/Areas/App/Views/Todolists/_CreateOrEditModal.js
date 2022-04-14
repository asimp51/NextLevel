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
            function formatState1(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId = (state.element.title == "" ? null : state.element.title)
                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;
                var $state = $(
                    '<span><img class="profile-image-sm rounded-circle" /> <span></span></span>'
                );

                // Use .text() instead of HTML string concatenation to avoid script injection issues
                $state.find("span").text(state.text);
                $state.find("img").attr("src", profilePicture);

                return $state;
            }


            modal.find(".select2-employee").select2({
                templateResult: formatState,
                templateSelection: formatState1

            });
        };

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
                abp.event.trigger('app.UpdateTodoVC', { TaskId: $('#keyresultId').val() });


            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);