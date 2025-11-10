ï»¿(function ($) {
    app.modals.CreateOrEditRiskPostMitigationModal = function () {

        var _riskPostMitigationsService = abp.services.app.riskPostMitigations;

        var _modalManager;
        var _$riskPostMitigationInformationForm = null;

		        var _RiskPostMitigationriskHazardLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskPostMitigations/RiskHazardLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskPostMitigations/_RiskPostMitigationRiskHazardLookupTableModal.js',
            modalClass: 'RiskHazardLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskPostMitigationInformationForm = _modalManager.getModal().find('form[name=RiskPostMitigationInformationsForm]');
            _$riskPostMitigationInformationForm.validate();
        };

		          $('#OpenRiskHazardLookupTableButton').click(function () {

            var riskPostMitigation = _$riskPostMitigationInformationForm.serializeFormToObject();

            _RiskPostMitigationriskHazardLookupTableModal.open({ id: riskPostMitigation.riskHazardId, displayName: riskPostMitigation.riskHazardDescription }, function (data) {
                _$riskPostMitigationInformationForm.find('input[name=riskHazardDescription]').val(data.displayName); 
                _$riskPostMitigationInformationForm.find('input[name=riskHazardId]').val(data.id); 
            });
        });
		
		$('#ClearRiskHazardDescriptionButton').click(function () {
                _$riskPostMitigationInformationForm.find('input[name=riskHazardDescription]').val(''); 
                _$riskPostMitigationInformationForm.find('input[name=riskHazardId]').val(''); 
        });
		


        this.save = function () {
            if (!_$riskPostMitigationInformationForm.valid()) {
                return;
            }
            if ($('#RiskPostMitigation_RiskHazardId').prop('required') && $('#RiskPostMitigation_RiskHazardId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskHazard')));
                return;
            }

            

            var riskPostMitigation = _$riskPostMitigationInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _riskPostMitigationsService.createOrEdit(
				riskPostMitigation
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRiskPostMitigationModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);