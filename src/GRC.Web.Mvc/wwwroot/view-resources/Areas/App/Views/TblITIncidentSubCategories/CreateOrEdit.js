ï»¿(function () {
    $(function () {
        var _tblITIncidentSubCategoriesService = abp.services.app.tblITIncidentSubCategories;

        var _$tblITIncidentSubCategoryInformationForm = $('form[name=TblITIncidentSubCategoryInformationsForm]');
        _$tblITIncidentSubCategoryInformationForm.validate();

		        var _TblITIncidentSubCategorytblITIncidentCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblITIncidentSubCategories/TblITIncidentCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblITIncidentSubCategories/_TblITIncidentSubCategoryTblITIncidentCategoryLookupTableModal.js',
            modalClass: 'TblITIncidentCategoryLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenTblITIncidentCategoryLookupTableButton').click(function () {

            var tblITIncidentSubCategory = _$tblITIncidentSubCategoryInformationForm.serializeFormToObject();

            _TblITIncidentSubCategorytblITIncidentCategoryLookupTableModal.open({ id: tblITIncidentSubCategory.incidentCategoryId, displayName: tblITIncidentSubCategory.tblITIncidentCategoryIncidentCategory }, function (data) {
                _$tblITIncidentSubCategoryInformationForm.find('input[name=tblITIncidentCategoryIncidentCategory]').val(data.displayName); 
                _$tblITIncidentSubCategoryInformationForm.find('input[name=incidentCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearTblITIncidentCategoryIncidentCategoryButton').click(function () {
                _$tblITIncidentSubCategoryInformationForm.find('input[name=tblITIncidentCategoryIncidentCategory]').val(''); 
                _$tblITIncidentSubCategoryInformationForm.find('input[name=incidentCategoryId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$tblITIncidentSubCategoryInformationForm.valid()) {
                return;
            }
            if ($('#TblITIncidentSubCategory_IncidentCategoryId').prop('required') && $('#TblITIncidentSubCategory_IncidentCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblITIncidentCategory')));
                return;
            }

            var tblITIncidentSubCategory = _$tblITIncidentSubCategoryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblITIncidentSubCategoriesService.createOrEdit(
				tblITIncidentSubCategory
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblITIncidentSubCategoryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblITIncidentSubCategoryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblITIncidentSubCategories";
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