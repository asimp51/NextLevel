ï»¿(function () {
    $(function () {
        var _tblHSEHazardSubCategoriesService = abp.services.app.tblHSEHazardSubCategories;

        var _$tblHSEHazardSubCategoryInformationForm = $('form[name=TblHSEHazardSubCategoryInformationsForm]');
        _$tblHSEHazardSubCategoryInformationForm.validate();

		        var _TblHSEHazardSubCategorytblHSEHazardCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEHazardSubCategories/TblHSEHazardCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblHSEHazardSubCategories/_TblHSEHazardSubCategoryTblHSEHazardCategoryLookupTableModal.js',
            modalClass: 'TblHSEHazardCategoryLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenTblHSEHazardCategoryLookupTableButton').click(function () {

            var tblHSEHazardSubCategory = _$tblHSEHazardSubCategoryInformationForm.serializeFormToObject();

            _TblHSEHazardSubCategorytblHSEHazardCategoryLookupTableModal.open({ id: tblHSEHazardSubCategory.hazardCategoryId, displayName: tblHSEHazardSubCategory.tblHSEHazardCategoryHazardCategoryName }, function (data) {
                _$tblHSEHazardSubCategoryInformationForm.find('input[name=tblHSEHazardCategoryHazardCategoryName]').val(data.displayName); 
                _$tblHSEHazardSubCategoryInformationForm.find('input[name=hazardCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearTblHSEHazardCategoryHazardCategoryNameButton').click(function () {
                _$tblHSEHazardSubCategoryInformationForm.find('input[name=tblHSEHazardCategoryHazardCategoryName]').val(''); 
                _$tblHSEHazardSubCategoryInformationForm.find('input[name=hazardCategoryId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$tblHSEHazardSubCategoryInformationForm.valid()) {
                return;
            }
            if ($('#TblHSEHazardSubCategory_HazardCategoryId').prop('required') && $('#TblHSEHazardSubCategory_HazardCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblHSEHazardCategory')));
                return;
            }

            var tblHSEHazardSubCategory = _$tblHSEHazardSubCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEHazardSubCategoriesService.createOrEdit(
				tblHSEHazardSubCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEHazardSubCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEHazardSubCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEHazardSubCategories";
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