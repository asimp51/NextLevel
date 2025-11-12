ï»¿(function ($) {
    app.modals.CreateOrEditKPIReportTemplateModal = function () {

        var _kpiReportTemplatesService = abp.services.app.kpiReportTemplates;

        var _modalManager;
        var _$kpiReportTemplateInformationForm = null;

		        var _KPIReportTemplateuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIReportTemplates/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIReportTemplates/_KPIReportTemplateUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$kpiReportTemplateInformationForm = _modalManager.getModal().find('form[name=KPIReportTemplateInformationsForm]');
            _$kpiReportTemplateInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var kpiReportTemplate = _$kpiReportTemplateInformationForm.serializeFormToObject();

            _KPIReportTemplateuserLookupTableModal.open({ id: kpiReportTemplate.userId, displayName: kpiReportTemplate.userName }, function (data) {
                _$kpiReportTemplateInformationForm.find('input[name=userName]').val(data.displayName); 
                _$kpiReportTemplateInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$kpiReportTemplateInformationForm.find('input[name=userName]').val(''); 
                _$kpiReportTemplateInformationForm.find('input[name=userId]').val(''); 
        });
		


        this.save = function () {
            if (!_$kpiReportTemplateInformationForm.valid()) {
                return;
            }
            if ($('#KPIReportTemplate_UserId').prop('required') && $('#KPIReportTemplate_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            

            var kpiReportTemplate = _$kpiReportTemplateInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _kpiReportTemplatesService.createOrEdit(
				kpiReportTemplate
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditKPIReportTemplateModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);