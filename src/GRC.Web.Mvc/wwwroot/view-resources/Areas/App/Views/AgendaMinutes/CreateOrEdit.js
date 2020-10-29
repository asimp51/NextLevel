(function () {
    $(function () {
        var _agendaMinutesService = abp.services.app.agendaMinutes;

        var _$agendaMinuteInformationForm = $('form[name=AgendaMinuteInformationsForm]');
        _$agendaMinuteInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$agendaMinuteInformationForm.valid()) {
                return;
            }

            var agendaMinute = _$agendaMinuteInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _agendaMinutesService.createOrEdit(
				agendaMinute
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditAgendaMinuteModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$agendaMinuteInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/AgendaMinutes";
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