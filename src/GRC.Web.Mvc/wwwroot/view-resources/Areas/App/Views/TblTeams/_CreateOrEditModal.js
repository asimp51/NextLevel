(function ($) {
    app.modals.CreateOrEditTblTeamModal = function () {

        var _tblTeamsService = abp.services.app.tblTeams;

        var _modalManager;
        var _$tblTeamInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$tblTeamInformationForm = _modalManager.getModal().find('form[name=TblTeamInformationsForm]');
            _$tblTeamInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$tblTeamInformationForm.valid()) {
                return;
            }

            var tblTeam = _$tblTeamInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _tblTeamsService.createOrEdit(
				tblTeam
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTblTeamModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);