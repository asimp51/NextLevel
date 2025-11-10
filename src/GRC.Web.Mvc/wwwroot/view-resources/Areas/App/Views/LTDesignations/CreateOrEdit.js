ï»¿(function () {
    $(function () {
        var _ltDesignationsService = abp.services.app.ltDesignations;

        var _$ltDesignationInformationForm = $('form[name=LTDesignationInformationsForm]');
        _$ltDesignationInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$ltDesignationInformationForm.valid()) {
                return;
            }

            var ltDesignation = _$ltDesignationInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _ltDesignationsService.createOrEdit(
				ltDesignation
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditLTDesignationModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$ltDesignationInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/LTDesignations";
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