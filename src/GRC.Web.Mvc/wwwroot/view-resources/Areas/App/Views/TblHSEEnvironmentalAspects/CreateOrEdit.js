ï»¿(function () {
    $(function () {
        var _tblHSEEnvironmentalAspectsService = abp.services.app.tblHSEEnvironmentalAspects;

        var _$tblHSEEnvironmentalAspectInformationForm = $('form[name=TblHSEEnvironmentalAspectInformationsForm]');
        _$tblHSEEnvironmentalAspectInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEEnvironmentalAspectInformationForm.valid()) {
                return;
            }

            var tblHSEEnvironmentalAspect = _$tblHSEEnvironmentalAspectInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEEnvironmentalAspectsService.createOrEdit(
				tblHSEEnvironmentalAspect
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEEnvironmentalAspectModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEEnvironmentalAspectInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEEnvironmentalAspects";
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