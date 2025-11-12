(function ($) {
    app.modals.CreateOrEditAutidTypeTranslateModal = function () {

        var _autidTypeTranslatesService = abp.services.app.autidTypeTranslates;

        var _modalManager;
        var _$autidTypeTranslateInformationForm = null;

		        var _AutidTypeTranslateltAuditTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AutidTypeTranslates/LTAuditTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AutidTypeTranslates/_AutidTypeTranslateLTAuditTypeLookupTableModal.js',
            modalClass: 'LTAuditTypeLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$autidTypeTranslateInformationForm = _modalManager.getModal().find('form[name=AutidTypeTranslateInformationsForm]');
            _$autidTypeTranslateInformationForm.validate();
        };

		          $('#OpenLTAuditTypeLookupTableButton').click(function () {

            var autidTypeTranslate = _$autidTypeTranslateInformationForm.serializeFormToObject();

            _AutidTypeTranslateltAuditTypeLookupTableModal.open({ id: autidTypeTranslate.auditTypeId, displayName: autidTypeTranslate.ltAuditTypeAuditTypeName }, function (data) {
                _$autidTypeTranslateInformationForm.find('input[name=ltAuditTypeAuditTypeName]').val(data.displayName); 
                _$autidTypeTranslateInformationForm.find('input[name=auditTypeId]').val(data.id); 
            });
        });
		
		$('#ClearLTAuditTypeAuditTypeNameButton').click(function () {
                _$autidTypeTranslateInformationForm.find('input[name=ltAuditTypeAuditTypeName]').val(''); 
                _$autidTypeTranslateInformationForm.find('input[name=auditTypeId]').val(''); 
        });
		


        this.save = function () {
            if (!_$autidTypeTranslateInformationForm.valid()) {
                return;
            }
            if ($('#AutidTypeTranslate_AuditTypeId').prop('required') && $('#AutidTypeTranslate_AuditTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('LTAuditType')));
                return;
            }

            

            var autidTypeTranslate = _$autidTypeTranslateInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _autidTypeTranslatesService.createOrEdit(
				autidTypeTranslate
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditAutidTypeTranslateModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);