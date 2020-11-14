(function () {
    $(function () {
        var _objectivesService = abp.services.app.objectives;

        var _$objectiveInformationForm = $('form[name=ObjectiveInformationsForm]');
        _$objectiveInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$objectiveInformationForm.valid()) {
                return;
            }

            var objective = _$objectiveInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _objectivesService.createOrEdit(
				objective
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditObjectiveModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$objectiveInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Objectives";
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