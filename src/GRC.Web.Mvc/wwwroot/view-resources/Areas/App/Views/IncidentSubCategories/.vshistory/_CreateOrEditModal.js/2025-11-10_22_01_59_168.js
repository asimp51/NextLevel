ï»¿(function ($) {
    app.modals.CreateOrEditIncidentSubCategoryModal = function () {

        var _incidentSubCategoriesService = abp.services.app.incidentSubCategories;

        var _modalManager;
        var _$incidentSubCategoryInformationForm = null;

		        var _IncidentSubCategoryincidentCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentSubCategories/IncidentCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentSubCategories/_IncidentSubCategoryIncidentCategoryLookupTableModal.js',
            modalClass: 'IncidentCategoryLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentSubCategoryInformationForm = _modalManager.getModal().find('form[name=IncidentSubCategoryInformationsForm]');
            _$incidentSubCategoryInformationForm.validate();
        };

		          $('#OpenIncidentCategoryLookupTableButton').click(function () {

            var incidentSubCategory = _$incidentSubCategoryInformationForm.serializeFormToObject();

            _IncidentSubCategoryincidentCategoryLookupTableModal.open({ id: incidentSubCategory.incidentCategoryId, displayName: incidentSubCategory.incidentCategoryCategoryName }, function (data) {
                _$incidentSubCategoryInformationForm.find('input[name=incidentCategoryCategoryName]').val(data.displayName); 
                _$incidentSubCategoryInformationForm.find('input[name=incidentCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentCategoryCategoryNameButton').click(function () {
                _$incidentSubCategoryInformationForm.find('input[name=incidentCategoryCategoryName]').val(''); 
                _$incidentSubCategoryInformationForm.find('input[name=incidentCategoryId]').val(''); 
        });
		


        this.save = function () {
            if (!_$incidentSubCategoryInformationForm.valid()) {
                return;
            }
            if ($('#IncidentSubCategory_IncidentCategoryId').prop('required') && $('#IncidentSubCategory_IncidentCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentCategory')));
                return;
            }

            var incidentSubCategory = _$incidentSubCategoryInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentSubCategoriesService.createOrEdit(
				incidentSubCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
                 abp.event.trigger('app.createOrEditIncidentSubCategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);