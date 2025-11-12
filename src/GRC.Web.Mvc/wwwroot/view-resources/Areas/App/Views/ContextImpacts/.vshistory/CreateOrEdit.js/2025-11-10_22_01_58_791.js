ï»¿(function () {
    $(function () {
        var _contextImpactsService = abp.services.app.contextImpacts;

        var _$contextImpactInformationForm = $('form[name=ContextImpactInformationsForm]');
        _$contextImpactInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$contextImpactInformationForm.valid()) {
                return;
            }

            var contextImpact = _$contextImpactInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _contextImpactsService.createOrEdit(
				contextImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditContextImpactModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$contextImpactInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ContextImpacts";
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