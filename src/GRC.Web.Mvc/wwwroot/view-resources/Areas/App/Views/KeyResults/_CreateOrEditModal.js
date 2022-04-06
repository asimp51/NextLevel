(function ($) {
    app.modals.CreateOrEditKeyResultModal = function () {

        var _keyResultsService = abp.services.app.keyResults;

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

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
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
		


        this.save = function () {
            if (!_$keyResultInformationForm.valid()) {
                return;
            }
            if ($('#KeyResult_ObjectiveId').prop('required') && $('#KeyResult_ObjectiveId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Objective')));
                return;
            }
            if ($('#KeyResult_UserId').prop('required') && $('#KeyResult_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var keyResult = _$keyResultInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _keyResultsService.createOrEdit(
				keyResult
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
                 _modalManager.close();
                 $(".details-control").trigger("click");
               abp.event.trigger('app.createOrEditKeyResultModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);