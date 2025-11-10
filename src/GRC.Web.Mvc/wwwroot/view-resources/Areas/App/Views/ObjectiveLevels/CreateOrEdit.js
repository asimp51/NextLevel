ï»¿(function () {
    $(function () {
        var _objectiveLevelsService = abp.services.app.objectiveLevels;

        var _$objectiveLevelInformationForm = $('form[name=ObjectiveLevelInformationsForm]');
        _$objectiveLevelInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$objectiveLevelInformationForm.valid()) {
                return;
            }

            var objectiveLevel = _$objectiveLevelInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _objectiveLevelsService.createOrEdit(
				objectiveLevel
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditObjectiveLevelModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$objectiveLevelInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ObjectiveLevels";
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