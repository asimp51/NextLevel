(function ($) {
    app.modals.CreateOrEditRiskAppetiteModal = function () {

        var _riskAppetitesService = abp.services.app.riskAppetites;

        var _modalManager;
        var _$riskAppetiteInformationForm = null;

		        var _RiskAppetiteriskTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskAppetites/RiskTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskAppetites/_RiskAppetiteRiskTypeLookupTableModal.js',
            modalClass: 'RiskTypeLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskAppetiteInformationForm = _modalManager.getModal().find('form[name=RiskAppetiteInformationsForm]');
            _$riskAppetiteInformationForm.validate();
        };

		          $('#OpenRiskTypeLookupTableButton').click(function () {

            var riskAppetite = _$riskAppetiteInformationForm.serializeFormToObject();

            _RiskAppetiteriskTypeLookupTableModal.open({ id: riskAppetite.riskTypeId, displayName: riskAppetite.riskTypeTitle }, function (data) {
                _$riskAppetiteInformationForm.find('input[name=riskTypeTitle]').val(data.displayName); 
                _$riskAppetiteInformationForm.find('input[name=riskTypeId]').val(data.id); 
            });
        });
		
		$('#ClearRiskTypeTitleButton').click(function () {
                _$riskAppetiteInformationForm.find('input[name=riskTypeTitle]').val(''); 
                _$riskAppetiteInformationForm.find('input[name=riskTypeId]').val(''); 
        });
		


        this.save = function () {
            if (!_$riskAppetiteInformationForm.valid()) {
                return;
            }
            if ($('#RiskAppetite_RiskTypeId').prop('required') && $('#RiskAppetite_RiskTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskType')));
                return;
            }

            

            var riskAppetite = _$riskAppetiteInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _riskAppetitesService.createOrEdit(
				riskAppetite
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRiskAppetiteModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);