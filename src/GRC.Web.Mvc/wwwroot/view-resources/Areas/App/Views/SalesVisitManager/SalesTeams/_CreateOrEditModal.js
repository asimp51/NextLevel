(function ($) {
    app.modals.CreateOrEditSalesTeamModal = function () {

        var _salesTeamsService = abp.services.app.salesTeams;

        var _modalManager;
        var _$salesTeamInformationForm = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            _$salesTeamInformationForm = _modalManager.getModal().find('form[name=SalesTeamInformationsForm]');
            _$salesTeamInformationForm.validate();
        };

        this.save = function () {
            if (!_$salesTeamInformationForm.valid()) {
                return;
            }

            var salesTeam = _$salesTeamInformationForm.serializeFormToObject();

            _modalManager.setBusy(true);
            _salesTeamsService.createOrEdit(
                salesTeam
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditSalesTeamModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);