ï»¿(function () {
    $(function () {
        var _riskHazardResponsibiltiesService = abp.services.app.riskHazardResponsibilties;

        var _$riskHazardResponsibiltyInformationForm = $('form[name=RiskHazardResponsibiltyInformationsForm]');
        _$riskHazardResponsibiltyInformationForm.validate();

		        var _RiskHazardResponsibiltyriskHazardLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazardResponsibilties/RiskHazardLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazardResponsibilties/_RiskHazardResponsibiltyRiskHazardLookupTableModal.js',
            modalClass: 'RiskHazardLookupTableModal'
        });        var _RiskHazardResponsibiltyuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazardResponsibilties/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazardResponsibilties/_RiskHazardResponsibiltyUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenRiskHazardLookupTableButton').click(function () {

            var riskHazardResponsibilty = _$riskHazardResponsibiltyInformationForm.serializeFormToObject();

            _RiskHazardResponsibiltyriskHazardLookupTableModal.open({ id: riskHazardResponsibilty.riskHazardId, displayName: riskHazardResponsibilty.riskHazardDescription }, function (data) {
                _$riskHazardResponsibiltyInformationForm.find('input[name=riskHazardDescription]').val(data.displayName); 
                _$riskHazardResponsibiltyInformationForm.find('input[name=riskHazardId]').val(data.id); 
            });
        });
		
		$('#ClearRiskHazardDescriptionButton').click(function () {
                _$riskHazardResponsibiltyInformationForm.find('input[name=riskHazardDescription]').val(''); 
                _$riskHazardResponsibiltyInformationForm.find('input[name=riskHazardId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var riskHazardResponsibilty = _$riskHazardResponsibiltyInformationForm.serializeFormToObject();

            _RiskHazardResponsibiltyuserLookupTableModal.open({ id: riskHazardResponsibilty.userId, displayName: riskHazardResponsibilty.userName }, function (data) {
                _$riskHazardResponsibiltyInformationForm.find('input[name=userName]').val(data.displayName); 
                _$riskHazardResponsibiltyInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$riskHazardResponsibiltyInformationForm.find('input[name=userName]').val(''); 
                _$riskHazardResponsibiltyInformationForm.find('input[name=userId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$riskHazardResponsibiltyInformationForm.valid()) {
                return;
            }
            if ($('#RiskHazardResponsibilty_RiskHazardId').prop('required') && $('#RiskHazardResponsibilty_RiskHazardId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskHazard')));
                return;
            }
            if ($('#RiskHazardResponsibilty_UserId').prop('required') && $('#RiskHazardResponsibilty_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var riskHazardResponsibilty = _$riskHazardResponsibiltyInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _riskHazardResponsibiltiesService.createOrEdit(
				riskHazardResponsibilty
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditRiskHazardResponsibiltyModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$riskHazardResponsibiltyInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/RiskHazardResponsibilties";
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