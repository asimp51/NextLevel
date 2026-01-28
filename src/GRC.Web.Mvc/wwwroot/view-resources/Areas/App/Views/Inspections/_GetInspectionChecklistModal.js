(function ($) {
    app.modals.SelectInspectionChecklistModal = function () {

        var _inspectionsService = abp.services.app.inspections;
        var _modalManager;
        var _$form;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            _$form = _modalManager.getModal().find('form[id=SelectInspectionChecklistForm]');
        };

        this.save = function () {
            var inspectionId = $('#InspectionId').val();
            var selectedChecklistId = $('input[name="selectedChecklistId"]:checked').val();

            if (!selectedChecklistId) {
                abp.message.warn(app.localize('PleaseSelectChecklist'));
                return;
            }

            _modalManager.setBusy(true);

            _inspectionsService.attachChecklist(inspectionId, selectedChecklistId)
                .done(function () {
                    abp.notify.success(app.localize('ChecklistAttachedSuccessfully'));
                    _modalManager.close();
                    abp.event.trigger('app.inspectionChecklistAttached', {
                        inspectionId: inspectionId,
                        checklistId: selectedChecklistId
                    });
                })
                .always(function () {
                    _modalManager.setBusy(false);
                });
        };
    };
})(jQuery);
