ï»¿(function ($) {
    app.modals.CreateOrEditRiskCauseModal = function () {

        var _riskCausesService = abp.services.app.riskCauses;

        var _modalManager;
        var _$riskCauseInformationForm = null;

		        var _RiskCauseriskHazardLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskCauses/RiskHazardLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskCauses/_RiskCauseRiskHazardLookupTableModal.js',
            modalClass: 'RiskHazardLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskCauseInformationForm = _modalManager.getModal().find('form[name=RiskCauseInformationsForm]');
            _$riskCauseInformationForm.validate();
        };

		          $('#OpenRiskHazardLookupTableButton').click(function () {

            var riskCause = _$riskCauseInformationForm.serializeFormToObject();

            _RiskCauseriskHazardLookupTableModal.open({ id: riskCause.riskHazardId, displayName: riskCause.riskHazardDescription }, function (data) {
                _$riskCauseInformationForm.find('input[name=riskHazardDescription]').val(data.displayName); 
                _$riskCauseInformationForm.find('input[name=riskHazardId]').val(data.id); 
            });
        });
		
		$('#ClearRiskHazardDescriptionButton').click(function () {
                _$riskCauseInformationForm.find('input[name=riskHazardDescription]').val(''); 
                _$riskCauseInformationForm.find('input[name=riskHazardId]').val(''); 
        });
		


        this.save = function () {
            if (!_$riskCauseInformationForm.valid()) {
                return;
            }
            if ($('#RiskCause_RiskHazardId').prop('required') && $('#RiskCause_RiskHazardId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskHazard')));
                return;
            }

            

            var riskCause = _$riskCauseInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _riskCausesService.createOrEdit(
				riskCause
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRiskCauseModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);