ï»¿(function () {
    $(function () {
        var _testersService = abp.services.app.testers;

        var _$testerInformationForm = $('form[name=TesterInformationsForm]');
        _$testerInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$testerInformationForm.valid()) {
                return;
            }

            var tester = _$testerInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _testersService.createOrEdit(
				tester
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTesterModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$testerInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Testers";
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