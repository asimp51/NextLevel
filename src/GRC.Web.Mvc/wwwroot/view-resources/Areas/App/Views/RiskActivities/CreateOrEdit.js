ï»¿(function () {
    $(function () {
        var _riskActivitiesService = abp.services.app.riskActivities;

        var _$riskActivityInformationForm = $('form[name=RiskActivityInformationsForm]');
        _$riskActivityInformationForm.validate();

		        var _RiskActivityriskLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskActivities/RiskLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskActivities/_RiskActivityRiskLookupTableModal.js',
            modalClass: 'RiskLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenRiskLookupTableButton').click(function () {

            var riskActivity = _$riskActivityInformationForm.serializeFormToObject();

            _RiskActivityriskLookupTableModal.open({ id: riskActivity.riskId, displayName: riskActivity.riskTitle }, function (data) {
                _$riskActivityInformationForm.find('input[name=riskTitle]').val(data.displayName); 
                _$riskActivityInformationForm.find('input[name=riskId]').val(data.id); 
            });
        });
		
		$('#ClearRiskTitleButton').click(function () {
                _$riskActivityInformationForm.find('input[name=riskTitle]').val(''); 
                _$riskActivityInformationForm.find('input[name=riskId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$riskActivityInformationForm.valid()) {
                return;
            }
            if ($('#RiskActivity_RiskId').prop('required') && $('#RiskActivity_RiskId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Risk')));
                return;
            }

            var riskActivity = _$riskActivityInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _riskActivitiesService.createOrEdit(
				riskActivity
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditRiskActivityModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$riskActivityInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/RiskActivities";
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