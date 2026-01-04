(function () {
    $(function () {
        var _calibrationsService = abp.services.app.calibrations;

        var _$calibrationInformationForm = $('form[name=CalibrationInformationsForm]');
        _$calibrationInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$calibrationInformationForm.valid()) {
                return;
            }

            var calibration = _$calibrationInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _calibrationsService.createOrEdit(
				calibration
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditCalibrationModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$calibrationInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Calibrations";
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