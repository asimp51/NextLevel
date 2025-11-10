ï»¿(function () {
    $(function () {
        var _riskMitigationsService = abp.services.app.riskMitigations;

        var _$riskMitigationInformationForm = $('form[name=RiskMitigationInformationsForm]');
        _$riskMitigationInformationForm.validate();

		        var _RiskMitigationriskHazardLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskMitigations/RiskHazardLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskMitigations/_RiskMitigationRiskHazardLookupTableModal.js',
            modalClass: 'RiskHazardLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenRiskHazardLookupTableButton').click(function () {

            var riskMitigation = _$riskMitigationInformationForm.serializeFormToObject();

            _RiskMitigationriskHazardLookupTableModal.open({ id: riskMitigation.riskHazardId, displayName: riskMitigation.riskHazardDescription }, function (data) {
                _$riskMitigationInformationForm.find('input[name=riskHazardDescription]').val(data.displayName); 
                _$riskMitigationInformationForm.find('input[name=riskHazardId]').val(data.id); 
            });
        });
		
		$('#ClearRiskHazardDescriptionButton').click(function () {
                _$riskMitigationInformationForm.find('input[name=riskHazardDescription]').val(''); 
                _$riskMitigationInformationForm.find('input[name=riskHazardId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$riskMitigationInformationForm.valid()) {
                return;
            }
            if ($('#RiskMitigation_RiskHazardId').prop('required') && $('#RiskMitigation_RiskHazardId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskHazard')));
                return;
            }

            var riskMitigation = _$riskMitigationInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _riskMitigationsService.createOrEdit(
				riskMitigation
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditRiskMitigationModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$riskMitigationInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/RiskMitigations";
            });
        });
        
        $('#saveAndNewBtn').click(function(){
            save(function(){
                if (!$('input[name=id]').val()) {//if it is create page
                   clearForm();
                }
            });
        });
    });
})();