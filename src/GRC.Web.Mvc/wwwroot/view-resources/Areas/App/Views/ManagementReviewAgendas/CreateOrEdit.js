ï»¿(function () {
    $(function () {
        var _managementReviewAgendasService = abp.services.app.managementReviewAgendas;

        var _$managementReviewAgendaInformationForm = $('form[name=ManagementReviewAgendaInformationsForm]');
        _$managementReviewAgendaInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$managementReviewAgendaInformationForm.valid()) {
                return;
            }

            var managementReviewAgenda = _$managementReviewAgendaInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _managementReviewAgendasService.createOrEdit(
				managementReviewAgenda
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditManagementReviewAgendaModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$managementReviewAgendaInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ManagementReviewAgendas";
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