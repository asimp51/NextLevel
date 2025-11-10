ï»¿(function () {
    $(function () {
        var _tblHSEAspectSituationsService = abp.services.app.tblHSEAspectSituations;

        var _$tblHSEAspectSituationInformationForm = $('form[name=TblHSEAspectSituationInformationsForm]');
        _$tblHSEAspectSituationInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEAspectSituationInformationForm.valid()) {
                return;
            }

            var tblHSEAspectSituation = _$tblHSEAspectSituationInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEAspectSituationsService.createOrEdit(
				tblHSEAspectSituation
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEAspectSituationModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEAspectSituationInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEAspectSituations";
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