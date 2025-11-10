ï»¿(function () {
    $(function () {
        var _tblHSEEmergencyTypesService = abp.services.app.tblHSEEmergencyTypes;

        var _$tblHSEEmergencyTypeInformationForm = $('form[name=TblHSEEmergencyTypeInformationsForm]');
        _$tblHSEEmergencyTypeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEEmergencyTypeInformationForm.valid()) {
                return;
            }

            var tblHSEEmergencyType = _$tblHSEEmergencyTypeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEEmergencyTypesService.createOrEdit(
				tblHSEEmergencyType
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEEmergencyTypeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEEmergencyTypeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEEmergencyTypes";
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