(function () {
    $(function () {
        var _actionPlansService = abp.services.app.actionPlans;

        var _$actionPlanInformationForm = $('form[name=ActionPlanInformationsForm]');
        _$actionPlanInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$actionPlanInformationForm.valid()) {
                return;
            }

            var actionPlan = _$actionPlanInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _actionPlansService.createOrEdit(
				actionPlan
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditActionPlanModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$actionPlanInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ActionPlans";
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