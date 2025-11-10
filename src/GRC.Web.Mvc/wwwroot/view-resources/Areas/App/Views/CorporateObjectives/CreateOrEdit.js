ï»¿(function () {
    $(function () {
        var _corporateObjectivesService = abp.services.app.corporateObjectives;

        var _$corporateObjectiveInformationForm = $('form[name=CorporateObjectiveInformationsForm]');
        _$corporateObjectiveInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$corporateObjectiveInformationForm.valid()) {
                return;
            }

            var corporateObjective = _$corporateObjectiveInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _corporateObjectivesService.createOrEdit(
				corporateObjective
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditCorporateObjectiveModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$corporateObjectiveInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/CorporateObjectives";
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