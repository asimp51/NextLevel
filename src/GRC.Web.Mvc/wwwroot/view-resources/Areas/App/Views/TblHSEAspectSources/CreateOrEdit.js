ï»¿(function () {
    $(function () {
        var _tblHSEAspectSourcesService = abp.services.app.tblHSEAspectSources;

        var _$tblHSEAspectSourceInformationForm = $('form[name=TblHSEAspectSourceInformationsForm]');
        _$tblHSEAspectSourceInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEAspectSourceInformationForm.valid()) {
                return;
            }

            var tblHSEAspectSource = _$tblHSEAspectSourceInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEAspectSourcesService.createOrEdit(
				tblHSEAspectSource
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEAspectSourceModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEAspectSourceInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEAspectSources";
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