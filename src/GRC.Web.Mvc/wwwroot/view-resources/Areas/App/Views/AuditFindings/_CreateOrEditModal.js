(function ($) {
    app.modals.CreateOrEditAuditFindingModal = function () {

        var _auditFindingsService = abp.services.app.auditFindings;

        var _modalManager;
        var _$auditFindingInformationForm = null;

		        var _AuditFindingchecklistQuestionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/ChecklistQuestionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_AuditFindingChecklistQuestionLookupTableModal.js',
            modalClass: 'ChecklistQuestionLookupTableModal'
        });        var _AuditFindinginternalAuditScheduleLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/InternalAuditScheduleLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_AuditFindingInternalAuditScheduleLookupTableModal.js',
            modalClass: 'InternalAuditScheduleLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$auditFindingInformationForm = _modalManager.getModal().find('form[name=AuditFindingInformationsForm]');
            _$auditFindingInformationForm.validate();
        };

		          $('#OpenChecklistQuestionLookupTableButton').click(function () {

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();

            _AuditFindingchecklistQuestionLookupTableModal.open({ id: auditFinding.checklistQuestionId, displayName: auditFinding.checklistQuestionQuestion }, function (data) {
                _$auditFindingInformationForm.find('input[name=checklistQuestionQuestion]').val(data.displayName); 
                _$auditFindingInformationForm.find('input[name=checklistQuestionId]').val(data.id); 
            });
        });
		
		$('#ClearChecklistQuestionQuestionButton').click(function () {
                _$auditFindingInformationForm.find('input[name=checklistQuestionQuestion]').val(''); 
                _$auditFindingInformationForm.find('input[name=checklistQuestionId]').val(''); 
        });
		
        $('#OpenInternalAuditScheduleLookupTableButton').click(function () {

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();

            _AuditFindinginternalAuditScheduleLookupTableModal.open({ id: auditFinding.internalAuditScheduleId, displayName: auditFinding.internalAuditScheduleAuditPurpose }, function (data) {
                _$auditFindingInformationForm.find('input[name=internalAuditScheduleAuditPurpose]').val(data.displayName); 
                _$auditFindingInformationForm.find('input[name=internalAuditScheduleId]').val(data.id); 
            });
        });
		
		$('#ClearInternalAuditScheduleAuditPurposeButton').click(function () {
                _$auditFindingInformationForm.find('input[name=internalAuditScheduleAuditPurpose]').val(''); 
                _$auditFindingInformationForm.find('input[name=internalAuditScheduleId]').val(''); 
        });
		


        this.save = function () {
            if (!_$auditFindingInformationForm.valid()) {
                return;
            }
            if ($('#AuditFinding_ChecklistQuestionId').prop('required') && $('#AuditFinding_ChecklistQuestionId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ChecklistQuestion')));
                return;
            }
            if ($('#AuditFinding_InternalAuditScheduleId').prop('required') && $('#AuditFinding_InternalAuditScheduleId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('InternalAuditSchedule')));
                return;
            }

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _auditFindingsService.createOrEdit(
				auditFinding
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditAuditFindingModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);