ï»¿(function () {
    $(function () {
        var _tblHSEEmergencyImpactMagnitudesService = abp.services.app.tblHSEEmergencyImpactMagnitudes;

        var _$tblHSEEmergencyImpactMagnitudeInformationForm = $('form[name=TblHSEEmergencyImpactMagnitudeInformationsForm]');
        _$tblHSEEmergencyImpactMagnitudeInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEEmergencyImpactMagnitudeInformationForm.valid()) {
                return;
            }

            var tblHSEEmergencyImpactMagnitude = _$tblHSEEmergencyImpactMagnitudeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEEmergencyImpactMagnitudesService.createOrEdit(
				tblHSEEmergencyImpactMagnitude
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEEmergencyImpactMagnitudeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEEmergencyImpactMagnitudeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEEmergencyImpactMagnitudes";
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