(function () {
    $(function () {
        var _checklistMastersService = abp.services.app.checklistMasters;

        var _$checklistMasterInformationForm = $('form[name=ChecklistMasterInformationsForm]');
        _$checklistMasterInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$checklistMasterInformationForm.valid()) {
                return;
            }

            var checklistMaster = _$checklistMasterInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _checklistMastersService.createOrEdit(
				checklistMaster
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditChecklistMasterModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$checklistMasterInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ChecklistMasters";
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