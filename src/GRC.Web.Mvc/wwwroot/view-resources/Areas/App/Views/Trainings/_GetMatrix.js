ï»¿(function ($) {
    app.modals.CreateOrEditTrainingModal = function () {

        var _trainingsService = abp.services.app.trainings;

        var _modalManager;
        var _$trainingInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modalId = _modalManager.getModalId();

            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$trainingInformationForm = _modalManager.getModal().find('form[name=TrainingInformationsForm]');
            _$trainingInformationForm.validate();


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
            modal.find(".select2-employee1").select2({
                
                dropdownParent: $('#' + modalId)

            });
        };

		  

       
        
    };
})(jQuery);