ï»¿(function () {
    $(function () {
        var _riskControlsService = abp.services.app.riskControls;

        var _$riskControlInformationForm = $('form[name=RiskControlInformationsForm]');
        _$riskControlInformationForm.validate();

		        var _RiskControlriskHazardLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskControls/RiskHazardLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskControls/_RiskControlRiskHazardLookupTableModal.js',
            modalClass: 'RiskHazardLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenRiskHazardLookupTableButton').click(function () {

            var riskControl = _$riskControlInformationForm.serializeFormToObject();

            _RiskControlriskHazardLookupTableModal.open({ id: riskControl.riskHazardId, displayName: riskControl.riskHazardDescription }, function (data) {
                _$riskControlInformationForm.find('input[name=riskHazardDescription]').val(data.displayName); 
                _$riskControlInformationForm.find('input[name=riskHazardId]').val(data.id); 
            });
        });
		
		$('#ClearRiskHazardDescriptionButton').click(function () {
                _$riskControlInformationForm.find('input[name=riskHazardDescription]').val(''); 
                _$riskControlInformationForm.find('input[name=riskHazardId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$riskControlInformationForm.valid()) {
                return;
            }
            if ($('#RiskControl_RiskHazardId').prop('required') && $('#RiskControl_RiskHazardId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskHazard')));
                return;
            }

            var riskControl = _$riskControlInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _riskControlsService.createOrEdit(
				riskControl
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditRiskControlModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$riskControlInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/RiskControls";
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