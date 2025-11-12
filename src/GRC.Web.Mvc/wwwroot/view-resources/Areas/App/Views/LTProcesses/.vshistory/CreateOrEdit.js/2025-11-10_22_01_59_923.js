ï»¿(function () {
    $(function () {
        var _ltProcessesService = abp.services.app.lTProcesses;

        var _$ltProcessInformationForm = $('form[name=LTProcessInformationsForm]');
        _$ltProcessInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$ltProcessInformationForm.valid()) {
                return;
            }

            var ltProcess = _$ltProcessInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _ltProcessesService.createOrEdit(
				ltProcess
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditLTProcessModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$ltProcessInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/LTProcesses";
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