ï»¿(function ($) {
    app.modals.ViewRiskModal = function () {

        

        var _modalManager;


        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            var modalId = _modalManager.getModalId();
            debugger;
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

            $("#UserIds").select2({
                templateResult: formatState,
                templateSelection: formatState,
               dropdownParent: $('#' + modalId),


            });

        };

    };
})(jQuery);