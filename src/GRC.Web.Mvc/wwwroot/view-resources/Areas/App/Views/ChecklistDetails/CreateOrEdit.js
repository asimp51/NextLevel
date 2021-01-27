(function () {
    $(function () {
        var _checklistDetailsService = abp.services.app.checklistDetails;

        var _$checklistDetailInformationForm = $('form[name=ChecklistDetailInformationsForm]');
        _$checklistDetailInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$checklistDetailInformationForm.valid()) {
                return;
            }

            var checklistDetail = _$checklistDetailInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _checklistDetailsService.createOrEdit(
				checklistDetail
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditChecklistDetailModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$checklistDetailInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ChecklistDetails";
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