ï»¿(function () {
    $(function () {
        var _tblHSEEmergencyProbableOccurrencesService = abp.services.app.tblHSEEmergencyProbableOccurrences;

        var _$tblHSEEmergencyProbableOccurrenceInformationForm = $('form[name=TblHSEEmergencyProbableOccurrenceInformationsForm]');
        _$tblHSEEmergencyProbableOccurrenceInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEEmergencyProbableOccurrenceInformationForm.valid()) {
                return;
            }

            var tblHSEEmergencyProbableOccurrence = _$tblHSEEmergencyProbableOccurrenceInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEEmergencyProbableOccurrencesService.createOrEdit(
				tblHSEEmergencyProbableOccurrence
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEEmergencyProbableOccurrenceModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEEmergencyProbableOccurrenceInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEEmergencyProbableOccurrences";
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