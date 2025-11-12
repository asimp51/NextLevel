ï»¿(function () {
    $(function () {
        var _ltAuditCriteriasService = abp.services.app.lTAuditCriterias;

        var _$ltAuditCriteriaInformationForm = $('form[name=LTAuditCriteriaInformationsForm]');
        _$ltAuditCriteriaInformationForm.validate();

		        var _LTAuditCriterialtAuditTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTAuditCriterias/LTAuditTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/LTAuditCriterias/_LTAuditCriteriaLTAuditTypeLookupTableModal.js',
            modalClass: 'LTAuditTypeLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenLTAuditTypeLookupTableButton').click(function () {

            var ltAuditCriteria = _$ltAuditCriteriaInformationForm.serializeFormToObject();

            _LTAuditCriterialtAuditTypeLookupTableModal.open({ id: ltAuditCriteria.ltAuditTypeId, displayName: ltAuditCriteria.ltAuditTypeAuditTypeName }, function (data) {
                _$ltAuditCriteriaInformationForm.find('input[name=ltAuditTypeAuditTypeName]').val(data.displayName); 
                _$ltAuditCriteriaInformationForm.find('input[name=ltAuditTypeId]').val(data.id); 
            });
        });
		
		$('#ClearLTAuditTypeAuditTypeNameButton').click(function () {
                _$ltAuditCriteriaInformationForm.find('input[name=ltAuditTypeAuditTypeName]').val(''); 
                _$ltAuditCriteriaInformationForm.find('input[name=ltAuditTypeId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$ltAuditCriteriaInformationForm.valid()) {
                return;
            }
            if ($('#LTAuditCriteria_LTAuditTypeId').prop('required') && $('#LTAuditCriteria_LTAuditTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('LTAuditType')));
                return;
            }

            var ltAuditCriteria = _$ltAuditCriteriaInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _ltAuditCriteriasService.createOrEdit(
				ltAuditCriteria
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditLTAuditCriteriaModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$ltAuditCriteriaInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/LTAuditCriterias";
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