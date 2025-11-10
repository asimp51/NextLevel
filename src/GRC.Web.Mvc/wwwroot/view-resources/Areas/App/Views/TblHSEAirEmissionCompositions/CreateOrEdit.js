ï»¿(function () {
    $(function () {
        var _tblHSEAirEmissionCompositionsService = abp.services.app.tblHSEAirEmissionCompositions;

        var _$tblHSEAirEmissionCompositionInformationForm = $('form[name=TblHSEAirEmissionCompositionInformationsForm]');
        _$tblHSEAirEmissionCompositionInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEAirEmissionCompositionInformationForm.valid()) {
                return;
            }

            var tblHSEAirEmissionComposition = _$tblHSEAirEmissionCompositionInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEAirEmissionCompositionsService.createOrEdit(
				tblHSEAirEmissionComposition
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEAirEmissionCompositionModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEAirEmissionCompositionInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEAirEmissionCompositions";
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