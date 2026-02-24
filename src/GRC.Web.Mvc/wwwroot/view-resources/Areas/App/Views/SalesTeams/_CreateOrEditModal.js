(function ($) {
    app.modals.CreateOrEditSalesTeamModal = function () {

        var _salesTeamsService = abp.services.app.salesTeams;

        var _modalManager;
        var _$salesTeamInformationForm = null;

        var _this = this;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();

            // Initialize select2 for dropdowns (managerId is now a Syncfusion DropDownTree, handled in cshtml)
            modal.find('#memberUserIds').select2({
                placeholder: app.localize('AddMembers'),
                allowClear: true,
                width: 'resolve',
                multiple: true,
                templateResult: function (state) {
                    if (!state.id) return state.text;
                    var $item = $('<span class="d-flex align-items-center">' +
                        '<img src="' + abp.appPath + 'Profile/GetProfilePictureByUser?userId=' + state.id + '" ' +
                        'style="width:28px;height:28px;border-radius:50%;object-fit:cover;margin-right:8px;" ' +
                        'onerror="this.src=\'' + abp.appPath + 'Common/Images/default-profile-picture.png\'" />' +
                        '<span>' + state.text + '</span></span>');
                    return $item;
                },
                templateSelection: function (state) {
                    if (!state.id) return state.text;
                    var $item = $('<span class="d-flex align-items-center">' +
                        '<img src="' + abp.appPath + 'Profile/GetProfilePictureByUser?userId=' + state.id + '" ' +
                        'style="width:20px;height:20px;border-radius:50%;object-fit:cover;margin-right:5px;" ' +
                        'onerror="this.src=\'' + abp.appPath + 'Common/Images/default-profile-picture.png\'" />' +
                        '<span>' + state.text + '</span></span>');
                    return $item;
                }
            });
            modal.find('#salesAreaId').select2({
                placeholder: app.localize('SelectASalesArea'),
                allowClear: true,
                width: 'resolve',
                multiple: true
            });

            // Pre-select members in edit mode
            var selectedMemberIdsJson = modal.find('#SelectedMemberIdsJson').val();
            if (selectedMemberIdsJson) {
                try {
                    var selectedIds = JSON.parse(selectedMemberIdsJson);
                    if (selectedIds && selectedIds.length > 0) {
                        var strIds = selectedIds.map(function(id) { return id.toString(); });
                        modal.find('#memberUserIds').val(strIds).trigger('change');
                    }
                } catch (e) { }
            }

            // Pre-select areas from Description field (comma-separated IDs)
            var descriptionVal = modal.find('#SalesTeam_Description').val();
            if (descriptionVal) {
                var areaIds = descriptionVal.split(',').filter(function(v) { return v.trim() !== ''; });
                if (areaIds.length > 0) {
                    modal.find('#salesAreaId').val(areaIds).trigger('change');
                }
            }

            _$salesTeamInformationForm = modal.find('form[name=SalesTeamInformationsForm]');
            _$salesTeamInformationForm.validate();

            // Radio button toggle logic
            modal.find('input[name=isTeam]').off('change').on('change', function () {
                toggleTeamMode(modal);
            });

            // Initialize visibility based on current state
            toggleTeamMode(modal);

            // Save button
            modal.find('#SaveSalesTeamsButton').off('click').on('click', function () {
                _this.save();
            });
        };

        function toggleTeamMode(modal) {
            var isTeam = modal.find('#radioTeam').is(':checked');

            if (isTeam) {
                modal.find('#nameFieldSection').show();
                modal.find('#nameLabel').text(app.localize('TeamsName'));
                modal.find('#teamMembersSection').show();
                modal.find('#individualSection').hide();
            } else {
                modal.find('#nameFieldSection').hide();
                modal.find('#teamMembersSection').hide();
                modal.find('#individualSection').show();
            }
        }

        this.save = function () {
            if (!_$salesTeamInformationForm.valid()) {
                return;
            }

            var modal = _modalManager.getModal();
            var salesTeam = _$salesTeamInformationForm.serializeFormToObject();

            // Set isTeam from radio
            salesTeam.isTeam = modal.find('#radioTeam').is(':checked');

            // Get managerId from DropDownTree
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('managerId'), 'dropdowntree');
            if (dropDownTreeInstance && dropDownTreeInstance.value && dropDownTreeInstance.value.length > 0) {
                var selectedItem = managerData.find(function(item) { return item.id == dropDownTreeInstance.value[0]; });
                if (selectedItem && selectedItem.userId) {
                    salesTeam.managerId = selectedItem.userId;
                }
                // For Individual mode, auto-set name from selected user's display text
                if (!salesTeam.isTeam && selectedItem) {
                    salesTeam.name = selectedItem.fullname || '';
                }
            }

            // Collect member IDs from multi-select
            var selectedMemberIds = modal.find('#memberUserIds').val();
            salesTeam.memberUserIds = selectedMemberIds ? selectedMemberIds.map(function(id) { return parseInt(id); }) : [];

            // Collect selected area IDs and store as comma-separated in description
            var selectedAreaIds = modal.find('#salesAreaId').val();
            salesTeam.description = selectedAreaIds ? selectedAreaIds.join(',') : '';

            // Set salesAreaId to first selected area for backward compatibility
            salesTeam.salesAreaId = (selectedAreaIds && selectedAreaIds.length > 0) ? parseInt(selectedAreaIds[0]) : null;

            _modalManager.setBusy(true);
            _salesTeamsService.createOrEdit(
                salesTeam
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditSalesTeamModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };

    };
})(jQuery);
