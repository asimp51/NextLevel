ï»¿(function () {
    $(function () {
        var _externalIssuePositiveImpactsService = abp.services.app.externalIssuePositiveImpacts;

        var _$externalIssuePositiveImpactInformationForm = $('form[name=ExternalIssuePositiveImpactInformationsForm]');
        _$externalIssuePositiveImpactInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$externalIssuePositiveImpactInformationForm.valid()) {
                return;
            }

            var externalIssuePositiveImpact = _$externalIssuePositiveImpactInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _externalIssuePositiveImpactsService.createOrEdit(
				externalIssuePositiveImpact
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditExternalIssuePositiveImpactModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$externalIssuePositiveImpactInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ExternalIssuePositiveImpacts";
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