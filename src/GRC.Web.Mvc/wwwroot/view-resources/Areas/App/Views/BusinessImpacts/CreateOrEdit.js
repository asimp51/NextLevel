(function () {
    $(function () {
        var _businessImpactsService = abp.services.app.businessImpacts;

        var _$businessImpactInformationForm = $('form[name=BusinessImpactInformationsForm]');
        _$businessImpactInformationForm.validate();

		
   		
        

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$businessImpactInformationForm.valid()) {
                return;
            }

            

            var businessImpact = _$businessImpactInformationForm.serializeFormToObject();
            
			
			
			 abp.ui.setBusy();
			 _businessImpactsService.createOrEdit(
				businessImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditBusinessImpactModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$businessImpactInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/BusinessImpacts";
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