ï»¿(function () {
    $(function () {
        var _tblHSEEmergencyProbableConsequencesService = abp.services.app.tblHSEEmergencyProbableConsequences;

        var _$tblHSEEmergencyProbableConsequenceInformationForm = $('form[name=TblHSEEmergencyProbableConsequenceInformationsForm]');
        _$tblHSEEmergencyProbableConsequenceInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEEmergencyProbableConsequenceInformationForm.valid()) {
                return;
            }

            var tblHSEEmergencyProbableConsequence = _$tblHSEEmergencyProbableConsequenceInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEEmergencyProbableConsequencesService.createOrEdit(
				tblHSEEmergencyProbableConsequence
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEEmergencyProbableConsequenceModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEEmergencyProbableConsequenceInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEEmergencyProbableConsequences";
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