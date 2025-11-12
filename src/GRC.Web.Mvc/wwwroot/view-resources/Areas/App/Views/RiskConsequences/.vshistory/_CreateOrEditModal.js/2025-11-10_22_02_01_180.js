ï»¿(function ($) {
    app.modals.CreateOrEditRiskConsequenceModal = function () {

        var _riskConsequencesService = abp.services.app.riskConsequences;

        var _modalManager;
        var _$riskConsequenceInformationForm = null;

		        var _RiskConsequenceriskHazardLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskConsequences/RiskHazardLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskConsequences/_RiskConsequenceRiskHazardLookupTableModal.js',
            modalClass: 'RiskHazardLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskConsequenceInformationForm = _modalManager.getModal().find('form[name=RiskConsequenceInformationsForm]');
            _$riskConsequenceInformationForm.validate();
        };

		          $('#OpenRiskHazardLookupTableButton').click(function () {

            var riskConsequence = _$riskConsequenceInformationForm.serializeFormToObject();

            _RiskConsequenceriskHazardLookupTableModal.open({ id: riskConsequence.riskHazardId, displayName: riskConsequence.riskHazardDescription }, function (data) {
                _$riskConsequenceInformationForm.find('input[name=riskHazardDescription]').val(data.displayName); 
                _$riskConsequenceInformationForm.find('input[name=riskHazardId]').val(data.id); 
            });
        });
		
		$('#ClearRiskHazardDescriptionButton').click(function () {
                _$riskConsequenceInformationForm.find('input[name=riskHazardDescription]').val(''); 
                _$riskConsequenceInformationForm.find('input[name=riskHazardId]').val(''); 
        });
		


        this.save = function () {
            if (!_$riskConsequenceInformationForm.valid()) {
                return;
            }
            if ($('#RiskConsequence_RiskHazardId').prop('required') && $('#RiskConsequence_RiskHazardId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskHazard')));
                return;
            }

            

            var riskConsequence = _$riskConsequenceInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _riskConsequencesService.createOrEdit(
				riskConsequence
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRiskConsequenceModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);