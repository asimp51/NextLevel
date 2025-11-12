ï»¿(function () {
    $(function () {
        var _disposalMethodsService = abp.services.app.disposalMethods;

        var _$disposalMethodInformationForm = $('form[name=DisposalMethodInformationsForm]');
        _$disposalMethodInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$disposalMethodInformationForm.valid()) {
                return;
            }

            var disposalMethod = _$disposalMethodInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _disposalMethodsService.createOrEdit(
				disposalMethod
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditDisposalMethodModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$disposalMethodInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/DisposalMethods";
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