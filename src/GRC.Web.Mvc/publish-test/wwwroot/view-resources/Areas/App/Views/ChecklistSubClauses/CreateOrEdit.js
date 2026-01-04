(function () {
    $(function () {
        var _checklistSubClausesService = abp.services.app.checklistSubClauses;

        var _$checklistSubClauseInformationForm = $('form[name=ChecklistSubClauseInformationsForm]');
        _$checklistSubClauseInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$checklistSubClauseInformationForm.valid()) {
                return;
            }

            var checklistSubClause = _$checklistSubClauseInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _checklistSubClausesService.createOrEdit(
				checklistSubClause
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditChecklistSubClauseModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$checklistSubClauseInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ChecklistSubClauses";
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