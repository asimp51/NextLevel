ï»¿(function ($) {
    app.modals.ChangeLogoModal = function () {

        var _modalManager;
    

        var _profileService = abp.services.app.profile;

        this.init = function (modalManager) {
            _modalManager = modalManager;

       
        };

        this.save = function () {
            var input = {};
            var selectedRadioId = $("input[name='SelectedUnits']:checked").val();

            debugger
           
               
                input = {
                    OrganizationUnitId: selectedRadioId,
                    UserId: abp.session.userId,
                
                };
            
            
            _profileService.changeLogo(input).done(function () {
             
                _modalManager.close();
            });
        };
    };
})(jQuery);