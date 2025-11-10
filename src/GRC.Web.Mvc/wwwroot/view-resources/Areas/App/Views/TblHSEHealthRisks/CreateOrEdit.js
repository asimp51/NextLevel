ï»¿(function () {
    $(function () {
        var _tblHSEHealthRisksService = abp.services.app.tblHSEHealthRisks;

        var _$tblHSEHealthRiskInformationForm = $('form[name=TblHSEHealthRiskInformationsForm]');
        _$tblHSEHealthRiskInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$tblHSEHealthRiskInformationForm.valid()) {
                return;
            }

            var tblHSEHealthRisk = _$tblHSEHealthRiskInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEHealthRisksService.createOrEdit(
				tblHSEHealthRisk
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEHealthRiskModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEHealthRiskInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEHealthRisks";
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