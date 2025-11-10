ï»¿(function () {
    $(function () {
        var _tblHSEEnvironmentalImpactsService = abp.services.app.tblHSEEnvironmentalImpacts;

        var _$tblHSEEnvironmentalImpactInformationForm = $('form[name=TblHSEEnvironmentalImpactInformationsForm]');
        _$tblHSEEnvironmentalImpactInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEEnvironmentalImpactInformationForm.valid()) {
                return;
            }

            var tblHSEEnvironmentalImpact = _$tblHSEEnvironmentalImpactInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEEnvironmentalImpactsService.createOrEdit(
				tblHSEEnvironmentalImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEEnvironmentalImpactModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEEnvironmentalImpactInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEEnvironmentalImpacts";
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