ï»¿(function () {
    $(function () {
        var _tblHSEHazardSituationsService = abp.services.app.tblHSEHazardSituations;

        var _$tblHSEHazardSituationInformationForm = $('form[name=TblHSEHazardSituationInformationsForm]');
        _$tblHSEHazardSituationInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEHazardSituationInformationForm.valid()) {
                return;
            }

            var tblHSEHazardSituation = _$tblHSEHazardSituationInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEHazardSituationsService.createOrEdit(
				tblHSEHazardSituation
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEHazardSituationModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEHazardSituationInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEHazardSituations";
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