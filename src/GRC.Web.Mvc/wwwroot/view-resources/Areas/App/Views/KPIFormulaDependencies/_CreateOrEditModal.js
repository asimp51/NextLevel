ï»¿(function ($) {
    app.modals.CreateOrEditKPIFormulaDependencyModal = function () {

        var _kpiFormulaDependenciesService = abp.services.app.kpiFormulaDependencies;

        var _modalManager;
        var _$kpiFormulaDependencyInformationForm = null;

		        var _KPIFormulaDependencykpiLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIFormulaDependencies/KPILookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIFormulaDependencies/_KPIFormulaDependencyKPILookupTableModal.js',
            modalClass: 'KPILookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$kpiFormulaDependencyInformationForm = _modalManager.getModal().find('form[name=KPIFormulaDependencyInformationsForm]');
            _$kpiFormulaDependencyInformationForm.validate();
        };

		          $('#OpenKPILookupTableButton').click(function () {

            var kpiFormulaDependency = _$kpiFormulaDependencyInformationForm.serializeFormToObject();

            _KPIFormulaDependencykpiLookupTableModal.open({ id: kpiFormulaDependency.parentKPIId, displayName: kpiFormulaDependency.kpiKPIName }, function (data) {
                _$kpiFormulaDependencyInformationForm.find('input[name=kpiKPIName]').val(data.displayName); 
                _$kpiFormulaDependencyInformationForm.find('input[name=parentKPIId]').val(data.id); 
            });
        });
		
		$('#ClearKPIKPINameButton').click(function () {
                _$kpiFormulaDependencyInformationForm.find('input[name=kpiKPIName]').val(''); 
                _$kpiFormulaDependencyInformationForm.find('input[name=parentKPIId]').val(''); 
        });
		
        $('#OpenKPI2LookupTableButton').click(function () {

            var kpiFormulaDependency = _$kpiFormulaDependencyInformationForm.serializeFormToObject();

            _KPIFormulaDependencykpiLookupTableModal.open({ id: kpiFormulaDependency.dependentKPIId, displayName: kpiFormulaDependency.kpiKPIName2 }, function (data) {
                _$kpiFormulaDependencyInformationForm.find('input[name=kpiKPIName2]').val(data.displayName); 
                _$kpiFormulaDependencyInformationForm.find('input[name=dependentKPIId]').val(data.id); 
            });
        });
		
		$('#ClearKPIKPIName2Button').click(function () {
                _$kpiFormulaDependencyInformationForm.find('input[name=kpiKPIName2]').val(''); 
                _$kpiFormulaDependencyInformationForm.find('input[name=dependentKPIId]').val(''); 
        });
		


        this.save = function () {
            if (!_$kpiFormulaDependencyInformationForm.valid()) {
                return;
            }
            if ($('#KPIFormulaDependency_ParentKPIId').prop('required') && $('#KPIFormulaDependency_ParentKPIId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('KPI')));
                return;
            }
            if ($('#KPIFormulaDependency_DependentKPIId').prop('required') && $('#KPIFormulaDependency_DependentKPIId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('KPI')));
                return;
            }

            

            var kpiFormulaDependency = _$kpiFormulaDependencyInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _kpiFormulaDependenciesService.createOrEdit(
				kpiFormulaDependency
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditKPIFormulaDependencyModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);