ï»¿(function () {
    $(function () {
        var _likelihoodsService = abp.services.app.likelihoods;

        var _$likelihoodInformationForm = $('form[name=LikelihoodInformationsForm]');
        _$likelihoodInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$likelihoodInformationForm.valid()) {
                return;
            }

            var likelihood = _$likelihoodInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _likelihoodsService.createOrEdit(
				likelihood
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditLikelihoodModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$likelihoodInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Likelihoods";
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