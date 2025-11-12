ï»¿(function ($) {
    app.modals.CreateOrEditRiskTypeExampleModal = function () {

        var _riskTypeExamplesService = abp.services.app.riskTypeExamples;

        var _modalManager;
        var _$riskTypeExampleInformationForm = null;

		        var _RiskTypeExampleriskTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskTypeExamples/RiskTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskTypeExamples/_RiskTypeExampleRiskTypeLookupTableModal.js',
            modalClass: 'RiskTypeLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskTypeExampleInformationForm = _modalManager.getModal().find('form[name=RiskTypeExampleInformationsForm]');
            _$riskTypeExampleInformationForm.validate();
        };

		          $('#OpenRiskTypeLookupTableButton').click(function () {

            var riskTypeExample = _$riskTypeExampleInformationForm.serializeFormToObject();

            _RiskTypeExampleriskTypeLookupTableModal.open({ id: riskTypeExample.riskTypeId, displayName: riskTypeExample.riskTypeTitle }, function (data) {
                _$riskTypeExampleInformationForm.find('input[name=riskTypeTitle]').val(data.displayName); 
                _$riskTypeExampleInformationForm.find('input[name=riskTypeId]').val(data.id); 
            });
        });
		
		$('#ClearRiskTypeTitleButton').click(function () {
                _$riskTypeExampleInformationForm.find('input[name=riskTypeTitle]').val(''); 
                _$riskTypeExampleInformationForm.find('input[name=riskTypeId]').val(''); 
        });
		


        this.save = function () {
            if (!_$riskTypeExampleInformationForm.valid()) {
                return;
            }
            if ($('#RiskTypeExample_RiskTypeId').prop('required') && $('#RiskTypeExample_RiskTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskType')));
                return;
            }

            

            var riskTypeExample = _$riskTypeExampleInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _riskTypeExamplesService.createOrEdit(
				riskTypeExample
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRiskTypeExampleModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);