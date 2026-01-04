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
            modal.find('.datepicker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                viewMode: 'months',
                format: 'MM/YYYY',
                //    viewMode: 'months',
                //minDate: new Date(),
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
            modalId = _modalManager.getModalId();

            modal.find(".select2-employee").select2({
                templateResult: formatState,
                templateSelection: formatState,
                dropdownParent: $('#' + modalId)

            });
            modal.find("#organizationUnitId").select2();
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
            debugger;
          
            var period = $("#AnalyticReport_StartPeriod").val();
            const myArray = period.split("/");
            //var myDateArray = "2008-03-02".split("-");
            //var theDate = moment(period).year(1);
            //alert(theDate);
            var Date = new window.Date(myArray[1],myArray[0]-1, "01");
            Date.setFullYear(Date.getFullYear() + 1);
            if (myArray[0] == "01") {

                $("#AnalyticReport_From").data("DateTimePicker").date("01/01/" + myArray[1]);
                $("#AnalyticReport_To").data("DateTimePicker").date("12/31/" + myArray[1]);

            }
            else if (myArray[0] == "02") {

                $("#AnalyticReport_From").data("DateTimePicker").date("02/01/" + myArray[1]);
                Date.setMonth(0);
                Date.setDate(31)
                $("#AnalyticReport_To").data("DateTimePicker").date(Date);

            }
            else if (myArray[0] == "03") {

                $("#AnalyticReport_From").data("DateTimePicker").date("03/01/" + myArray[1]);
                Date.setMonth(1);
                Date.setDate(28)

                $("#AnalyticReport_To").data("DateTimePicker").date(Date);

            }
            else if (myArray[0] == "04") {

                $("#AnalyticReport_From").data("DateTimePicker").date("04/01/" + myArray[1]);
                Date.setMonth(2);
                Date.setDate(31)

                $("#AnalyticReport_To").data("DateTimePicker").date(Date);

            }
            else if (myArray[0] == "05") {

                $("#AnalyticReport_From").data("DateTimePicker").date("05/01/" + myArray[1]);
                Date.setMonth(3);
                Date.setDate(30)

                $("#AnalyticReport_To").data("DateTimePicker").date(Date);

            }
            else if (myArray[0] == "06") {

                $("#AnalyticReport_From").data("DateTimePicker").date("06/01/" + myArray[1]);
                Date.setMonth(4);
                Date.setDate(31)

                $("#AnalyticReport_To").data("DateTimePicker").date(Date);

            }
            else if (myArray[0] == "07") {

                $("#AnalyticReport_From").data("DateTimePicker").date("07/01/" + myArray[1]);
                Date.setMonth(5);
                Date.setDate(30)

                $("#AnalyticReport_To").data("DateTimePicker").date(Date);

            }
            else if (myArray[0] == "08") {

                $("#AnalyticReport_From").data("DateTimePicker").date("08/01/" + myArray[1]);
                Date.setMonth(6);
                Date.setDate(31)

                $("#AnalyticReport_To").data("DateTimePicker").date(Date);

            }
            else if (myArray[0] == "09") {

                $("#AnalyticReport_From").data("DateTimePicker").date("09/01/" + myArray[1]);
                Date.setMonth(7);
                Date.setDate(31)

                $("#AnalyticReport_To").data("DateTimePicker").date(Date);

            }
            else if (myArray[0] == "10") {

                $("#AnalyticReport_From").data("DateTimePicker").date("10/01/" + myArray[1]);
                Date.setMonth(8);
                Date.setDate(30)

                $("#AnalyticReport_To").data("DateTimePicker").date(Date);

            }
            else if (myArray[0] == "11") {

                $("#AnalyticReport_From").data("DateTimePicker").date("11/01/" + myArray[1]);
                Date.setMonth(9);
                Date.setDate(31)

                $("#AnalyticReport_To").data("DateTimePicker").date(Date);

            }
            else if (myArray[0] == "12") {

                $("#AnalyticReport_From").data("DateTimePicker").date("12/01/" + myArray[1]);
                Date.setMonth(10);
                Date.setDate(30)

                $("#AnalyticReport_To").data("DateTimePicker").date(Date);

            }
              var analyticReport = _$analyticReportInformationForm.serializeFormToObject();
            analyticReport.MemberedTeam = MemberedTeam;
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