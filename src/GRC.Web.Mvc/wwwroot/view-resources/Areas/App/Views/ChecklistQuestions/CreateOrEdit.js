(function () {
    $(function () {
        var _checklistQuestionsService = abp.services.app.checklistQuestions;

        var _$checklistQuestionInformationForm = $('form[name=ChecklistQuestionInformationsForm]');
        _$checklistQuestionInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$checklistQuestionInformationForm.valid()) {
                return;
            }

            var checklistQuestion = _$checklistQuestionInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _checklistQuestionsService.createOrEdit(
				checklistQuestion
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditChecklistQuestionModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$checklistQuestionInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ChecklistQuestions";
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