ï»¿(function () {
    $(function () {
        var _typeOfChangesService = abp.services.app.typeOfChanges;

        var _$typeOfChangeInformationForm = $('form[name=TypeOfChangeInformationsForm]');
        _$typeOfChangeInformationForm.validate();

		
   		
        

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$typeOfChangeInformationForm.valid()) {
                return;
            }

            

            var typeOfChange = _$typeOfChangeInformationForm.serializeFormToObject();
            
			
			
			 abp.ui.setBusy();
			 _typeOfChangesService.createOrEdit(
				typeOfChange
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTypeOfChangeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$typeOfChangeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TypeOfChanges";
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