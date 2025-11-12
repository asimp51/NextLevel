ï»¿(function () {
    $(function () {
        var _hazardResponsibilitiesService = abp.services.app.hazardResponsibilities;

        var _$hazardResponsibilityInformationForm = $('form[name=HazardResponsibilityInformationsForm]');
        _$hazardResponsibilityInformationForm.validate();

		        var _HazardResponsibilityriskHazardLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HazardResponsibilities/RiskHazardLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/HazardResponsibilities/_HazardResponsibilityRiskHazardLookupTableModal.js',
            modalClass: 'RiskHazardLookupTableModal'
        });        var _HazardResponsibilityuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/HazardResponsibilities/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/HazardResponsibilities/_HazardResponsibilityUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenRiskHazardLookupTableButton').click(function () {

            var hazardResponsibility = _$hazardResponsibilityInformationForm.serializeFormToObject();

            _HazardResponsibilityriskHazardLookupTableModal.open({ id: hazardResponsibility.riskHazardId, displayName: hazardResponsibility.riskHazardDescription }, function (data) {
                _$hazardResponsibilityInformationForm.find('input[name=riskHazardDescription]').val(data.displayName); 
                _$hazardResponsibilityInformationForm.find('input[name=riskHazardId]').val(data.id); 
            });
        });
		
		$('#ClearRiskHazardDescriptionButton').click(function () {
                _$hazardResponsibilityInformationForm.find('input[name=riskHazardDescription]').val(''); 
                _$hazardResponsibilityInformationForm.find('input[name=riskHazardId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var hazardResponsibility = _$hazardResponsibilityInformationForm.serializeFormToObject();

            _HazardResponsibilityuserLookupTableModal.open({ id: hazardResponsibility.userId, displayName: hazardResponsibility.userName }, function (data) {
                _$hazardResponsibilityInformationForm.find('input[name=userName]').val(data.displayName); 
                _$hazardResponsibilityInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$hazardResponsibilityInformationForm.find('input[name=userName]').val(''); 
                _$hazardResponsibilityInformationForm.find('input[name=userId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$hazardResponsibilityInformationForm.valid()) {
                return;
            }
            if ($('#HazardResponsibility_RiskHazardId').prop('required') && $('#HazardResponsibility_RiskHazardId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskHazard')));
                return;
            }
            if ($('#HazardResponsibility_UserId').prop('required') && $('#HazardResponsibility_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var hazardResponsibility = _$hazardResponsibilityInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _hazardResponsibilitiesService.createOrEdit(
				hazardResponsibility
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditHazardResponsibilityModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$hazardResponsibilityInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/HazardResponsibilities";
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