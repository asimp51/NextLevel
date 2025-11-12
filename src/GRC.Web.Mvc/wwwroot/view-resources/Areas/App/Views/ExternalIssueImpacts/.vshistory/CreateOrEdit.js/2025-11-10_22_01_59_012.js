ï»¿(function () {
    $(function () {
        var _externalIssueImpactsService = abp.services.app.externalIssueImpacts;

        var _$externalIssueImpactInformationForm = $('form[name=ExternalIssueImpactInformationsForm]');
        _$externalIssueImpactInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$externalIssueImpactInformationForm.valid()) {
                return;
            }

            var externalIssueImpact = _$externalIssueImpactInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _externalIssueImpactsService.createOrEdit(
				externalIssueImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditExternalIssueImpactModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$externalIssueImpactInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ExternalIssueImpacts";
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