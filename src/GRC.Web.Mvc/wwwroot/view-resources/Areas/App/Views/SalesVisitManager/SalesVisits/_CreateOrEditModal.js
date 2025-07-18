(function ($) {
    app.modals.CreateOrEditSalesVisitModal = function () {

        var _salesVisitsService = abp.services.app.salesVisits;

        var _modalManager;
        var _$salesVisitInformationForm = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datepicker({
                autoclose: true,
                format: 'yyyy-mm-dd'
            });

            _$salesVisitInformationForm = _modalManager.getModal().find('form[name=SalesVisitInformationsForm]');
            _$salesVisitInformationForm.validate();
        };

        this.save = function () {
            if (!_$salesVisitInformationForm.valid()) {
                return;
            }

            var salesVisit = _$salesVisitInformationForm.serializeFormToObject();

            _modalManager.setBusy(true);
            _salesVisitsService.createOrEdit(
                salesVisit
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditSalesVisitModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);