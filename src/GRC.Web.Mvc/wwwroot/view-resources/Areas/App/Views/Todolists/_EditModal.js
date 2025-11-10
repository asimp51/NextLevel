ï»¿(function ($) {
    app.modals.EditTaskModal = function () {
        var _todolistsService = abp.services.app.todolists;

        var _modalManager;
        var _$todolistInformationForm = null;
        var _$applicationCommentsesTable = $('#Attachement');
        var _applicationCommentsesService = abp.services.app.applicationCommentses;
              var _todoAssigneesService = abp.services.app.todoAssignees;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();
            debugger;
            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L',
            });
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });

            _$todolistInformationForm = _modalManager.getModal().find('form[name=TodolistInformationsForm1]');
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
            //modal.find(".select2-employee").select2({
            //    templateResult: formatState,
            //    templateSelection: formatState,
            //    dropdownParent: $('#' + modalId)

            //});
        //     $('#assignedTos').on('select2:unselect', function (e) {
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



      

        this.save = function () {
            debugger;

            if (!_$todolistInformationForm.valid()) {
                return;
            }
         
          
            var User = [];

            var todolist = _$todolistInformationForm.serializeFormToObject();
            //  $('#assignedTos').trigger('change');


            // $("#assignedTos option:selected").each(function () {

            //    User.push(this.value);
            //});
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('assignedTos'), 'dropdowntree');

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

                    if ($('#ModuleId').val() == "3") {
                        abp.event.trigger('app.updateDatatable' + $('#keyresultId').val());
                        abp.event.trigger('app.UpdateTodoVC', { TaskId: $('#keyresultId').val(), ModuleId: ModuleId });

                    }
                    else {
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


      
    };
   

})(jQuery);



