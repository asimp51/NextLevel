ï»¿(function () {
    $(function () {
        var _riskHazardsService = abp.services.app.riskHazards;

        var _$riskHazardInformationForm = $('form[name=RiskHazardInformationsForm]');
        _$riskHazardInformationForm.validate();

		        var _RiskHazardriskImpactLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/RiskImpactLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_RiskHazardRiskImpactLookupTableModal.js',
            modalClass: 'RiskImpactLookupTableModal'
        });        var _RiskHazardriskTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/RiskTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_RiskHazardRiskTypeLookupTableModal.js',
            modalClass: 'RiskTypeLookupTableModal'
        });        var _RiskHazardriskActivityLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/RiskActivityLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_RiskHazardRiskActivityLookupTableModal.js',
            modalClass: 'RiskActivityLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenRiskImpactLookupTableButton').click(function () {

            var riskHazard = _$riskHazardInformationForm.serializeFormToObject();

            _RiskHazardriskImpactLookupTableModal.open({ id: riskHazard.riskImpactId, displayName: riskHazard.riskImpactTitle }, function (data) {
                _$riskHazardInformationForm.find('input[name=riskImpactTitle]').val(data.displayName); 
                _$riskHazardInformationForm.find('input[name=riskImpactId]').val(data.id); 
            });
        });
		
		$('#ClearRiskImpactTitleButton').click(function () {
                _$riskHazardInformationForm.find('input[name=riskImpactTitle]').val(''); 
                _$riskHazardInformationForm.find('input[name=riskImpactId]').val(''); 
        });
		
        $('#OpenRiskTypeLookupTableButton').click(function () {

            var riskHazard = _$riskHazardInformationForm.serializeFormToObject();

            _RiskHazardriskTypeLookupTableModal.open({ id: riskHazard.riskTypeId, displayName: riskHazard.riskTypeTitle }, function (data) {
                _$riskHazardInformationForm.find('input[name=riskTypeTitle]').val(data.displayName); 
                _$riskHazardInformationForm.find('input[name=riskTypeId]').val(data.id); 
            });
        });
		
		$('#ClearRiskTypeTitleButton').click(function () {
                _$riskHazardInformationForm.find('input[name=riskTypeTitle]').val(''); 
                _$riskHazardInformationForm.find('input[name=riskTypeId]').val(''); 
        });
		
        $('#OpenRiskActivityLookupTableButton').click(function () {

            var riskHazard = _$riskHazardInformationForm.serializeFormToObject();

            _RiskHazardriskActivityLookupTableModal.open({ id: riskHazard.riskActivityId, displayName: riskHazard.riskActivityActivity }, function (data) {
                _$riskHazardInformationForm.find('input[name=riskActivityActivity]').val(data.displayName); 
                _$riskHazardInformationForm.find('input[name=riskActivityId]').val(data.id); 
            });
        });
		
		$('#ClearRiskActivityActivityButton').click(function () {
                _$riskHazardInformationForm.find('input[name=riskActivityActivity]').val(''); 
                _$riskHazardInformationForm.find('input[name=riskActivityId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$riskHazardInformationForm.valid()) {
                return;
            }
            if ($('#RiskHazard_RiskImpactId').prop('required') && $('#RiskHazard_RiskImpactId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskImpact')));
                return;
            }
            if ($('#RiskHazard_RiskTypeId').prop('required') && $('#RiskHazard_RiskTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskType')));
                return;
            }
            if ($('#RiskHazard_RiskActivityId').prop('required') && $('#RiskHazard_RiskActivityId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('RiskActivity')));
                return;
            }

            var riskHazard = _$riskHazardInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _riskHazardsService.createOrEdit(
				riskHazard
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditRiskHazardModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$riskHazardInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/RiskHazards";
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