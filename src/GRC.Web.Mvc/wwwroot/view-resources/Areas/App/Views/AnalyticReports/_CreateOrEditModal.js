(function ($) {
    app.modals.CreateOrEditAnalyticReportModal = function () {

        var _analyticReportsService = abp.services.app.analyticReports;

        var _modalManager;
        var _$analyticReportInformationForm = null;

		        var _AnalyticReportuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticReports/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticReports/_AnalyticReportUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _AnalyticReportorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticReports/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticReports/_AnalyticReportOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            // Dual Listbox
            var listBoxes = modal.find(".dual-listbox");
            listBoxes.each(function () {
                var $this = $(this);
                // get titles
                var availableTitle = ($this.attr("data-available-title") != null) ? $this.attr("data-available-title") : "Available options";
                var selectedTitle = ($this.attr("data-selected-title") != null) ? $this.attr("data-selected-title") : "Selected options";

                // get button labels
                var addLabel = ($this.attr("data-add") != null) ? $this.attr("data-add") : "Add";
                var removeLabel = ($this.attr("data-remove") != null) ? $this.attr("data-remove") : "Remove";
                var addAllLabel = ($this.attr("data-add-all") != null) ? $this.attr("data-add-all") : "Add All";
                var removeAllLabel = ($this.attr("data-remove-all") != null) ? $this.attr("data-remove-all") : "Remove All";

                // get options
                //var options = [];
                //$this.children("option").each(function () {
                //    var value = $(this).val();
                //    var label = $(this).text();
                //    options.push({
                //        text: label,
                //        value: value
                //    });
                //});

                // get search option
                var search = "false"; //($this.attr("data-search") != null) ? $this.attr("data-search") : "";

                // init dual listbox
                var dualListBox = new DualListbox($this.get(0), {
                    addEvent: function (value) {
                        console.log(value);
                    },
                    removeEvent: function (value) {
                        console.log(value);
                    },
                    availableTitle: availableTitle,
                    selectedTitle: selectedTitle,
                    addButtonText: addLabel,
                    removeButtonText: removeLabel,
                    addAllButtonText: addAllLabel,
                    removeAllButtonText: removeAllLabel,
                    //  options: options,
                });
                debugger;
                //  if (search == "false") {
                dualListBox.search.classList.add("dual-listbox__search--hidden");
                //  }


            });

            _$analyticReportInformationForm = _modalManager.getModal().find('form[name=AnalyticReportInformationsForm]');
            _$analyticReportInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var analyticReport = _$analyticReportInformationForm.serializeFormToObject();

            _AnalyticReportuserLookupTableModal.open({ id: analyticReport.userId, displayName: analyticReport.userName }, function (data) {
                _$analyticReportInformationForm.find('input[name=userName]').val(data.displayName); 
                _$analyticReportInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$analyticReportInformationForm.find('input[name=userName]').val(''); 
                _$analyticReportInformationForm.find('input[name=userId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var analyticReport = _$analyticReportInformationForm.serializeFormToObject();

            _AnalyticReportorganizationUnitLookupTableModal.open({ id: analyticReport.organizationUnitId, displayName: analyticReport.organizationUnitDisplayName }, function (data) {
                _$analyticReportInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$analyticReportInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$analyticReportInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$analyticReportInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		


        this.save = function () {
            if (!_$analyticReportInformationForm.valid()) {
                return;
            }
            if ($('#AnalyticReport_UserId').prop('required') && $('#AnalyticReport_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#AnalyticReport_OrganizationUnitId').prop('required') && $('#AnalyticReport_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }

            var MemberedTeam = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            $("#Category :selected").each(function () {
                MemberedTeam.push(this.value);
            });
            var analyticReport = _$analyticReportInformationForm.serializeFormToObject();
            analyticReport.MemberedTeam = MemberedTeam,
			
			 _modalManager.setBusy(true);
			 _analyticReportsService.createOrEdit(
				analyticReport
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditAnalyticReportModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);