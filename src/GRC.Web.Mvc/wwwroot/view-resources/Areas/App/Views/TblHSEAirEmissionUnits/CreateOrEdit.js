ï»¿(function () {
    $(function () {
        var _tblHSEAirEmissionUnitsService = abp.services.app.tblHSEAirEmissionUnits;

        var _$tblHSEAirEmissionUnitInformationForm = $('form[name=TblHSEAirEmissionUnitInformationsForm]');
        _$tblHSEAirEmissionUnitInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEAirEmissionUnitInformationForm.valid()) {
                return;
            }

            var tblHSEAirEmissionUnit = _$tblHSEAirEmissionUnitInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEAirEmissionUnitsService.createOrEdit(
				tblHSEAirEmissionUnit
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEAirEmissionUnitModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEAirEmissionUnitInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEAirEmissionUnits";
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