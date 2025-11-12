ï»¿(function () {
    $(function () {
        var _consequencesService = abp.services.app.consequences;

        var _$consequenceInformationForm = $('form[name=ConsequenceInformationsForm]');
        _$consequenceInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$consequenceInformationForm.valid()) {
                return;
            }

            var consequence = _$consequenceInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _consequencesService.createOrEdit(
				consequence
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditConsequenceModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$consequenceInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Consequences";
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