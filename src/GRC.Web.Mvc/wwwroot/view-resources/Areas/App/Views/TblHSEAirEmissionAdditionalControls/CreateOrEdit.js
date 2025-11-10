ï»¿(function () {
    $(function () {
        var _tblHSEAirEmissionAdditionalControlsService = abp.services.app.tblHSEAirEmissionAdditionalControls;

        var _$tblHSEAirEmissionAdditionalControlInformationForm = $('form[name=TblHSEAirEmissionAdditionalControlInformationsForm]');
        _$tblHSEAirEmissionAdditionalControlInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEAirEmissionAdditionalControlInformationForm.valid()) {
                return;
            }

            var tblHSEAirEmissionAdditionalControl = _$tblHSEAirEmissionAdditionalControlInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEAirEmissionAdditionalControlsService.createOrEdit(
				tblHSEAirEmissionAdditionalControl
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEAirEmissionAdditionalControlModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEAirEmissionAdditionalControlInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEAirEmissionAdditionalControls";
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