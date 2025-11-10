ï»¿(function ($) {
    app.modals.CreateOrEditOrganizationalChartModal = function () {
        debugger;

        var _organizationalChartsService = abp.services.app.organizationalCharts;

        var _modalManager;
        var _$organizationalChartInformationForm = null;

		        var _OrganizationalChartuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/OrganizationalCharts/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/OrganizationalCharts/_OrganizationalChartUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$organizationalChartInformationForm = _modalManager.getModal().find('form[name=OrganizationalChartInformationsForm]');
            _$organizationalChartInformationForm.validate();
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
            function formatState1(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId = (state.element.title == "" ? null : state.element.title)
                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;
                var $state = $(
                    '<span><img class="profile-image-sm rounded-circle" /> <span></span></span>'
                );

                // Use .text() instead of HTML string concatenation to avoid script injection issues
                $state.find("span").text(state.text);
                $state.find("img").attr("src", profilePicture);

                return $state;
            }
            modal.find(".select2-employee").select2({
                templateResult: formatState,
                templateSelection: formatState1

            });

        };

		          $('#OpenUserLookupTableButton').click(function () {

            var organizationalChart = _$organizationalChartInformationForm.serializeFormToObject();

            _OrganizationalChartuserLookupTableModal.open({ id: organizationalChart.userId, displayName: organizationalChart.userName }, function (data) {
                _$organizationalChartInformationForm.find('input[name=userName]').val(data.displayName); 
                _$organizationalChartInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$organizationalChartInformationForm.find('input[name=userName]').val(''); 
                _$organizationalChartInformationForm.find('input[name=userId]').val(''); 
        });
		


        this.save = function () {
            if (!_$organizationalChartInformationForm.valid()) {
                return;
            }
            if ($('#OrganizationalChart_UserId').prop('required') && $('#OrganizationalChart_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var organizationalChart = _$organizationalChartInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _organizationalChartsService.createOrEdit(
				organizationalChart
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditOrganizationalChartModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);