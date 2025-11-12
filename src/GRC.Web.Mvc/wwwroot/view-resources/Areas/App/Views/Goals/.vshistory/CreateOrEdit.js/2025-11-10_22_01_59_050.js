ï»¿(function () {
    $(function () {
        var _goalsService = abp.services.app.goals;

        var _$goalInformationForm = $('form[name=GoalInformationsForm]');
        _$goalInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$goalInformationForm.valid()) {
                return;
            }

            var goal = _$goalInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _goalsService.createOrEdit(
				goal
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditGoalModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$goalInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Goals";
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