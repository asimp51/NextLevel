ï»¿(function () {
    $(function () {
        var _riskTypesService = abp.services.app.riskTypes;

        var _$riskTypeInformationForm = $('form[name=RiskTypeInformationsForm]');
        _$riskTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$riskTypeInformationForm.valid()) {
                return;
            }

            var riskType = _$riskTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _riskTypesService.createOrEdit(
				riskType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditRiskTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$riskTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/RiskTypes";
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