(function ($) {
    app.modals.CreateOrEditAuditFindingModal = function () {

        var _auditFindingsService = abp.services.app.auditFindings;

        var _modalManager;
        var _$auditFindingInformationForm = null;

		        var _AuditFindingchecklistQuestionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/ChecklistQuestionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_AuditFindingChecklistQuestionLookupTableModal.js',
            modalClass: 'ChecklistQuestionLookupTableModal'
        });        var _AuditFindingorganizationProcessLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/OrganizationProcessLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_AuditFindingOrganizationProcessLookupTableModal.js',
            modalClass: 'OrganizationProcessLookupTableModal'
        });        var _AuditFindingorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AuditFindings/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AuditFindings/_AuditFindingOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
        var _createReportModal = new app.XLModalManager({
            viewUrl: abp.appPath + "App/InternalAuditSchedules/GetReport",
            //  scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InernalAuditSchedule/_GetAuditPlanChecklistModel.js",
            modalClass: "GetAuditCharts"
        });
        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$auditFindingInformationForm = _modalManager.getModal().find('form[name=AuditFindingInformationsForm]');
            _$auditFindingInformationForm.validate();
        };

		          $('#OpenChecklistQuestionLookupTableButton').click(function () {

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();

            _AuditFindingchecklistQuestionLookupTableModal.open({ id: auditFinding.checklistQuestionId, displayName: auditFinding.checklistQuestionQuestion }, function (data) {
                _$auditFindingInformationForm.find('input[name=checklistQuestionQuestion]').val(data.displayName); 
                _$auditFindingInformationForm.find('input[name=checklistQuestionId]').val(data.id); 
            });
        });
		
		$('#ClearChecklistQuestionQuestionButton').click(function () {
                _$auditFindingInformationForm.find('input[name=checklistQuestionQuestion]').val(''); 
                _$auditFindingInformationForm.find('input[name=checklistQuestionId]').val(''); 
        });
		
        $('#OpenOrganizationProcessLookupTableButton').click(function () {

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();

            _AuditFindingorganizationProcessLookupTableModal.open({ id: auditFinding.organizationProcessId, displayName: auditFinding.organizationProcessOrganizationProcessName }, function (data) {
                _$auditFindingInformationForm.find('input[name=organizationProcessOrganizationProcessName]').val(data.displayName); 
                _$auditFindingInformationForm.find('input[name=organizationProcessId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationProcessOrganizationProcessNameButton').click(function () {
                _$auditFindingInformationForm.find('input[name=organizationProcessOrganizationProcessName]').val(''); 
                _$auditFindingInformationForm.find('input[name=organizationProcessId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();

            _AuditFindingorganizationUnitLookupTableModal.open({ id: auditFinding.organizationUnitId, displayName: auditFinding.organizationUnitDisplayName }, function (data) {
                _$auditFindingInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$auditFindingInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$auditFindingInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$auditFindingInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		


        this.save = function () {
            if (!_$auditFindingInformationForm.valid()) {
                return;
            }
            if ($('#AuditFinding_ChecklistQuestionId').prop('required') && $('#AuditFinding_ChecklistQuestionId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ChecklistQuestion')));
                return;
            }
            if ($('#AuditFinding_OrganizationProcessId').prop('required') && $('#AuditFinding_OrganizationProcessId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationProcess')));
                return;
            }
            if ($('#AuditFinding_OrganizationUnitId').prop('required') && $('#AuditFinding_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            
          var isReport=  $('#isReportRefresh').val();
            var auditFinding = _$auditFindingInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _auditFindingsService.createOrEdit(
				auditFinding
			 ).done(function () {
                 abp.notify.info(app.localize('SavedSuccessfully'));
                 abp.event.trigger('app.createOrEditAuditFindingModalSaved');

                 _modalManager.close();
                 debugger;
                 if (isReport != 3) {
                     $.ajax({
                         type: "POST",
                         url: abp.appPath + "App/InternalAuditSchedules/GetReport",
                         dataType: "html",
                         data: {
                             auditPlanid: $("#planIdf").val(),
                             Ischart: 3,
                             Type: $("#typef").val() ,
                             IsReport: 'false'
                 },
                 success: function (data) {
                     abp.ui.clearBusy();
                     $("#AuditReport").html("")
                     $("#AuditReport").html(data)
                     $("#generatereport").hide();
                     $("#getsignature").show();
                     $("#print").show();

                 }
             });
                 }
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);