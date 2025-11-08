(function () {
    $(function () {
        var _agendaTasksService = abp.services.app.agendaTasks;

        var _$agendaTaskInformationForm = $('form[name=AgendaTaskInformationsForm]');
        _$agendaTaskInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$agendaTaskInformationForm.valid()) {
                return;
            }

            var agendaTask = _$agendaTaskInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _agendaTasksService.createOrEdit(
				agendaTask
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditAgendaTaskModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$agendaTaskInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/AgendaTasks";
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