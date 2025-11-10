ï»¿(function () {
    $(function () {
        var _tblHSEWaterWasteCompositionsService = abp.services.app.tblHSEWaterWasteCompositions;

        var _$tblHSEWaterWasteCompositionInformationForm = $('form[name=TblHSEWaterWasteCompositionInformationsForm]');
        _$tblHSEWaterWasteCompositionInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEWaterWasteCompositionInformationForm.valid()) {
                return;
            }

            var tblHSEWaterWasteComposition = _$tblHSEWaterWasteCompositionInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEWaterWasteCompositionsService.createOrEdit(
				tblHSEWaterWasteComposition
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEWaterWasteCompositionModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEWaterWasteCompositionInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEWaterWasteCompositions";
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