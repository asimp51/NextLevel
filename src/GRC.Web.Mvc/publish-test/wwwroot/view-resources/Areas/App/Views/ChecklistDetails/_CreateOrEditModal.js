(function ($) {
    app.modals.CreateOrEditChecklistDetailModal = function () {

        var _checklistDetailsService = abp.services.app.checklistDetails;

        var _modalManager;
        var _$checklistDetailInformationForm = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            debugger
            var modal = _modalManager.getModal();
            //modal.find('.date-picker').datetimepicker({
            //    locale: abp.localization.currentLanguage.name,
            //    format: 'L'
            //});

            _$checklistDetailInformationForm = _modalManager.getModal().find('form[name=ChecklistDetailForm]');
            _$checklistDetailInformationForm.validate();
        };

        this.save = function () {
            debugger
            if (!_$checklistDetailInformationForm.valid()) {
                return;
            }

            var checklistDetail = _$checklistDetailInformationForm.serializeFormToObject();

            _modalManager.setBusy(true);
            _checklistDetailsService.createOrEdit(
                checklistDetail
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditChecklistDetailModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);
