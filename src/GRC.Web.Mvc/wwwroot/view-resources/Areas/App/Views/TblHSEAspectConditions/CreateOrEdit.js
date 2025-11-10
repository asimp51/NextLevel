ï»¿(function () {
    $(function () {
        var _tblHSEAspectConditionsService = abp.services.app.tblHSEAspectConditions;

        var _$tblHSEAspectConditionInformationForm = $('form[name=TblHSEAspectConditionInformationsForm]');
        _$tblHSEAspectConditionInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEAspectConditionInformationForm.valid()) {
                return;
            }

            var tblHSEAspectCondition = _$tblHSEAspectConditionInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEAspectConditionsService.createOrEdit(
				tblHSEAspectCondition
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEAspectConditionModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEAspectConditionInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEAspectConditions";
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