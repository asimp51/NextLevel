ï»¿(function () {
    $(function () {
        var _requiredResousesService = abp.services.app.requiredResouses;

        var _$requiredResouseInformationForm = $('form[name=RequiredResouseInformationsForm]');
        _$requiredResouseInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$requiredResouseInformationForm.valid()) {
                return;
            }

            var requiredResouse = _$requiredResouseInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _requiredResousesService.createOrEdit(
				requiredResouse
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditRequiredResouseModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$requiredResouseInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/RequiredResouses";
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