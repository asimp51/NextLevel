ï»¿(function ($) {
    app.modals.CreateOrEditMOCSubCategoryModal = function () {

        var _mocSubCategoriesService = abp.services.app.mOCSubCategories;

        var _modalManager;
        var _$mocSubCategoryInformationForm = null;

		        var _MOCSubCategorymocCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/MOCSubCategories/MOCCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/MOCSubCategories/_MOCSubCategoryMOCCategoryLookupTableModal.js',
            modalClass: 'MOCCategoryLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$mocSubCategoryInformationForm = _modalManager.getModal().find('form[name=MOCSubCategoryInformationsForm]');
            _$mocSubCategoryInformationForm.validate();
        };

		          $('#OpenMOCCategoryLookupTableButton').click(function () {

            var mocSubCategory = _$mocSubCategoryInformationForm.serializeFormToObject();

            _MOCSubCategorymocCategoryLookupTableModal.open({ id: mocSubCategory.mocCategoryId, displayName: mocSubCategory.mocCategoryTitle }, function (data) {
                _$mocSubCategoryInformationForm.find('input[name=mocCategoryTitle]').val(data.displayName); 
                _$mocSubCategoryInformationForm.find('input[name=mocCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearMOCCategoryTitleButton').click(function () {
                _$mocSubCategoryInformationForm.find('input[name=mocCategoryTitle]').val(''); 
                _$mocSubCategoryInformationForm.find('input[name=mocCategoryId]').val(''); 
        });
		


        this.save = function () {
            if (!_$mocSubCategoryInformationForm.valid()) {
                return;
            }
            if ($('#MOCSubCategory_MOCCategoryId').prop('required') && $('#MOCSubCategory_MOCCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('MOCCategory')));
                return;
            }

            

            var mocSubCategory = _$mocSubCategoryInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _mocSubCategoriesService.createOrEdit(
				mocSubCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditMOCSubCategoryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);