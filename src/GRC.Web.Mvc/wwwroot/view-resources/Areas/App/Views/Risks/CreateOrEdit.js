(function () {
    $(function () {
        var _risksService = abp.services.app.risks;

        var _$riskInformationForm = $('form[name=RiskInformationsForm]');
        _$riskInformationForm.validate();

		        var _RiskorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Risks/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Risks/_RiskOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var risk = _$riskInformationForm.serializeFormToObject();

            _RiskorganizationUnitLookupTableModal.open({ id: risk.organizationUnitId, displayName: risk.organizationUnitDisplayName }, function (data) {
                _$riskInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$riskInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$riskInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$riskInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$riskInformationForm.valid()) {
                return;
            }
            if ($('#Risk_OrganizationUnitId').prop('required') && $('#Risk_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }

            var risk = _$riskInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _risksService.createOrEdit(
				risk
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditRiskModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$riskInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Risks";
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