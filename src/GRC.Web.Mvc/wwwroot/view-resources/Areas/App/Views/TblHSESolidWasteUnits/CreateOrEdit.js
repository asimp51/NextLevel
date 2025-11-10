ï»¿(function () {
    $(function () {
        var _tblHSESolidWasteUnitsService = abp.services.app.tblHSESolidWasteUnits;

        var _$tblHSESolidWasteUnitInformationForm = $('form[name=TblHSESolidWasteUnitInformationsForm]');
        _$tblHSESolidWasteUnitInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSESolidWasteUnitInformationForm.valid()) {
                return;
            }

            var tblHSESolidWasteUnit = _$tblHSESolidWasteUnitInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSESolidWasteUnitsService.createOrEdit(
				tblHSESolidWasteUnit
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSESolidWasteUnitModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSESolidWasteUnitInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSESolidWasteUnits";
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