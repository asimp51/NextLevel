ï»¿(function ($) {
    app.modals.CreateOrEditKeyResultModal = function () {

        var _keyResultsService = abp.services.app.keyResults;
        var _objectivesService = abp.services.app.objectives;

        var _modalManager;
        var _$keyResultInformationForm = null;

		        var _KeyResultobjectiveLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KeyResults/ObjectiveLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KeyResults/_KeyResultObjectiveLookupTableModal.js',
            modalClass: 'ObjectiveLookupTableModal'
        });        var _KeyResultuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KeyResults/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KeyResults/_KeyResultUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });
            _$keyResultInformationForm = _modalManager.getModal().find('form[name=KeyResultInformationsForm]');
            _$keyResultInformationForm.validate();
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

		          $('#OpenObjectiveLookupTableButton').click(function () {

            var keyResult = _$keyResultInformationForm.serializeFormToObject();

            _KeyResultobjectiveLookupTableModal.open({ id: keyResult.objectiveId, displayName: keyResult.objectiveDescription }, function (data) {
                _$keyResultInformationForm.find('input[name=objectiveDescription]').val(data.displayName); 
                _$keyResultInformationForm.find('input[name=objectiveId]').val(data.id); 
            });
        });
		
		$('#ClearObjectiveDescriptionButton').click(function () {
                _$keyResultInformationForm.find('input[name=objectiveDescription]').val(''); 
                _$keyResultInformationForm.find('input[name=objectiveId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var keyResult = _$keyResultInformationForm.serializeFormToObject();

            _KeyResultuserLookupTableModal.open({ id: keyResult.userId, displayName: keyResult.userName }, function (data) {
                _$keyResultInformationForm.find('input[name=userName]').val(data.displayName); 
                _$keyResultInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$keyResultInformationForm.find('input[name=userName]').val(''); 
                _$keyResultInformationForm.find('input[name=userId]').val(''); 
        });
		
        abp.event.on('app.AddNewKeyResultModalSaved', function (data) {
            AddKeyResults(data);

        });
        function AddKeyResults(data) {
            _keyResultsService.updateProgress({
                id: data.Id,
                progress: 0,
                // contentType: "application/json; charset=utf-8",
                //data: JSON.stringify({
                //    "Progress": data.from,

                //}),

            }).done(function (data) {
                debugger;
                //  abp.notify.info(app.localize('SavedSuccessfully'));
                //$("#P" + data.id).attr("data-percent", data.progress.toString());
                var dataR = $("#MasterRecordId").val();
                //  $("#progress" + dataR).css('width', data + "%");
                $("#Ob" + dataR).find("td:eq(6) > small").text("Completion with:" + data + "%");

                $("#Ob" + dataR).find("td:eq(6) > div > div").css('width', data + "%");
                 $("#Ob" + dataR).find("td:first").trigger("click");
                setTimeout(function () {
                    $("#Ob" + dataR).find("td:first").trigger("click");
                }, 100); // 100ms delay

            //    abp.event.trigger('app.UpdateObjective', {
            ///        Progress: data,

             //   });
            })
        }
        this.save = function () {

            if (!_$keyResultInformationForm.valid()) {
                return;
            }
            //if ($('#KeyResult_ObjectiveId').prop('required') && $('#KeyResult_ObjectiveId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('Objective')));
            //    return;
            //}
            if ($('#KeyResult_UserId').prop('required') && $('#KeyResult_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            var objectiveId = $("input[name='objectiveId']").val();
            var keyResult = _$keyResultInformationForm.serializeFormToObject();
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('userId'), 'dropdowntree');
            if (dropDownTreeInstance.value != null) {
                var selectedItem = data.find(item => item.id == dropDownTreeInstance.value).id.split("-");
                keyResult.userId = selectedItem[1];
            }
            var Id = $("input[name='Id']").val();
			 _modalManager.setBusy(true);
            _objectivesService.createOrEdit(
				keyResult
             ).done(function (data) {
               abp.notify.success(app.localize('SavedSuccessfully'));
                 _modalManager.close();
                                  debugger;

             //   if (Id == undefined) {
                     abp.event.trigger('app.AddNewKeyResultModalSaved', { Id: data});
             //    }
                 //else
                 //{
                 //    abp.event.trigger('app.AddNewKeyResultModalSaved', { Id: data});

                 //}
           //      $.ajax({
             //        type: "POST",
             //        url: abp.appPath + 'App/Objectives/KeyResultsVC',
             //        dataType: "html",
             //        data: { id: objectiveId },
             //        async: false,
             //        success: function (result) {
                         //debugger

              //           $("#taskManagement").html("");
              //           $("#taskManagement").html(result);
                       

                //     },
                 //    error: function (data) {

                  //   },
       //          });




			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);