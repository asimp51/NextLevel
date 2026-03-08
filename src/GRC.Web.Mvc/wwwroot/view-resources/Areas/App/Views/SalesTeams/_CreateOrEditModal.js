(function ($) {
    app.modals.CreateOrEditSalesTeamModal = function () {

        var _salesTeamsService = abp.services.app.salesTeams;

        var _modalManager;
        var _$salesTeamInformationForm = null;
        var _memberAreaData = {}; // userId → areaNames
        var _allAreaData = []; // full area list with countryId for filtering

        var _this = this;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();

            // Parse member area data from hidden field
            try {
                var rawData = modal.find('#MemberAreaDataJson').val();
                if (rawData) {
                    var parsed = JSON.parse(rawData);
                    if (Array.isArray(parsed)) {
                        parsed.forEach(function (item) {
                            _memberAreaData[item.id.toString()] = item.areaNames || '';
                        });
                    }
                }
            } catch (e) { }

            // Initialize select2 for dropdowns
            modal.find('#memberUserIds').select2({
                placeholder: app.localize('AddMembers'),
                allowClear: true,
                width: 'resolve',
                multiple: true,
                templateResult: function (state) {
                    if (!state.id) return state.text;
                    var areas = _memberAreaData[state.id] || '';
                    var $item = $('<span class="d-flex align-items-center">' +
                        '<img src="' + abp.appPath + 'Profile/GetProfilePictureByUser?userId=' + state.id + '" ' +
                        'style="width:28px;height:28px;border-radius:50%;object-fit:cover;margin-right:8px;" ' +
                        'onerror="this.src=\'' + abp.appPath + 'Common/Images/default-profile-picture.png\'" />' +
                        '<div><div>' + state.text + '</div>' +
                        (areas ? '<small class="text-muted"><i class="fas fa-map-marker-alt mr-1"></i>' + areas + '</small>' : '') +
                        '</div></span>');
                    return $item;
                },
                templateSelection: function (state) {
                    if (!state.id) return state.text;
                    return state.text;
                }
            });

            // Render member cards on selection change
            modal.find('#memberUserIds').on('change', function () {
                renderMemberCards(modal);
            });

            // Parse area data for country filtering
            try {
                var rawAreaData = modal.find('#SalesAreaDataJson').val();
                if (rawAreaData) {
                    _allAreaData = JSON.parse(rawAreaData);
                }
            } catch (e) { }

            modal.find('#salesAreaId').select2({
                placeholder: app.localize('SelectASalesArea'),
                allowClear: true,
                width: 'resolve',
                multiple: true
            });

            // Country filter change handler
            modal.find('#countryFilter').on('change', function () {
                var selectedCountryId = $(this).val();
                var $areaSelect = modal.find('#salesAreaId');
                var currentSelectedAreas = $areaSelect.val() || [];

                // Clear and rebuild area options
                $areaSelect.empty();

                var filteredAreas = _allAreaData;
                if (selectedCountryId) {
                    filteredAreas = _allAreaData.filter(function (a) {
                        return a.countryId && a.countryId.toString() === selectedCountryId;
                    });
                }

                filteredAreas.forEach(function (area) {
                    var option = new Option(area.displayName, area.id.toString(), false, currentSelectedAreas.indexOf(area.id.toString()) > -1);
                    $areaSelect.append(option);
                });

                $areaSelect.trigger('change');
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

            // Initialize visibility based on isTeam mode (set by button click / edit record)
            toggleTeamMode(modal);

            // Save button
            modal.find('#SaveSalesTeamsButton').off('click').on('click', function () {
                _this.save();
            });
        };

        function renderMemberCards(modal) {
            var $container = modal.find('#memberCardsContainer');
            $container.empty();
            var selectedIds = modal.find('#memberUserIds').val() || [];

            if (selectedIds.length === 0) {
                modal.find('#memberCardsSection').hide();
                return;
            }

            modal.find('#memberCardsSection').show();

            selectedIds.forEach(function (userId) {
                var $option = modal.find('#memberUserIds option[value="' + userId + '"]');
                var name = $option.text() || '';
                var areas = _memberAreaData[userId] || '';

                var html =
                    '<div class="d-flex align-items-center p-2 mb-2" style="background:#f8f9fa; border-radius:8px; border:1px solid #e9ecef;">' +
                    '<img src="' + abp.appPath + 'Profile/GetProfilePictureByUser?userId=' + userId + '" ' +
                    'style="width:36px;height:36px;border-radius:50%;object-fit:cover;margin-right:10px;border:2px solid #341F97;" ' +
                    'onerror="this.src=\'' + abp.appPath + 'Common/Images/default-profile-picture.png\'" />' +
                    '<div style="flex:1;min-width:0;">' +
                    '<div style="font-weight:600;font-size:13px;color:#333;">' + $('<span/>').text(name).html() + '</div>' +
                    (areas ? '<div style="font-size:11px;color:#6c757d;"><i class="fas fa-map-marker-alt mr-1" style="color:#341F97;"></i>' + $('<span/>').text(areas).html() + '</div>' : '<div style="font-size:11px;color:#adb5bd;"><i class="fas fa-map-marker-alt mr-1"></i>' + app.localize('NoAreaAssigned') + '</div>') +
                    '</div>' +
                    '<button type="button" class="btn btn-sm btn-link text-danger remove-member-btn p-0 ml-2" data-user-id="' + userId + '" title="' + app.localize('Remove') + '">' +
                    '<i class="fas fa-times"></i></button>' +
                    '</div>';

                $container.append(html);
            });

            // Remove member button handler
            $container.find('.remove-member-btn').off('click').on('click', function () {
                var removeId = $(this).data('user-id').toString();
                var currentIds = modal.find('#memberUserIds').val() || [];
                var newIds = currentIds.filter(function (id) { return id !== removeId; });
                modal.find('#memberUserIds').val(newIds).trigger('change');
            });
        }

        function toggleTeamMode(modal) {
            var isTeam = modal.find('#IsTeamMode').val() === 'true';

            if (isTeam) {
                modal.find('#nameFieldSection').show();
                modal.find('#teamMembersSection').show();
                modal.find('#individualSection').hide();
                modal.find('#salesAreaSection').hide();
                modal.find('#countryFilterSection').hide();
                renderMemberCards(modal);
            } else {
                modal.find('#nameFieldSection').hide();
                modal.find('#teamMembersSection').hide();
                modal.find('#memberCardsSection').hide();
                modal.find('#individualSection').show();
                modal.find('#salesAreaSection').show();
                modal.find('#countryFilterSection').show();
            }
        }

        this.save = function () {
            if (!_$salesTeamInformationForm.valid()) {
                return;
            }

            var modal = _modalManager.getModal();
            var salesTeam = _$salesTeamInformationForm.serializeFormToObject();

            // Set isTeam from hidden mode field
            salesTeam.isTeam = modal.find('#IsTeamMode').val() === 'true';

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
