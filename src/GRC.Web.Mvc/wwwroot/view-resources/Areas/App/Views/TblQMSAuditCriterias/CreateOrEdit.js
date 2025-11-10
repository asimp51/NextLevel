ï»¿(function () {
    $(function () {
        var _tblQMSAuditCriteriasService = abp.services.app.tblQMSAuditCriterias;

        var _$tblQMSAuditCriteriaInformationForm = $('form[name=TblQMSAuditCriteriaInformationsForm]');
        _$tblQMSAuditCriteriaInformationForm.validate();

		        var _TblQMSAuditCriterialtAuditTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblQMSAuditCriterias/LTAuditTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblQMSAuditCriterias/_TblQMSAuditCriteriaLTAuditTypeLookupTableModal.js',
            modalClass: 'LTAuditTypeLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenLTAuditTypeLookupTableButton').click(function () {

            var tblQMSAuditCriteria = _$tblQMSAuditCriteriaInformationForm.serializeFormToObject();

            _TblQMSAuditCriterialtAuditTypeLookupTableModal.open({ id: tblQMSAuditCriteria.auditTypeId, displayName: tblQMSAuditCriteria.ltAuditTypeAuditTypeName }, function (data) {
                _$tblQMSAuditCriteriaInformationForm.find('input[name=ltAuditTypeAuditTypeName]').val(data.displayName); 
                _$tblQMSAuditCriteriaInformationForm.find('input[name=auditTypeId]').val(data.id); 
            });
        });
		
		$('#ClearLTAuditTypeAuditTypeNameButton').click(function () {
                _$tblQMSAuditCriteriaInformationForm.find('input[name=ltAuditTypeAuditTypeName]').val(''); 
                _$tblQMSAuditCriteriaInformationForm.find('input[name=auditTypeId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$tblQMSAuditCriteriaInformationForm.valid()) {
                return;
            }
            if ($('#TblQMSAuditCriteria_AuditTypeId').prop('required') && $('#TblQMSAuditCriteria_AuditTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('LTAuditType')));
                return;
            }

            var tblQMSAuditCriteria = _$tblQMSAuditCriteriaInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblQMSAuditCriteriasService.createOrEdit(
				tblQMSAuditCriteria
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblQMSAuditCriteriaModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblQMSAuditCriteriaInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblQMSAuditCriterias";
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