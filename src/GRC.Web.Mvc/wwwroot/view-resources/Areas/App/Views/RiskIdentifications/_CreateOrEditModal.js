ï»¿(function ($) {
    app.modals.CreateOrEditRiskIdentificationModal = function () {

        var _riskIdentificationsService = abp.services.app.riskIdentifications;

        var _modalManager;
        var _$riskIdentificationInformationForm = null;

		        var _RiskIdentificationriskCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskIdentifications/RiskCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskIdentifications/_RiskIdentificationRiskCategoryLookupTableModal.js',
            modalClass: 'RiskCategoryLookupTableModal'
        });        var _RiskIdentificationmanagementOfChangeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskIdentifications/ManagementOfChangeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskIdentifications/_RiskIdentificationManagementOfChangeLookupTableModal.js',
            modalClass: 'ManagementOfChangeLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskIdentificationInformationForm = _modalManager.getModal().find('form[name=RiskIdentificationInformationsForm]');
            _$riskIdentificationInformationForm.validate();
        };

		          $('#OpenRiskCategoryLookupTableButton').click(function () {

            var riskIdentification = _$riskIdentificationInformationForm.serializeFormToObject();

            _RiskIdentificationriskCategoryLookupTableModal.open({ id: riskIdentification.riskCategoryId, displayName: riskIdentification.riskCategoryTitle }, function (data) {
                _$riskIdentificationInformationForm.find('input[name=riskCategoryTitle]').val(data.displayName); 
                _$riskIdentificationInformationForm.find('input[name=riskCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearRiskCategoryTitleButton').click(function () {
                _$riskIdentificationInformationForm.find('input[name=riskCategoryTitle]').val(''); 
                _$riskIdentificationInformationForm.find('input[name=riskCategoryId]').val(''); 
        });
		
        $('#OpenManagementOfChangeLookupTableButton').click(function () {

            var riskIdentification = _$riskIdentificationInformationForm.serializeFormToObject();

            _RiskIdentificationmanagementOfChangeLookupTableModal.open({ id: riskIdentification.managementOfChangeId, displayName: riskIdentification.managementOfChangeDescription }, function (data) {
                _$riskIdentificationInformationForm.find('input[name=managementOfChangeDescription]').val(data.displayName); 
                _$riskIdentificationInformationForm.find('input[name=managementOfChangeId]').val(data.id); 
            });
        });
		
		$('#ClearManagementOfChangeDescriptionButton').click(function () {
                _$riskIdentificationInformationForm.find('input[name=managementOfChangeDescription]').val(''); 
                _$riskIdentificationInformationForm.find('input[name=managementOfChangeId]').val(''); 
        });
		


        this.save = function () {
            if (!_$riskIdentificationInformationForm.valid()) {
                return;
            }
            if ($('#RiskIdentification_RiskCategoryId').prop('required') && $('#RiskIdentification_RiskCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskCategory')));
                return;
            }
            if ($('#RiskIdentification_ManagementOfChangeId').prop('required') && $('#RiskIdentification_ManagementOfChangeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ManagementOfChange')));
                return;
            }

            

            var riskIdentification = _$riskIdentificationInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _riskIdentificationsService.createOrEdit(
				riskIdentification
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRiskIdentificationModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);