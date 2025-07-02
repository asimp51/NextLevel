(function ($) {
    app.modals.CreateOrEditKPIModal = function () {

        var _kpIsService = abp.services.app.kPIs;

        var _modalManager;
        var _$kpiInformationForm = null;

		        var _KPIorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIs/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIs/_KPIOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
		
		
         function formatState(state) {
            if (!state.id) {
                return state.text;
            }
            var profileId = (state.element.title == "" ? null : state.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
            );
            return $state;

        }
        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            $("#organizationUnitId").select2();
            $(".status-input").select2();

            $(".select2-employee").select2({
                templateResult: formatState,
                templateSelection: formatState

            });
            _$kpiInformationForm = _modalManager.getModal().find('form[name=KPIInformationsForm]');
            _$kpiInformationForm.validate();

             $(document).on('change', 'input:radio[name="visualization"]', function (e) {
                debugger;
                
                if (this.value == 1) {
                    $("#Thresholds").hide()
                    $("#KPI_StartValuelbl").text(app.localize('StartValue'))
                    $("#KPI_TargetValuelbl").text(app.localize('TargetValue'))

                }
                else {
                    $("#Thresholds").show()
                     $("#KPI_StartValuelbl").text(app.localize('MinValue'))
                    $("#KPI_TargetValuelbl").text(app.localize('MaxValue'))
                }


            });
        };

		          $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var kpi = _$kpiInformationForm.serializeFormToObject();

            _KPIorganizationUnitLookupTableModal.open({ id: kpi.organizationUnitId, displayName: kpi.organizationUnitDisplayName }, function (data) {
                _$kpiInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$kpiInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$kpiInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$kpiInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		


        this.save = function () {
            if (!_$kpiInformationForm.valid()) {
                return;
            }
            if ($('#KPI_OrganizationUnitId').prop('required') && $('#KPI_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }

            
            var WorkingDays = [];

            var kpi = _$kpiInformationForm.serializeFormToObject();
                                kpi.organizationUnitId = $("#organizationUnitId").val();
                                var dropDownTreeInstance = ej.base.getComponent(document.getElementById('assignedTo'), 'dropdowntree');  
            if (dropDownTreeInstance.value != null) {
                var selectedItem = data.find(item => item.id == dropDownTreeInstance.value).id.split("-");
                kpi.assignedTo = selectedItem[1];
            }
            $('input:checkbox[name="WorkingDays"]:checked').each(function () {

                WorkingDays.push(this.value);

            });
            debugger
            kpi.WorkingDaysList = WorkingDays;

            
			
			 _modalManager.setBusy(true);
			 _kpIsService.createOrEdit(
				kpi
			 ).done(function () {
               abp.notify.success(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditKPIModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);