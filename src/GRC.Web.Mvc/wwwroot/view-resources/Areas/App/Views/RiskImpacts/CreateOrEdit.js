ï»¿(function () {
    $(function () {
        var _riskImpactsService = abp.services.app.riskImpacts;

        var _$riskImpactInformationForm = $('form[name=RiskImpactInformationsForm]');
        _$riskImpactInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$riskImpactInformationForm.valid()) {
                return;
            }

            var riskImpact = _$riskImpactInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _riskImpactsService.createOrEdit(
				riskImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditRiskImpactModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$riskImpactInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/RiskImpacts";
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