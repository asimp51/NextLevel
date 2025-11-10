ï»¿(function () {
    $(function () {
        var _tblHSEWaterWasteAdditionalControlsService = abp.services.app.tblHSEWaterWasteAdditionalControls;

        var _$tblHSEWaterWasteAdditionalControlInformationForm = $('form[name=TblHSEWaterWasteAdditionalControlInformationsForm]');
        _$tblHSEWaterWasteAdditionalControlInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEWaterWasteAdditionalControlInformationForm.valid()) {
                return;
            }

            var tblHSEWaterWasteAdditionalControl = _$tblHSEWaterWasteAdditionalControlInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEWaterWasteAdditionalControlsService.createOrEdit(
				tblHSEWaterWasteAdditionalControl
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEWaterWasteAdditionalControlModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEWaterWasteAdditionalControlInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEWaterWasteAdditionalControls";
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