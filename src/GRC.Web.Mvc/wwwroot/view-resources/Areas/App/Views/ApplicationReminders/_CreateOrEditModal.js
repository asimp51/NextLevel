(function ($) {
    app.modals.CreateOrEditApplicationReminderModal = function () {

        var _applicationRemindersService = abp.services.app.applicationReminders;

        var _modalManager;
        var _$applicationReminderInformationForm = null;

		        var _ApplicationRemindertblTeamLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ApplicationReminders/TblTeamLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ApplicationReminders/_ApplicationReminderTblTeamLookupTableModal.js',
            modalClass: 'TblTeamLookupTableModal'
        });

        // Function to show/hide user and team dropdowns based on radio button selection
        function toggleDropdowns() {
            var isSingle = $('input[name="isSingle"]:checked').val();
            if (isSingle === '1') {
                $('#userDropdownSection').show();
                $('#teamDropdownSection').hide();
            } else if (isSingle === '0') {
                $('#userDropdownSection').hide();
                $('#teamDropdownSection').show();
            } else {
                $('#userDropdownSection').hide();
                $('#teamDropdownSection').hide();
            }
        }

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$applicationReminderInformationForm = _modalManager.getModal().find('form[name=ApplicationReminderInformationsForm]');
            _$applicationReminderInformationForm.validate();

            // Initialize show/hide state for dropdowns
            toggleDropdowns();

            // On radio button change
            modal.find('input[name="isSingle"]').change(function() {
                toggleDropdowns();
            });
        };

		          $('#OpenTblTeamLookupTableButton').click(function () {

            var applicationReminder = _$applicationReminderInformationForm.serializeFormToObject();

            _ApplicationRemindertblTeamLookupTableModal.open({ id: applicationReminder.tblTeamId, displayName: applicationReminder.tblTeamTeamName }, function (data) {
                _$applicationReminderInformationForm.find('input[name=tblTeamTeamName]').val(data.displayName); 
                _$applicationReminderInformationForm.find('input[name=tblTeamId]').val(data.id); 
            });
        });
		
		$('#ClearTblTeamTeamNameButton').click(function () {
                _$applicationReminderInformationForm.find('input[name=tblTeamTeamName]').val(''); 
                _$applicationReminderInformationForm.find('input[name=tblTeamId]').val(''); 
        });
		


        this.save = function () {
            if (!_$applicationReminderInformationForm.valid()) {
                return;
            }

            var isSingle = $('input[name="isSingle"]:checked').val();

            // Validate based on selection type
            if (isSingle === '0') {
                // Team is selected - validate team dropdown
                if (!$('#tblTeamId').val() || $('#tblTeamId').val() === '') {
                    abp.message.error(app.localize('{0}IsRequired', app.localize('TblTeam')));
                    return;
                }
            } else if (isSingle === '1') {
                // Individual is selected - validate user dropdown
                var userDropdown = document.getElementById('userId');
                var userDropdownObj = userDropdown ? ej.base.getComponent(userDropdown, 'dropdowntree') : null;
                if (!userDropdownObj || !userDropdownObj.value || userDropdownObj.value.length === 0) {
                    abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                    return;
                }
            }

            var applicationReminder = _$applicationReminderInformationForm.serializeFormToObject();

            // Extract userId from the ejs-dropdowntree (format: "departmentId-userId")
            if (isSingle === '1') {
                var userDropdown = document.getElementById('userId');
                var userDropdownObj = userDropdown ? ej.base.getComponent(userDropdown, 'dropdowntree') : null;
                if (userDropdownObj && userDropdownObj.value && userDropdownObj.value.length > 0) {
                    var selectedValue = userDropdownObj.value[0];
                    if (selectedValue && selectedValue.indexOf('-') > -1) {
                        applicationReminder.userId = selectedValue.split('-')[1];
                    } else {
                        applicationReminder.userId = selectedValue;
                    }
                }
                // Clear team when individual is selected
                applicationReminder.tblTeamId = null;
            } else {
                // Clear user when team is selected
                applicationReminder.userId = null;
            }

			 _modalManager.setBusy(true);
			 _applicationRemindersService.createOrEdit(
				applicationReminder
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditApplicationReminderModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);