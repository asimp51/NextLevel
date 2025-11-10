ï»¿(function () {
    $(function () {
        var _reportsService = abp.services.app.reports;

        var _$reportInformationForm = $('form[name=ReportInformationsForm]');
        _$reportInformationForm.validate();

		        var _ReportuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Reports/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Reports/_ReportUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   		
        

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenUserLookupTableButton').click(function () {

            var report = _$reportInformationForm.serializeFormToObject();

            _ReportuserLookupTableModal.open({ id: report.userId, displayName: report.userName }, function (data) {
                _$reportInformationForm.find('input[name=userName]').val(data.displayName); 
                _$reportInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$reportInformationForm.find('input[name=userName]').val(''); 
                _$reportInformationForm.find('input[name=userId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$reportInformationForm.valid()) {
                return;
            }
            if ($('#Report_UserId').prop('required') && $('#Report_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            

            var report = _$reportInformationForm.serializeFormToObject();
            
			
			
			 abp.ui.setBusy();
			 _reportsService.createOrEdit(
				report
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditReportModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$reportInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Reports";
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