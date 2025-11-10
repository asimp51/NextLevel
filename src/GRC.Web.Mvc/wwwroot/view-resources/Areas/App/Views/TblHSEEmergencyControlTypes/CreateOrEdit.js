ï»¿(function () {
    $(function () {
        var _tblHSEEmergencyControlTypesService = abp.services.app.tblHSEEmergencyControlTypes;

        var _$tblHSEEmergencyControlTypeInformationForm = $('form[name=TblHSEEmergencyControlTypeInformationsForm]');
        _$tblHSEEmergencyControlTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEEmergencyControlTypeInformationForm.valid()) {
                return;
            }

            var tblHSEEmergencyControlType = _$tblHSEEmergencyControlTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEEmergencyControlTypesService.createOrEdit(
				tblHSEEmergencyControlType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEEmergencyControlTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEEmergencyControlTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEEmergencyControlTypes";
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