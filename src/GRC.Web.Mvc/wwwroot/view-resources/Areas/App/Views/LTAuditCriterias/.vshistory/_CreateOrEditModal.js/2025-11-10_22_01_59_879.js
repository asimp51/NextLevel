ï»¿(function ($) {
    app.modals.CreateOrEditLTAuditCriteriaModal = function () {

        var _ltAuditCriteriasService = abp.services.app.lTAuditCriterias;

        var _modalManager;
        var _$ltAuditCriteriaInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$ltAuditCriteriaInformationForm = _modalManager.getModal().find('form[name=LTAuditCriteriaInformationsForm]');
            _$ltAuditCriteriaInformationForm.validate();
        };

		  

        this.save = function () {
            if (!_$ltAuditCriteriaInformationForm.valid()) {
                return;
            }
            if ($('#LTAuditCriteria_LTAuditTypeId').prop('required') && $('#LTAuditCriteria_LTAuditTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('LTAuditType')));
                return;
            }
            debugger;
            var ltAuditCriteria = _$ltAuditCriteriaInformationForm.serializeFormToObject();
			 _modalManager.setBusy(true);
            _ltAuditCriteriasService.createOrEdit(
                ltAuditCriteria
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
                 abp.event.trigger('app.createOrEditLTAuditCriteriaModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);