(function ($) {
    app.modals.CreateOrEditSkillSetResultModal = function () {

        var _skillSetResultsService = abp.services.app.skillSetResults;

        var _modalManager;
        var _$skillSetResultInformationForm = null;

		
		
        function formatState(item) {
        
            if (!item.id) {
                return item.text;
            }
            var profileId = (item.element.title == "" ? null : item.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + item.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + item.text + '</span>'
            );
            return $state;

        }
        function formatState2(state) {
            if (!state.id) {
                return state.text;
            }
            debugger;
            var profileId;
            if (state.id == 1) {
                profileId = '<span><span style="background-color: rgb(167,166,167);color: white" class="badge1 mr-1">0</span> ' + state.text + '</span>'

            }
            else if (state.id == 2) {
                profileId = '<span> <span style="background-color: rgb(181,7,7);color: white" class="badge1 mr-1">1</span>' + state.text + '</span>'

            }
            else if (state.id == 3) {
                profileId = '<span> <span style="background-color: rgb(233,144,19);color: white" class="badge1 mr-1">2</span>' + state.text + '</span>'

            }
            else if (state.id == 4) {
                profileId = '<span> <span style="background-color: rgb(98,195,46);color: white" class="badge1 mr-1">3</span>' + state.text + '</span>'

            }
            else if (state.id == 5) {
                profileId = '<span> <span style="background-color: rgb(106,50,156);color: white" class="badge1 mr-1">4</span>' + state.text + '</span>'

            }



            var $state = $(
                profileId
            );
            return $state;

        }


     

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$skillSetResultInformationForm = _modalManager.getModal().find('form[name=SkillSetResultInformationsForm]');
            _$skillSetResultInformationForm.validate();

            $("#managerId").select2({
                templateResult: formatState,
                templateSelection: formatState

            });
            $(".assessmentList").select2({
                templateResult: formatState2,
                templateSelection: formatState2

            });
        };

		  

        this.save = function () {
            if (!_$skillSetResultInformationForm.valid()) {
                return;
            }

            

            var skillSetResult = _$skillSetResultInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _skillSetResultsService.createOrEdit(
				skillSetResult
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSkillSetResultModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);