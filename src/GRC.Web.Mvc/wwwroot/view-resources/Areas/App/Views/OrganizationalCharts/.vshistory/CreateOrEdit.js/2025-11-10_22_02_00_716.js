ï»¿(function () {
    $(function () {
        var _organizationalChartsService = abp.services.app.organizationalCharts;

        var _$organizationalChartInformationForm = $('form[name=OrganizationalChartInformationsForm]');
        _$organizationalChartInformationForm.validate();

		        var _OrganizationalChartuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/OrganizationalCharts/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/OrganizationalCharts/_OrganizationalChartUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenUserLookupTableButton').click(function () {

            var organizationalChart = _$organizationalChartInformationForm.serializeFormToObject();

            _OrganizationalChartuserLookupTableModal.open({ id: organizationalChart.userId, displayName: organizationalChart.userName }, function (data) {
                _$organizationalChartInformationForm.find('input[name=userName]').val(data.displayName); 
                _$organizationalChartInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$organizationalChartInformationForm.find('input[name=userName]').val(''); 
                _$organizationalChartInformationForm.find('input[name=userId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$organizationalChartInformationForm.valid()) {
                return;
            }
            if ($('#OrganizationalChart_UserId').prop('required') && $('#OrganizationalChart_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var organizationalChart = _$organizationalChartInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _organizationalChartsService.createOrEdit(
				organizationalChart
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditOrganizationalChartModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$organizationalChartInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/OrganizationalCharts";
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