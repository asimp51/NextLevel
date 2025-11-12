ï»¿(function () {
    $(function () {
        var _kpiRisksService = abp.services.app.kpiRisks;

        var _$kpiRiskInformationForm = $('form[name=KPIRiskInformationsForm]');
        _$kpiRiskInformationForm.validate();

		        var _KPIRiskkpiLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIRisks/KPILookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIRisks/_KPIRiskKPILookupTableModal.js',
            modalClass: 'KPILookupTableModal'
        });        var _KPIRiskriskLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIRisks/RiskLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIRisks/_KPIRiskRiskLookupTableModal.js',
            modalClass: 'RiskLookupTableModal'
        });
   		
        

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenKPILookupTableButton').click(function () {

            var kpiRisk = _$kpiRiskInformationForm.serializeFormToObject();

            _KPIRiskkpiLookupTableModal.open({ id: kpiRisk.kpiId, displayName: kpiRisk.kpiKPIName }, function (data) {
                _$kpiRiskInformationForm.find('input[name=kpiKPIName]').val(data.displayName); 
                _$kpiRiskInformationForm.find('input[name=kpiId]').val(data.id); 
            });
        });
		
		$('#ClearKPIKPINameButton').click(function () {
                _$kpiRiskInformationForm.find('input[name=kpiKPIName]').val(''); 
                _$kpiRiskInformationForm.find('input[name=kpiId]').val(''); 
        });
		
        $('#OpenRiskLookupTableButton').click(function () {

            var kpiRisk = _$kpiRiskInformationForm.serializeFormToObject();

            _KPIRiskriskLookupTableModal.open({ id: kpiRisk.riskId, displayName: kpiRisk.riskTitle }, function (data) {
                _$kpiRiskInformationForm.find('input[name=riskTitle]').val(data.displayName); 
                _$kpiRiskInformationForm.find('input[name=riskId]').val(data.id); 
            });
        });
		
		$('#ClearRiskTitleButton').click(function () {
                _$kpiRiskInformationForm.find('input[name=riskTitle]').val(''); 
                _$kpiRiskInformationForm.find('input[name=riskId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$kpiRiskInformationForm.valid()) {
                return;
            }
            if ($('#KPIRisk_KPIId').prop('required') && $('#KPIRisk_KPIId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('KPI')));
                return;
            }
            if ($('#KPIRisk_RiskId').prop('required') && $('#KPIRisk_RiskId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Risk')));
                return;
            }

            

            var kpiRisk = _$kpiRiskInformationForm.serializeFormToObject();
            
			
			
			 abp.ui.setBusy();
			 _kpiRisksService.createOrEdit(
				kpiRisk
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditKPIRiskModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$kpiRiskInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/KPIRisks";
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