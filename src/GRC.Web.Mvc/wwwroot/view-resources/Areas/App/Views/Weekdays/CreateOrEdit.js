ï»¿(function () {
    $(function () {
        var _weekdaysService = abp.services.app.weekdays;

        var _$weekdayInformationForm = $('form[name=WeekdayInformationsForm]');
        _$weekdayInformationForm.validate();

		        var _WeekdayprojectLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Weekdays/ProjectLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Weekdays/_WeekdayProjectLookupTableModal.js',
            modalClass: 'ProjectLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenProjectLookupTableButton').click(function () {

            var weekday = _$weekdayInformationForm.serializeFormToObject();

            _WeekdayprojectLookupTableModal.open({ id: weekday.projectId, displayName: weekday.projectName }, function (data) {
                _$weekdayInformationForm.find('input[name=projectName]').val(data.displayName); 
                _$weekdayInformationForm.find('input[name=projectId]').val(data.id); 
            });
        });
		
		$('#ClearProjectNameButton').click(function () {
                _$weekdayInformationForm.find('input[name=projectName]').val(''); 
                _$weekdayInformationForm.find('input[name=projectId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$weekdayInformationForm.valid()) {
                return;
            }
            if ($('#Weekday_ProjectId').prop('required') && $('#Weekday_ProjectId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Project')));
                return;
            }

            var weekday = _$weekdayInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _weekdaysService.createOrEdit(
				weekday
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditWeekdayModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$weekdayInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Weekdays";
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