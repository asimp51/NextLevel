(function () {
    $(function () {

        var _salesWeeklyPlansService = abp.services.app.salesWeeklyPlans;
        var _salesVisitsService = abp.services.app.salesVisits;

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesWeeklyPlans.Create'),
            edit: abp.auth.hasPermission('Pages.SalesWeeklyPlans.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesWeeklyPlans.Delete')
        };

        // ── State ──
        var allDayNames = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];
        var currentWeekStart = getMonday(new Date());
        var currentWeekEnd = (function () { var d = new Date(getMonday(new Date())); d.setDate(d.getDate() + 6); return d; })();
        var companySortable = null;
        var daySortables = [];
        var _isCascading = false;
        var currentPlanId = null;
        var currentPlanStartDate = null;
        var planItemsCache = {};  // keyed by 'YYYY-MM-DD', value = array of card objects
        var _hasPendingChanges = false;

        // ── SalesVisit Modal (for logging visits from calendar) ──
        var _createOrEditVisitModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesVisits/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisits/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesVisitModal'
        });
        var _pendingPlanItemId = null;
        var _pendingVisitCard = null;
        var _selectedExecutionDay = null;

        // ── Plan Date Range (start/end) ──
        var planRangeStart = new Date(currentWeekStart);
        var planRangeEnd = (function () { var d = new Date(currentWeekStart); d.setDate(d.getDate() + 6); return d; })();

        var weekStartPicker = flatpickr('#weekStartDatePicker', {
            mode: 'range',
            dateFormat: 'Y-m-d',
            defaultDate: [planRangeStart, planRangeEnd],
            locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default',
            onChange: function (selectedDates) {
                if (selectedDates.length === 2) {
                    saveGridToCache();
                    planRangeStart = new Date(selectedDates[0]);
                    planRangeStart.setHours(0, 0, 0, 0);
                    planRangeEnd = new Date(selectedDates[1]);
                    planRangeEnd.setHours(0, 0, 0, 0);
                    currentWeekStart = new Date(planRangeStart);
                    currentWeekEnd = new Date(currentWeekStart);
                    currentWeekEnd.setDate(currentWeekEnd.getDate() + 6);
                    updateWeekLabel();
                    renderWeeklyGrid(getItemsFromCacheForWeek(currentWeekStart));
                }
            }
        });

        // ══════════════════════════════════════════
        // FILTER LAYOUT ENGINE
        // ══════════════════════════════════════════

        // Move template elements into filter columns based on mode
        function arrangeFilters(mode) {
            var $col1 = $('#filterCol1');
            var $col2 = $('#filterCol2');
            var $col3 = $('#filterCol3');

            // Return all templates back to hidden container
            $('#filterTemplates').append($('#tpl_filterSalesPerson'));
            $('#filterTemplates').append($('#tpl_filterSalesTeam'));
            $('#filterTemplates').append($('#tpl_filterSalesAreas'));
            $('#filterTemplates').append($('#tpl_filterBusinessSectors'));
            $('#filterTemplates').append($('#tpl_userTeamPicker'));

            // Destroy select2 before moving DOM
            destroySelect2s();

            $col1.empty();
            $col2.empty();
            $col3.empty();

            switch (mode) {
                case 'person':
                    // [User] → [Areas multi] → [Sectors multi]
                    $col1.append($('#tpl_filterSalesPerson'));
                    $col2.append($('#tpl_filterSalesAreas'));
                    $col3.append($('#tpl_filterBusinessSectors'));
                    break;
                case 'team':
                    // [Team] → [Areas multi] → [Sectors multi]
                    $col1.append($('#tpl_filterSalesTeam'));
                    $col2.append($('#tpl_filterSalesAreas'));
                    $col3.append($('#tpl_filterBusinessSectors'));
                    break;
                case 'area':
                    // [Areas multi] → [Sectors multi] → [User/Team picker]
                    $col1.append($('#tpl_filterSalesAreas'));
                    $col2.append($('#tpl_filterBusinessSectors'));
                    $col3.append($('#tpl_userTeamPicker'));
                    break;
                case 'sector':
                    // [Sectors multi] → [Areas multi] → [User/Team picker]
                    $col1.append($('#tpl_filterBusinessSectors'));
                    $col2.append($('#tpl_filterSalesAreas'));
                    $col3.append($('#tpl_userTeamPicker'));
                    break;
            }

            // Re-init select2
            initSelect2s();
        }

        function destroySelect2s() {
            try { $('#filterSalesPerson').select2('destroy'); } catch (e) { }
            try { $('#filterSalesTeam').select2('destroy'); } catch (e) { }
            try { $('#filterSalesAreas').select2('destroy'); } catch (e) { }
            try { $('#filterBusinessSectors').select2('destroy'); } catch (e) { }
            try { $('#subFilterUser').select2('destroy'); } catch (e) { }
            try { $('#subFilterTeam').select2('destroy'); } catch (e) { }
        }

        // ── Select2 Profile Picture Templates ──
        function formatUserWithPhoto(option) {
            if (!option.id) return option.text;
            var userId = $(option.element).data('user-id');
            if (!userId) {
                return $('<span><i class="fas fa-user-circle mr-2" style="font-size:24px;color:#adb5bd;vertical-align:middle;"></i>' + option.text + '</span>');
            }
            var imgUrl = abp.appPath + 'Profile/GetProfilePictureByUser?userId=' + userId;
            return $('<span><img src="' + imgUrl + '" style="width:28px;height:28px;border-radius:50%;object-fit:cover;margin-right:8px;vertical-align:middle;" onerror="this.style.display=\'none\';this.nextElementSibling.style.display=\'inline\'" /><i class="fas fa-user-circle" style="font-size:24px;color:#adb5bd;vertical-align:middle;margin-right:8px;display:none;"></i>' + option.text + '</span>');
        }

        function formatUserSelection(option) {
            if (!option.id) return option.text;
            var userId = $(option.element).data('user-id');
            if (!userId) {
                return $('<span><i class="fas fa-user-circle mr-1" style="color:#adb5bd;"></i>' + option.text + '</span>');
            }
            var imgUrl = abp.appPath + 'Profile/GetProfilePictureByUser?userId=' + userId;
            return $('<span><img src="' + imgUrl + '" style="width:22px;height:22px;border-radius:50%;object-fit:cover;margin-right:6px;vertical-align:middle;" onerror="this.style.display=\'none\'" />' + option.text + '</span>');
        }

        function initSelect2s() {
            if ($('#filterSalesPerson').closest('#filterCol1, #filterCol2, #filterCol3').length) {
                $('#filterSalesPerson').select2({
                    placeholder: app.localize('SelectSalesPerson'),
                    allowClear: true,
                    templateResult: formatUserWithPhoto,
                    templateSelection: formatUserSelection
                });
            }
            if ($('#filterSalesTeam').closest('#filterCol1, #filterCol2, #filterCol3').length) {
                $('#filterSalesTeam').select2({ placeholder: app.localize('SelectSalesTeam'), allowClear: true });
            }
            if ($('#filterSalesAreas').closest('#filterCol1, #filterCol2, #filterCol3').length) {
                $('#filterSalesAreas').select2({ placeholder: app.localize('SelectSalesAreas') });
            }
            if ($('#filterBusinessSectors').closest('#filterCol1, #filterCol2, #filterCol3').length) {
                $('#filterBusinessSectors').select2({ placeholder: app.localize('SelectBusinessSectors') });
            }
            if ($('#subFilterUser').closest('#filterCol1, #filterCol2, #filterCol3').length) {
                $('#subFilterUser').select2({
                    placeholder: app.localize('SelectSalesPerson'),
                    allowClear: true,
                    templateResult: formatUserWithPhoto,
                    templateSelection: formatUserSelection
                });
            }
            if ($('#subFilterTeam').closest('#filterCol1, #filterCol2, #filterCol3').length) {
                $('#subFilterTeam').select2({ placeholder: app.localize('SelectSalesTeam'), allowClear: true });
            }
        }

        // Clear validation on plan name input
        $('#planName').on('input', function () {
            $(this).removeClass('is-invalid');
        });

        // ══════════════════════════════════════════
        // COUNT BADGES & SELECT ALL
        // ══════════════════════════════════════════
        function updateCountBadges() {
            var areaCount = ($('#filterSalesAreas').val() || []).length;
            var sectorCount = ($('#filterBusinessSectors').val() || []).length;

            if (areaCount > 0) {
                $('#areasCountBadge').text(areaCount).show();
            } else {
                $('#areasCountBadge').hide();
            }

            if (sectorCount > 0) {
                $('#sectorsCountBadge').text(sectorCount).show();
            } else {
                $('#sectorsCountBadge').hide();
            }
        }

        function updateSelectAllLabels() {
            var $areas = $('#filterSalesAreas');
            var $sectors = $('#filterBusinessSectors');

            var allAreasSelected = $areas.find('option').length > 0 && ($areas.val() || []).length === $areas.find('option').length;
            $('#selectAllAreas').text(allAreasSelected ? app.localize('DeselectAll') : app.localize('SelectAll'));

            var allSectorsSelected = $sectors.find('option').length > 0 && ($sectors.val() || []).length === $sectors.find('option').length;
            $('#selectAllSectors').text(allSectorsSelected ? app.localize('DeselectAll') : app.localize('SelectAll'));
        }

        $(document).on('click', '#selectAllAreas', function () {
            var $dd = $('#filterSalesAreas');
            var allSelected = ($dd.val() || []).length === $dd.find('option').length;
            if (allSelected) {
                $dd.val(null).trigger('change');
            } else {
                var allVals = $dd.find('option').map(function () { return $(this).val(); }).get();
                $dd.val(allVals).trigger('change');
            }
        });

        $(document).on('click', '#selectAllSectors', function () {
            var $dd = $('#filterBusinessSectors');
            var allSelected = ($dd.val() || []).length === $dd.find('option').length;
            if (allSelected) {
                $dd.val(null).trigger('change');
            } else {
                var allVals = $dd.find('option').map(function () { return $(this).val(); }).get();
                $dd.val(allVals).trigger('change');
            }
        });

        // Update badges on any change
        $(document).on('change', '#filterSalesAreas, #filterBusinessSectors', function () {
            updateCountBadges();
            updateSelectAllLabels();
        });

        // ══════════════════════════════════════════
        // RADIO BUTTON TOGGLE
        // ══════════════════════════════════════════
        $('input[name="planByRadio"]').on('change', function () {
            var mode = $(this).val();

            // Reset all values
            _isCascading = true;
            try {
                $('#filterSalesPerson').val('').trigger('change');
                $('#filterSalesTeam').val('').trigger('change');
                $('#filterSalesAreas').val(null).trigger('change');
                $('#filterBusinessSectors').val(null).trigger('change');
                $('#subFilterUser').val('').trigger('change');
                $('#subFilterTeam').val('').trigger('change');
            } catch (e) { }
            _isCascading = false;

            arrangeFilters(mode);
            clearCompanyCards();
            hideTeamMembers();
            updateCountBadges();
            updateSelectAllLabels();
        });

        // Sub-radio: User vs Team picker in Area/Sector modes
        $(document).on('change', 'input[name="subUserTeamRadio"]', function () {
            var pick = $(this).val();
            if (pick === 'user') {
                $('#subUserDropdownWrap').show();
                $('#subTeamDropdownWrap').hide();
                $('#subFilterTeam').val('').trigger('change');
            } else {
                $('#subUserDropdownWrap').hide();
                $('#subTeamDropdownWrap').show();
                $('#subFilterUser').val('').trigger('change');
            }
        });

        // Sub-picker team/user changed in area/sector mode → reload companies
        $(document).on('change', '#subFilterTeam', function () {
            if (_isCascading) return;
            var mode = $('input[name="planByRadio"]:checked').val();
            if (mode === 'area' || mode === 'sector') {
                var teamId = $(this).val() ? parseInt($(this).val()) : null;
                if (teamId) {
                    loadTeamMembers(teamId);
                } else {
                    hideTeamMembers();
                }
                loadCompanyCards(false);
            }
        });

        $(document).on('change', '#subFilterUser', function () {
            if (_isCascading) return;
            var mode = $('input[name="planByRadio"]:checked').val();
            if (mode === 'area' || mode === 'sector') {
                loadCompanyCards(false);
            }
        });

        // ══════════════════════════════════════════
        // CASCADING FILTER HANDLERS
        // ══════════════════════════════════════════

        // Person selected → pre-select areas + sectors
        $(document).on('change', '#filterSalesPerson', function () {
            if (_isCascading) return;
            var personId = $(this).val();
            if (!personId) {
                _isCascading = true;
                $('#filterSalesAreas').val(null).trigger('change');
                $('#filterBusinessSectors').val(null).trigger('change');
                _isCascading = false;
                clearCompanyCards();
                return;
            }
            _salesWeeklyPlansService.getAreasBySalesTeam(parseInt(personId)).done(function (areas) {
                var areaIds = areas.map(function (a) { return a.id.toString(); });
                _isCascading = true;
                $('#filterSalesAreas').val(areaIds).trigger('change');
                _isCascading = false;
                loadCompanyCards();
            });
        });

        // Team selected → pre-select areas + sectors + show team members
        $(document).on('change', '#filterSalesTeam', function () {
            if (_isCascading) return;
            var teamId = $(this).val();
            if (!teamId) {
                _isCascading = true;
                $('#filterSalesAreas').val(null).trigger('change');
                $('#filterBusinessSectors').val(null).trigger('change');
                _isCascading = false;
                clearCompanyCards();
                hideTeamMembers();
                return;
            }
            _salesWeeklyPlansService.getAreasBySalesTeam(parseInt(teamId)).done(function (areas) {
                var areaIds = areas.map(function (a) { return a.id.toString(); });
                _isCascading = true;
                $('#filterSalesAreas').val(areaIds).trigger('change');
                _isCascading = false;
                loadCompanyCards();
            });
            loadTeamMembers(parseInt(teamId));
        });

        // Areas changed → reload companies + filter user/team pickers in area/sector mode
        $(document).on('change', '#filterSalesAreas', function () {
            if (_isCascading) return;
            var mode = $('input[name="planByRadio"]:checked').val();
            var selectedAreas = $('#filterSalesAreas').val();

            if (!selectedAreas || selectedAreas.length === 0) {
                if (mode === 'area') {
                    _isCascading = true;
                    $('#filterBusinessSectors').val(null).trigger('change');
                    _isCascading = false;
                    clearCompanyCards();
                    repopulateSubPickers(salesPersonsData, salesTeamsData);
                    return;
                }
                if (mode === 'person' || mode === 'team') {
                    // All areas removed → reload with no area restriction (show all team companies)
                    loadCompanyCards();
                    return;
                }
            }

            loadCompanyCards();
            if (mode === 'area' || mode === 'sector') {
                filterSubPickersByAreas();
            }
        });

        // Sectors changed → populate areas from those sectors, then reload companies
        $(document).on('change', '#filterBusinessSectors', function () {
            if (_isCascading) return;
            var mode = $('input[name="planByRadio"]:checked').val();
            var selectedSectors = $('#filterBusinessSectors').val();

            if (mode === 'sector') {
                if (selectedSectors && selectedSectors.length > 0) {
                    // Load companies by sector, then auto-populate areas for display
                    loadCompanyCards(false);
                    var sectorIds = selectedSectors.map(function (id) { return parseInt(id); });
                    _salesWeeklyPlansService.getAreasBySectors(sectorIds).done(function (areas) {
                        var areaIds = areas.map(function (a) { return a.id.toString(); });
                        _isCascading = true;
                        $('#filterSalesAreas').val(areaIds).trigger('change');
                        _isCascading = false;
                        filterSubPickersByAreas();
                    });
                } else {
                    // Cleared all sectors → clear areas too
                    _isCascading = true;
                    $('#filterSalesAreas').val(null).trigger('change');
                    _isCascading = false;
                    clearCompanyCards();
                    repopulateSubPickers(salesPersonsData, salesTeamsData);
                    hideTeamMembers();
                }
            } else {
                // In person/team/area modes, just reload companies
                loadCompanyCards(false);
            }
        });

        // ══════════════════════════════════════════
        // TEAM MEMBERS DISPLAY
        // ══════════════════════════════════════════
        function loadTeamMembers(teamId) {
            if (!teamId) { hideTeamMembers(); return; }
            _salesWeeklyPlansService.getTeamMembers(teamId).done(function (members) {
                var $container = $('#teamMembersDisplay');
                $container.empty();
                if (!members || members.length === 0) {
                    $container.append('<div class="text-muted p-2" style="font-size:13px;"><i class="fas fa-info-circle mr-1"></i>' + app.localize('NoTeamMembersFound') + '</div>');
                    $('#teamMembersContainer').slideDown(200);
                    return;
                }
                members.forEach(function (m) {
                    var imgUrl = abp.appPath + 'Profile/GetProfilePictureByUser?userId=' + m.id;
                    var card = '<div class="d-flex align-items-center mr-3 mb-2 p-2" style="background:#f8f9fa;border-radius:8px;min-width:160px;">' +
                        '<img src="' + imgUrl + '" style="width:36px;height:36px;border-radius:50%;object-fit:cover;margin-right:10px;border:2px solid #e0e0e0;" onerror="this.outerHTML=\'<i class=\\\'fas fa-user-circle\\\' style=\\\'font-size:36px;color:#adb5bd;margin-right:10px;\\\'></i>\'" />' +
                        '<span style="font-size:13px;font-weight:500;">' + m.displayName + '</span>' +
                        '</div>';
                    $container.append(card);
                });
                $('#teamMembersContainer').slideDown(200);
            }).fail(function () {
                var $container = $('#teamMembersDisplay');
                $container.empty();
                $container.append('<div class="text-muted p-2" style="font-size:13px;"><i class="fas fa-exclamation-circle mr-1 text-warning"></i>' + app.localize('ErrorLoadingTeamMembers') + '</div>');
                $('#teamMembersContainer').slideDown(200);
            });
        }

        function hideTeamMembers() {
            $('#teamMembersContainer').slideUp(200);
            $('#teamMembersDisplay').empty();
        }

        // ══════════════════════════════════════════
        // FILTER USER/TEAM SUB-PICKERS BY AREAS
        // ══════════════════════════════════════════
        function filterSubPickersByAreas() {
            var selectedAreas = $('#filterSalesAreas').val();
            if (!selectedAreas || selectedAreas.length === 0) {
                // Reset sub-pickers to show all
                repopulateSubPickers(salesPersonsData, salesTeamsData);
                hideTeamMembers();
                return;
            }

            var areaIds = selectedAreas.map(function (id) { return parseInt(id); });
            _salesWeeklyPlansService.getSalesTeamsByAreas(areaIds).done(function (teams) {
                var persons = [];
                var teamsList = [];
                $.each(teams, function (i, t) {
                    if (t.isTeam) {
                        teamsList.push(t);
                    } else {
                        persons.push(t);
                    }
                });
                repopulateSubPickers(persons, teamsList);
                var currentMode = $('input[name="planByRadio"]:checked').val();
                if (currentMode === 'team') {
                    renderFilteredMemberCards(teams);
                }
            });
        }

        function repopulateSubPickers(persons, teams) {
            // Repopulate sub user dropdown
            var $userDD = $('#subFilterUser');
            var currentUserVal = $userDD.val();
            $userDD.find('option:not(:first)').remove();
            $.each(persons, function (i, p) {
                $userDD.append('<option value="' + p.id + '" data-user-id="' + (p.userId || '') + '">' + escapeHtml(p.displayName) + '</option>');
            });
            // Restore selection if still valid
            if (currentUserVal && $userDD.find('option[value="' + currentUserVal + '"]').length) {
                $userDD.val(currentUserVal);
            } else {
                $userDD.val('');
            }
            $userDD.trigger('change.select2');

            // Repopulate sub team dropdown
            var $teamDD = $('#subFilterTeam');
            var currentTeamVal = $teamDD.val();
            $teamDD.find('option:not(:first)').remove();
            $.each(teams, function (i, t) {
                $teamDD.append('<option value="' + t.id + '">' + escapeHtml(t.displayName) + '</option>');
            });
            if (currentTeamVal && $teamDD.find('option[value="' + currentTeamVal + '"]').length) {
                $teamDD.val(currentTeamVal);
            } else {
                $teamDD.val('');
            }
            $teamDD.trigger('change.select2');

            // Also repopulate the person dropdown (for person mode cascading from area)
            var $personDD = $('#filterSalesPerson');
            var currentPersonVal = $personDD.val();
            $personDD.find('option:not(:first)').remove();
            $.each(persons, function (i, p) {
                $personDD.append('<option value="' + p.id + '" data-user-id="' + (p.userId || '') + '">' + escapeHtml(p.displayName) + '</option>');
            });
            if (currentPersonVal && $personDD.find('option[value="' + currentPersonVal + '"]').length) {
                $personDD.val(currentPersonVal);
            } else {
                $personDD.val('');
            }
            $personDD.trigger('change.select2');

            // Also repopulate the team dropdown (for team mode)
            var $filterTeamDD = $('#filterSalesTeam');
            var currentFilterTeamVal = $filterTeamDD.val();
            $filterTeamDD.find('option:not(:first)').remove();
            $.each(teams, function (i, t) {
                $filterTeamDD.append('<option value="' + t.id + '">' + escapeHtml(t.displayName) + '</option>');
            });
            if (currentFilterTeamVal && $filterTeamDD.find('option[value="' + currentFilterTeamVal + '"]').length) {
                $filterTeamDD.val(currentFilterTeamVal);
            } else {
                $filterTeamDD.val('');
            }
            $filterTeamDD.trigger('change.select2');
        }

        function renderFilteredMemberCards(teams) {
            var $container = $('#teamMembersDisplay');
            $container.empty();

            if (!teams || teams.length === 0) {
                hideTeamMembers();
                return;
            }

            teams.forEach(function (t) {
                var imgHtml = '';
                if (t.userId) {
                    imgHtml = '<img src="' + abp.appPath + 'Profile/GetProfilePictureByUser?userId=' + t.userId + '" ' +
                        'style="width:36px;height:36px;border-radius:50%;object-fit:cover;margin-right:10px;border:2px solid ' + (t.isTeam ? '#17a2b8' : '#341F97') + ';" ' +
                        'onerror="this.outerHTML=\'<i class=\\\'fas fa-user-circle\\\' style=\\\'font-size:36px;color:#adb5bd;margin-right:10px;\\\'></i>\'" />';
                } else {
                    imgHtml = '<i class="fas ' + (t.isTeam ? 'fa-users' : 'fa-user-circle') + '" style="font-size:36px;color:' + (t.isTeam ? '#17a2b8' : '#adb5bd') + ';margin-right:10px;"></i>';
                }

                var badge = t.isTeam
                    ? '<span class="badge1 badge-info" style="font-size:9px;padding:1px 5px;margin-left:4px;">' + app.localize('Team') + '</span>'
                    : '';

                var card = '<div class="d-flex align-items-center mr-3 mb-2 p-2" style="background:#f8f9fa;border-radius:8px;min-width:200px;border:1px solid #e9ecef;">' +
                    imgHtml +
                    '<div style="flex:1;min-width:0;">' +
                    '<div style="font-weight:600;font-size:13px;color:#333;">' + escapeHtml(t.displayName) + badge + '</div>' +
                    (t.areaNames ? '<div style="font-size:11px;color:#6c757d;"><i class="fas fa-map-marker-alt mr-1" style="color:#341F97;"></i>' + escapeHtml(t.areaNames) + '</div>' : '') +
                    '</div></div>';
                $container.append(card);
            });

            $('#teamMembersContainer').slideDown(200);
        }

        // ══════════════════════════════════════════
        // COMPANY CARDS LOADING
        // ══════════════════════════════════════════
        function loadCompanyCards(autoPopulateSectors) {
            if (autoPopulateSectors === undefined) autoPopulateSectors = true;
            var mode = $('input[name="planByRadio"]:checked').val();
            var salesTeamId = null;
            var areaIds = [];
            var sectorIds = [];

            // Get user/team ID based on mode
            if (mode === 'person') {
                salesTeamId = $('#filterSalesPerson').val() ? parseInt($('#filterSalesPerson').val()) : null;
            } else if (mode === 'team') {
                salesTeamId = $('#filterSalesTeam').val() ? parseInt($('#filterSalesTeam').val()) : null;
            } else if (mode === 'area' || mode === 'sector') {
                // In area/sector mode, check the sub-picker (optional narrowing by user/team)
                var subPick = $('input[name="subUserTeamRadio"]:checked').val();
                if (subPick === 'team') {
                    salesTeamId = $('#subFilterTeam').val() ? parseInt($('#subFilterTeam').val()) : null;
                } else if (subPick === 'user') {
                    salesTeamId = $('#subFilterUser').val() ? parseInt($('#subFilterUser').val()) : null;
                }
            }

            // In person/team mode, must have a person/team selected
            if ((mode === 'person' || mode === 'team') && !salesTeamId) {
                clearCompanyCards();
                return;
            }

            // Areas
            var selectedAreas = $('#filterSalesAreas').val();
            if (selectedAreas && selectedAreas.length > 0) {
                areaIds = selectedAreas.map(function (id) { return parseInt(id); });
            }

            // Sectors
            var selectedSectors = $('#filterBusinessSectors').val();
            if (selectedSectors && selectedSectors.length > 0) {
                sectorIds = selectedSectors.map(function (id) { return parseInt(id); });
            }

            // In area mode, must have areas selected; in sector mode, must have sectors selected
            if (mode === 'area' && areaIds.length === 0) {
                clearCompanyCards();
                return;
            }
            if (mode === 'sector' && sectorIds.length === 0) {
                clearCompanyCards();
                return;
            }

            // Use the selected mode as filter type
            var filterType = mode;

            // Build input — only send the primary filter for each mode
            // to avoid stale auto-populated values from interfering
            var input = { filterType: filterType };
            if (salesTeamId) { input.salesTeamId = salesTeamId; }

            if (mode === 'person' || mode === 'team') {
                // Person/Team: areas narrow the team's assigned areas; sectors narrow further
                if (areaIds.length > 0) { input.areaIds = areaIds; }
                if (sectorIds.length > 0) { input.sectorIds = sectorIds; }
            } else if (mode === 'area') {
                // Area mode: areas are the primary filter, ignore auto-populated sectors
                if (areaIds.length > 0) { input.areaIds = areaIds; }
            } else if (mode === 'sector') {
                // Sector mode: sectors are the primary filter, ignore auto-populated areas
                if (sectorIds.length > 0) { input.sectorIds = sectorIds; }
            }

            _salesWeeklyPlansService.getCompaniesByFilter(input).done(function (companies) {
                renderCompanyCards(companies);

                // Auto-populate business sectors from loaded companies (person/team/area mode)
                // Skip when user manually changed sectors (autoPopulateSectors=false)
                if (autoPopulateSectors && (mode === 'person' || mode === 'team' || mode === 'area')) {
                    var sectorIdSet = {};
                    $.each(companies, function (i, c) {
                        if (c.salesCompanyTypeId) {
                            sectorIdSet[c.salesCompanyTypeId] = true;
                        }
                    });
                    var distinctSectorIds = Object.keys(sectorIdSet);
                    _isCascading = true;
                    if (distinctSectorIds.length > 0) {
                        $('#filterBusinessSectors').val(distinctSectorIds).trigger('change');
                    } else {
                        $('#filterBusinessSectors').val(null).trigger('change');
                    }
                    _isCascading = false;
                }
            });
        }

        function renderCompanyCards(companies) {
            var $list = $('#companyCardsList');
            $list.empty();

            if (!companies || companies.length === 0) {
                $list.append(
                    '<div class="sidebar-empty" id="companiesEmpty">' +
                    '<i class="fa fa-building"></i>' +
                    app.localize('NoCompaniesFound') +
                    '</div>'
                );
                $('#companyCount').text('0');
                initCompanySortable();
                return;
            }

            var droppedCompanyIds = getDroppedCompanyIds();

            $.each(companies, function (i, company) {
                var isInGrid = droppedCompanyIds.indexOf(company.id) !== -1;
                var lastVisitHtml = getLastVisitBadge(company.lastVisitDate);

                var $card = $(
                    '<div class="company-card" ' +
                    'data-company-id="' + company.id + '" ' +
                    'data-company-name="' + escapeHtml(company.name) + '" ' +
                    'data-sector="' + escapeHtml(company.sectorName || '') + '" ' +
                    'data-area="' + escapeHtml(company.areaName || '') + '" ' +
                    'data-phone="' + escapeHtml(company.phone || '') + '" ' +
                    'data-contact="' + escapeHtml(company.contactPerson || '') + '" ' +
                    (isInGrid ? 'style="display:none;"' : '') +
                    '>' +
                    '<div class="company-name">' + escapeHtml(company.name) + '</div>' +
                    (company.sectorName ? '<div class="company-detail"><i class="fa fa-industry"></i>' + escapeHtml(company.sectorName) + '</div>' : '') +
                    (company.areaName ? '<div class="company-detail"><i class="fa fa-map-marker-alt"></i>' + escapeHtml(company.areaName) + '</div>' : '') +
                    (company.phone ? '<div class="company-detail"><i class="fa fa-phone"></i>' + escapeHtml(company.phone) + '</div>' : '') +
                    (company.contactPerson ? '<div class="company-detail"><i class="fa fa-user"></i>' + escapeHtml(company.contactPerson) + '</div>' : '') +
                    lastVisitHtml +
                    '</div>'
                );
                $list.append($card);
            });

            updateCompanyCount();
            initCompanySortable();
        }

        function loadFollowUpSuggestions(weekStartDate) {
            var dateStr = moment(weekStartDate).format('YYYY-MM-DDTHH:mm:ss') + 'Z';
            _salesWeeklyPlansService.getFollowUpSuggestionsForWeek(dateStr).done(function (followUps) {
                renderFollowUpBadges(followUps);
            });
        }

        function renderFollowUpBadges(followUps) {
            // Remove existing follow-up badges
            $('#companyCardsList .followup-badge').remove();

            if (!followUps || followUps.length === 0) return;

            var catLabels = { 10: app.localize('Call'), 11: app.localize('Visit') };

            for (var i = 0; i < followUps.length; i++) {
                var fu = followUps[i];
                var $card = $('#companyCardsList .company-card[data-company-id="' + fu.salesCompanyId + '"]');
                var dateLabel = fu.followUpDate ? moment(fu.followUpDate).format('DD MMM') : '';
                var catLabel = catLabels[fu.actionCategory] || app.localize('FollowUp');
                var badgeHtml = '<span class="followup-badge" style="display:inline-block; background:#341F97; color:#fff; font-size:11px; padding:2px 8px; border-radius:10px; margin:2px 4px 2px 0;">' +
                    '<i class="fa ' + (fu.actionCategory === 10 ? 'fa-phone' : 'fa-walking') + ' mr-1"></i>' +
                    catLabel + (dateLabel ? ' - ' + dateLabel : '') +
                    '</span>';

                if ($card.length > 0) {
                    // Append badge to existing card
                    $card.append(badgeHtml);
                    // Move card to top
                    $card.prependTo('#companyCardsList');
                }
            }
        }

        function clearCompanyCards() {
            $('#companyCardsList').html(
                '<div class="sidebar-empty" id="companiesEmpty">' +
                '<i class="fa fa-filter"></i>' +
                app.localize('SelectFilterToLoadCompanies') +
                '</div>'
            );
            $('#companyCount').text('0');
        }

        function getLastVisitBadge(lastVisitDate) {
            if (!lastVisitDate) {
                return '<span class="last-visit-badge danger">' + app.localize('NeverVisited') + '</span>';
            }
            var days = Math.floor((new Date() - new Date(lastVisitDate)) / (1000 * 60 * 60 * 24));
            if (days > 30) {
                return '<span class="last-visit-badge danger">' + days + ' ' + app.localize('DaysAgo') + '</span>';
            } else if (days > 14) {
                return '<span class="last-visit-badge warning">' + days + ' ' + app.localize('DaysAgo') + '</span>';
            } else {
                return '<span class="last-visit-badge success">' + days + ' ' + app.localize('DaysAgo') + '</span>';
            }
        }

        function getDroppedCompanyIds() {
            var ids = [];
            $('#weeklyGrid .visit-card').each(function () {
                ids.push(parseInt($(this).data('company-id')));
            });
            return ids;
        }

        // ══════════════════════════════════════════
        // SEARCH FILTER (client-side)
        // ══════════════════════════════════════════
        $('#companySearch').on('input', function () {
            var query = $(this).val().toLowerCase();
            $('#companyCardsList .company-card').each(function () {
                var name = $(this).data('company-name').toLowerCase();
                var sector = ($(this).data('sector') || '').toLowerCase();
                var area = ($(this).data('area') || '').toLowerCase();
                var match = name.indexOf(query) !== -1 || sector.indexOf(query) !== -1 || area.indexOf(query) !== -1;
                $(this).toggle(match);
            });
        });

        // ══════════════════════════════════════════
        // WEEK NAVIGATION
        // ══════════════════════════════════════════
        function getMonday(d) {
            d = new Date(d);
            var day = d.getDay();
            var diff = d.getDate() - day + (day === 0 ? -6 : 1);
            return new Date(d.setDate(diff));
        }

        function getRangeDayCount() {
            var start = new Date(currentWeekStart.getFullYear(), currentWeekStart.getMonth(), currentWeekStart.getDate());
            var end = new Date(currentWeekEnd.getFullYear(), currentWeekEnd.getMonth(), currentWeekEnd.getDate());
            return Math.round((end - start) / (1000 * 60 * 60 * 24)) + 1;
        }

        function getWeekDayNames() {
            var names = [];
            for (var i = 0; i < 7; i++) {
                var d = new Date(currentWeekStart);
                d.setDate(d.getDate() + i);
                names.push(allDayNames[d.getDay()]);
            }
            return names;
        }

        function updateWeekLabel() {
            var startStr = moment(currentWeekStart).format('MMM DD, YYYY');
            var endStr = moment(currentWeekEnd).format('MMM DD, YYYY');
            $('#weekRangeLabel').text(startStr + '  —  ' + endStr);
        }

        function loadPlanForWeek(weekStartDate) {
            var handlePlanResult = function (result) {
                if (result) {
                    currentPlanId = result.id;
                    if (result.startDate) {
                        currentPlanStartDate = new Date(result.startDate);
                        planRangeStart = new Date(result.startDate);
                        planRangeStart.setHours(0, 0, 0, 0);
                        // Determine plan range end from endDate or items
                        if (result.endDate) {
                            planRangeEnd = new Date(result.endDate);
                            planRangeEnd.setHours(0, 0, 0, 0);
                        } else {
                            planRangeEnd = new Date(planRangeStart);
                            planRangeEnd.setDate(planRangeEnd.getDate() + 6);
                        }
                        currentWeekStart = new Date(planRangeStart);
                        currentWeekEnd = new Date(currentWeekStart);
                        currentWeekEnd.setDate(currentWeekEnd.getDate() + 6);
                        weekStartPicker.setDate([planRangeStart, planRangeEnd], false);
                        updateWeekLabel();
                    }
                    $('#planName').val(result.planName || '');

                    // Restore filter context
                    if (result.filterContext) {
                        try {
                            var ctx = JSON.parse(result.filterContext);
                            restoreFilterContext(ctx);
                            loadCompanyCards();
                        } catch (e) { }
                    }

                    // Populate cache from ALL server items
                    populateCacheFromItems(result.items || []);

                    // Render current week from cache
                    renderWeeklyGrid(getItemsFromCacheForWeek(currentWeekStart));
                } else {
                    // No plan found
                    planItemsCache = {};
                    $('#planName').val('');
                    renderWeeklyGrid([]);
                }
                loadFollowUpSuggestions(weekStartDate);
            };

            if (currentPlanId) {
                // Load by plan ID (multi-week navigation)
                _salesWeeklyPlansService.getPlanById(currentPlanId).done(handlePlanResult).fail(function () {
                    renderWeeklyGrid([]);
                });
            } else {
                // Load by start date (initial load or new plan search)
                var dateStr = moment(weekStartDate).format('YYYY-MM-DDTHH:mm:ss') + 'Z';
                _salesWeeklyPlansService.getPlanByStartDate(dateStr).done(handlePlanResult).fail(function () {
                    renderWeeklyGrid([]);
                });
            }
        }

        // ── Helper: collect visit cards from grid ──
        function collectCurrentWeekItems() {
            var items = [];
            for (var d = 0; d < 7; d++) {
                var dayDate = $('#dayBody_' + d).data('date');
                $('#dayBody_' + d + ' .visit-card').each(function () {
                    var $card = $(this);
                    var companyId = $card.data('company-id');
                    var isUnplanned = $card.data('is-unplanned') === true || $card.data('is-unplanned') === 'true';
                    items.push({
                        salesCompanyId: isUnplanned ? null : (companyId ? parseInt(companyId) : null),
                        plannedDate: dayDate + 'T00:00:00Z',
                        plannedTime: $card.data('time') || '',
                        notes: $card.data('notes') || '',
                        isUnplanned: isUnplanned
                    });
                });
            }
            return items;
        }

        // ── Helper: build filter context from current UI state ──
        function buildFilterContext() {
            var mode = $('input[name="planByRadio"]:checked').val();
            var ctx = { filterType: mode, salesTeamId: null, isTeam: false, userId: null, areaIds: [], sectorIds: [], areaNames: [], sectorNames: [], userName: '', teamName: '', teamMembers: [] };

            var selAreas = $('#filterSalesAreas').val();
            if (selAreas && selAreas.length > 0) {
                ctx.areaIds = selAreas.map(function (id) { return parseInt(id); });
                ctx.areaNames = selAreas.map(function (id) { return $('#filterSalesAreas option[value="' + id + '"]').text(); });
            }
            var selSectors = $('#filterBusinessSectors').val();
            if (selSectors && selSectors.length > 0) {
                ctx.sectorIds = selSectors.map(function (id) { return parseInt(id); });
                ctx.sectorNames = selSectors.map(function (id) { return $('#filterBusinessSectors option[value="' + id + '"]').text(); });
            }

            if (mode === 'person') {
                ctx.salesTeamId = $('#filterSalesPerson').val() ? parseInt($('#filterSalesPerson').val()) : null;
                ctx.userId = ctx.salesTeamId; // In person mode, salesTeamId holds the userId
                ctx.userName = $('#filterSalesPerson option:selected').text().trim();
            } else if (mode === 'team') {
                ctx.salesTeamId = $('#filterSalesTeam').val() ? parseInt($('#filterSalesTeam').val()) : null;
                ctx.isTeam = true;
                ctx.teamName = $('#filterSalesTeam option:selected').text().trim();
                // Collect team members from the displayed cards
                ctx.teamMembers = collectTeamMembersFromDisplay();
            } else {
                var subPick = $('input[name="subUserTeamRadio"]:checked').val();
                if (subPick === 'team') {
                    ctx.salesTeamId = $('#subFilterTeam').val() ? parseInt($('#subFilterTeam').val()) : null;
                    ctx.isTeam = true;
                    ctx.teamName = $('#subFilterTeam option:selected').text().trim();
                    ctx.teamMembers = collectTeamMembersFromDisplay();
                } else {
                    ctx.salesTeamId = $('#subFilterUser').val() ? parseInt($('#subFilterUser').val()) : null;
                    ctx.userId = ctx.salesTeamId;
                    ctx.userName = $('#subFilterUser option:selected').text().trim();
                }
            }
            return ctx;
        }

        function collectTeamMembersFromDisplay() {
            var members = [];
            $('#teamMembersDisplay .d-flex').each(function () {
                var $card = $(this);
                var imgSrc = $card.find('img').attr('src') || '';
                var userIdMatch = imgSrc.match(/userId=(\d+)/);
                var userId = userIdMatch ? parseInt(userIdMatch[1]) : null;
                var name = $card.find('[style*="font-weight"]').first().text().trim();
                // Remove "Team" badge text if present
                var badgeText = $card.find('.badge1').text().trim();
                if (badgeText) name = name.replace(badgeText, '').trim();
                if (userId && name) {
                    members.push({ userId: userId, fullName: name });
                }
            });
            return members;
        }

        // ══════════════════════════════════════════
        // CLIENT-SIDE PLAN CACHE
        // ══════════════════════════════════════════

        // Save current grid state into the cache
        function saveGridToCache() {
            for (var d = 0; d < 7; d++) {
                var dateStr = $('#dayBody_' + d).data('date');
                if (!dateStr) continue;
                var items = [];
                $('#dayBody_' + d + ' .visit-card').each(function () {
                    var $card = $(this);
                    items.push({
                        salesCompanyId: $card.data('company-id') || null,
                        companyName: $card.data('company-name') || '',
                        plannedTime: $card.data('time') || '',
                        notes: $card.data('notes') || '',
                        isUnplanned: $card.data('is-unplanned') === true || $card.data('is-unplanned') === 'true',
                        isCompleted: $card.hasClass('completed'),
                        itemId: $card.data('item-id') || 0,
                        planName: ''
                    });
                });
                planItemsCache[dateStr] = items;
            }
        }

        // Build items array from cache for the current 7-day window
        function getItemsFromCacheForWeek(weekStart) {
            var items = [];
            for (var d = 0; d < 7; d++) {
                var colDate = new Date(weekStart);
                colDate.setDate(colDate.getDate() + d);
                var dateStr = moment(colDate).format('YYYY-MM-DD');
                var cached = planItemsCache[dateStr];
                if (cached && cached.length > 0) {
                    cached.forEach(function (c) {
                        items.push({
                            salesCompanyId: c.salesCompanyId,
                            companyName: c.companyName,
                            plannedDate: dateStr + 'T00:00:00',
                            plannedTime: c.plannedTime,
                            notes: c.notes,
                            isUnplanned: c.isUnplanned,
                            isCompleted: c.isCompleted,
                            id: c.itemId,
                            planName: c.planName
                        });
                    });
                }
            }
            return items;
        }

        // Populate cache from server plan items (used when loading a saved plan)
        function populateCacheFromItems(serverItems) {
            planItemsCache = {};
            if (!serverItems || serverItems.length === 0) return;
            serverItems.forEach(function (item) {
                if (!item.plannedDate) return;
                var dateStr = moment(item.plannedDate).format('YYYY-MM-DD');
                if (!planItemsCache[dateStr]) planItemsCache[dateStr] = [];
                planItemsCache[dateStr].push({
                    salesCompanyId: item.salesCompanyId,
                    companyName: item.companyName || '',
                    plannedTime: item.plannedTime ? moment(item.plannedTime).format('HH:mm') : '',
                    notes: item.notes || '',
                    isUnplanned: item.isUnplanned || false,
                    isCompleted: item.isCompleted || false,
                    itemId: item.id || 0,
                    planName: item.planName || ''
                });
            });
        }

        // Collect ALL items from entire cache for saving
        function collectAllCacheItems() {
            saveGridToCache(); // capture current grid first
            var allItems = [];
            Object.keys(planItemsCache).forEach(function (dateStr) {
                var dayItems = planItemsCache[dateStr];
                dayItems.forEach(function (item) {
                    allItems.push({
                        salesCompanyId: item.isUnplanned ? null : (item.salesCompanyId ? parseInt(item.salesCompanyId) : null),
                        plannedDate: dateStr + 'T00:00:00Z',
                        plannedTime: item.plannedTime || '',
                        notes: item.notes || '',
                        isUnplanned: item.isUnplanned
                    });
                });
            });
            return allItems;
        }

        // ── Navigation (cache-based, no API calls) ──
        function navigateWeek(offsetDays) {
            saveGridToCache();
            currentWeekStart.setDate(currentWeekStart.getDate() + offsetDays);
            currentWeekEnd = new Date(currentWeekStart);
            currentWeekEnd.setDate(currentWeekEnd.getDate() + 6);
            updateWeekLabel();
            renderWeeklyGrid(getItemsFromCacheForWeek(currentWeekStart));
        }

        $('#prevWeekBtn').on('click', function () {
            // Block navigation before plan range start
            var rangeStartMs = new Date(planRangeStart.getFullYear(), planRangeStart.getMonth(), planRangeStart.getDate()).getTime();
            var currentStartMs = new Date(currentWeekStart.getFullYear(), currentWeekStart.getMonth(), currentWeekStart.getDate()).getTime();
            if (currentStartMs <= rangeStartMs) {
                abp.message.warn(app.localize('CannotNavigateBeforePlanStart'));
                return;
            }
            navigateWeek(-7);
        });

        $('#nextWeekBtn').on('click', function () {
            // Block navigation if current week already shows past the plan range end
            var currentEndMs = new Date(currentWeekEnd.getFullYear(), currentWeekEnd.getMonth(), currentWeekEnd.getDate()).getTime();
            var rangeEndMs = new Date(planRangeEnd.getFullYear(), planRangeEnd.getMonth(), planRangeEnd.getDate()).getTime();
            if (currentEndMs >= rangeEndMs) {
                abp.message.warn(app.localize('CannotNavigatePastPlanEnd'));
                return;
            }
            navigateWeek(7);
        });

        // ══════════════════════════════════════════
        // WEEKLY GRID RENDERING
        // ══════════════════════════════════════════
        function renderWeeklyGrid(items) {
            var $grid = $('#weeklyGrid');
            $grid.empty();
            daySortables = [];

            var dayItems = {};
            for (var i = 0; i < 7; i++) {
                dayItems[i] = [];
            }

            if (items && items.length > 0) {
                var weekStartMs = new Date(currentWeekStart.getFullYear(), currentWeekStart.getMonth(), currentWeekStart.getDate()).getTime();
                $.each(items, function (idx, item) {
                    if (item.plannedDate) {
                        var itemDate = new Date(item.plannedDate);
                        var itemMs = new Date(itemDate.getFullYear(), itemDate.getMonth(), itemDate.getDate()).getTime();
                        var dayIndex = Math.round((itemMs - weekStartMs) / (1000 * 60 * 60 * 24));
                        if (dayIndex >= 0 && dayIndex < 7) {
                            dayItems[dayIndex].push(item);
                        }
                    }
                });
            }

            var weekDayNames = getWeekDayNames();
            var rangeStartMs = new Date(planRangeStart.getFullYear(), planRangeStart.getMonth(), planRangeStart.getDate()).getTime();
            var rangeEndMs = new Date(planRangeEnd.getFullYear(), planRangeEnd.getMonth(), planRangeEnd.getDate()).getTime();

            for (var d = 0; d < 7; d++) {
                var colDate = new Date(currentWeekStart);
                colDate.setDate(colDate.getDate() + d);

                var colDateMs = new Date(colDate.getFullYear(), colDate.getMonth(), colDate.getDate()).getTime();
                var isOutOfRange = colDateMs < rangeStartMs || colDateMs > rangeEndMs;

                var dateStr = moment(colDate).format('DD MMM');
                var fullDateStr = moment(colDate).format('YYYY-MM-DD');
                var isToday = moment(colDate).isSame(moment(), 'day');
                var count = dayItems[d].length;

                var $col = $('<div class="day-column' + (isOutOfRange ? ' day-locked' : '') + '"></div>');

                $col.append(
                    '<div class="day-header' + (isToday && !isOutOfRange ? ' today' : '') + (isOutOfRange ? ' locked' : '') + '">' +
                    '<span class="day-name">' + weekDayNames[d] + '</span>' +
                    '<span class="day-date">' + dateStr + '</span>' +
                    (isOutOfRange ? '<span class="day-lock-icon"><i class="fas fa-lock"></i></span>' :
                    '<span class="day-count' + (count === 0 ? ' empty' : '') + '" id="dayCount_' + d + '">' + count + '</span>') +
                    '</div>'
                );

                var $body = $('<div class="day-body' + (isOutOfRange ? ' locked' : '') + '" id="dayBody_' + d + '" data-day-index="' + d + '" data-date="' + fullDateStr + '" data-locked="' + (isOutOfRange ? 'true' : 'false') + '"></div>');

                if (!isOutOfRange) {
                    $.each(dayItems[d], function (idx, item) {
                        $body.append(createVisitCard(item));
                    });
                }

                $col.append($body);
                $grid.append($col);
            }

            initDaySortables();
            updateAllDayCounts();

            // Refresh execution hub after grid re-render
            renderExecutionDayButtons();
            updateExecutionChecklist();
        }

        function createVisitCard(item) {
            var timeStr = item.plannedTime ? moment(item.plannedTime).format('HH:mm') : '';
            var completedClass = item.isCompleted ? ' completed' : '';
            var unplannedClass = item.isUnplanned ? ' unplanned' : '';
            var displayName = item.isUnplanned
                ? (item.isCompleted && item.companyName ? escapeHtml(item.companyName) : app.localize('UnplannedVisit'))
                : escapeHtml(item.companyName || '');

            return '<div class="visit-card' + completedClass + unplannedClass + '" ' +
                'data-company-id="' + (item.salesCompanyId || 0) + '" ' +
                'data-company-name="' + escapeHtml(item.companyName || '') + '" ' +
                'data-time="' + timeStr + '" ' +
                'data-notes="' + escapeHtml(item.notes || '') + '" ' +
                'data-item-id="' + (item.id || 0) + '" ' +
                'data-is-unplanned="' + (item.isUnplanned ? 'true' : 'false') + '">' +
                '<div class="visit-company">' + displayName +
                    (item.isUnplanned ? ' <span class="badge1 badge-warning" style="font-size:9px;padding:1px 5px;">' + app.localize('Unplanned') + '</span>' : '') +
                '</div>' +
                (item.planName ? '<div class="visit-plan-label"><i class="fa fa-clipboard-list mr-1"></i>' + escapeHtml(item.planName) + '</div>' : '') +
                (timeStr ? '<div class="visit-time"><i class="fa fa-clock"></i> ' + timeStr + '</div>' : '') +
                (item.notes ? '<div class="visit-notes">' + escapeHtml(item.notes) + '</div>' : '') +
                (_permissions.create ? '<span class="remove-visit" title="Remove"><i class="fa fa-times"></i></span>' : '') +
                '</div>';
        }

        function createVisitCardFromDrop(companyId, companyName, time, notes) {
            return '<div class="visit-card" ' +
                'data-company-id="' + companyId + '" ' +
                'data-company-name="' + escapeHtml(companyName) + '" ' +
                'data-time="' + (time || '') + '" ' +
                'data-notes="' + escapeHtml(notes || '') + '" ' +
                'data-is-unplanned="false" ' +
                'data-item-id="0">' +
                '<div class="visit-company">' + escapeHtml(companyName) + '</div>' +
                (time ? '<div class="visit-time"><i class="fa fa-clock"></i> ' + time + '</div>' : '') +
                (notes ? '<div class="visit-notes">' + escapeHtml(notes) + '</div>' : '') +
                '<span class="remove-visit" title="Remove"><i class="fa fa-times"></i></span>' +
                '</div>';
        }

        // ══════════════════════════════════════════
        // DAY COUNT UPDATES
        // ══════════════════════════════════════════
        function updateAllDayCounts() {
            for (var d = 0; d < 7; d++) {
                updateDayCount(d);
            }
        }

        function updateDayCount(dayIndex) {
            var count = $('#dayBody_' + dayIndex + ' .visit-card').length;
            var $badge = $('#dayCount_' + dayIndex);
            $badge.text(count);
            if (count === 0) { $badge.addClass('empty'); } else { $badge.removeClass('empty'); }
        }

        // ══════════════════════════════════════════
        // SORTABLEJS INITIALIZATION
        // ══════════════════════════════════════════
        function initCompanySortable() {
            var el = document.getElementById('companyCardsList');
            if (!el) return;
            if (companySortable) { companySortable.destroy(); }

            companySortable = new Sortable(el, {
                group: { name: 'companies', pull: 'clone', put: false },
                sort: false,
                animation: 150,
                ghostClass: 'sortable-ghost',
                chosenClass: 'sortable-chosen',
                filter: '.sidebar-empty'
            });
        }

        function initDaySortables() {
            daySortables.forEach(function (s) { s.destroy(); });
            daySortables = [];

            for (var d = 0; d < 7; d++) {
                var dayEl = document.getElementById('dayBody_' + d);
                if (!dayEl) continue;

                // Skip locked (out-of-range) days — no drag/drop
                if ($(dayEl).data('locked') === 'true' || $(dayEl).data('locked') === true) continue;

                var sortable = new Sortable(dayEl, {
                    group: { name: 'companies', pull: true, put: true },
                    animation: 150,
                    ghostClass: 'sortable-ghost',
                    chosenClass: 'sortable-chosen',
                    onAdd: function (evt) {
                        handleCardDrop(evt);
                    },
                    onEnd: function () {
                        updateAllDayCounts();
                    }
                });
                daySortables.push(sortable);
            }
        }

        // ══════════════════════════════════════════
        // DROP HANDLER - NO POPUP, just place the card
        // ══════════════════════════════════════════
        function handleCardDrop(evt) {
            var $dropped = $(evt.item);
            _hasPendingChanges = true;

            // If it's already a visit card (moved between days), just update counts
            if ($dropped.hasClass('visit-card')) {
                updateAllDayCounts();
                return;
            }

            // It's a sidebar company card clone — replace with a proper visit card
            var companyId = $dropped.data('company-id');
            var companyName = $dropped.data('company-name');
            var $visitCard = $(createVisitCardFromDrop(companyId, companyName, '', ''));
            $dropped.replaceWith($visitCard);
            updateAllDayCounts();
            dimSidebarCard(companyId);
        }

        // ══════════════════════════════════════════
        // CLICK ON VISIT CARD → OPEN VISIT LOG MODAL
        // ══════════════════════════════════════════
        $(document).on('click', '.visit-card', function (e) {
            // Don't trigger on remove button click
            if ($(e.target).closest('.remove-visit').length) return;

            var $card = $(this);
            var companyId = $card.data('company-id');
            var dayDate = $card.closest('.day-body').data('date');
            var itemId = $card.data('item-id');

            _pendingPlanItemId = itemId;
            _pendingVisitCard = $card;
            _createOrEditVisitModal.open({ salesCompanyId: companyId, visitDate: dayDate });
        });

        // After saving a visit, reload the full plan (grid + execution hub auto-refresh via renderWeeklyGrid)
        abp.event.on('app.createOrEditSalesVisitModalSaved', function (data) {
            if (_pendingPlanItemId && _pendingPlanItemId > 0) {
                // Planned/unplanned visit with existing item → mark as completed then full reload
                _salesWeeklyPlansService.markItemCompleted({ id: _pendingPlanItemId }).done(function () {
                    loadPlanForWeek(currentWeekStart);
                });
            } else {
                // Visit logged without a plan item → just reload
                loadPlanForWeek(currentWeekStart);
            }
            _pendingPlanItemId = null;
            _pendingVisitCard = null;
        });

        function dimSidebarCard(companyId) {
            $('#companyCardsList .company-card[data-company-id="' + companyId + '"]')
                .slideUp(200, function () { updateCompanyCount(); });
        }

        function undimSidebarCard(companyId) {
            $('#companyCardsList .company-card[data-company-id="' + companyId + '"]')
                .css({ opacity: '', pointerEvents: '' })
                .slideDown(200, function () { updateCompanyCount(); });
        }

        function updateCompanyCount() {
            var visible = $('#companyCardsList .company-card:visible').length;
            $('#companyCount').text(visible);
        }

        // ══════════════════════════════════════════
        // TIME / NOTES POPUP
        // ══════════════════════════════════════════
        function showTimePopup(companyName, dayDate, existingTime, existingNotes, onConfirm) {
            var dayLabel = moment(dayDate).format('ddd, DD MMM YYYY');

            var $overlay = $(
                '<div class="time-popup-overlay">' +
                '<div class="time-popup">' +
                '<h6><i class="fa fa-clock mr-2"></i>' + app.localize('SetVisitDetails') + '</h6>' +
                '<div class="form-group">' +
                '<label>' + app.localize('Company') + '</label>' +
                '<input type="text" class="form-control" value="' + escapeHtml(companyName) + '" disabled />' +
                '</div>' +
                '<div class="form-group">' +
                '<label>' + app.localize('Day') + '</label>' +
                '<input type="text" class="form-control" value="' + dayLabel + '" disabled />' +
                '</div>' +
                '<div class="form-group">' +
                '<label>' + app.localize('Time') + '</label>' +
                '<input type="time" class="form-control" id="popupTime" value="' + (existingTime || '09:00') + '" />' +
                '</div>' +
                '<div class="form-group">' +
                '<label>' + app.localize('Notes') + '</label>' +
                '<input type="text" class="form-control" id="popupNotes" placeholder="' + app.localize('OptionalNotes') + '" value="' + escapeHtml(existingNotes) + '" />' +
                '</div>' +
                '<div class="btn-group-popup">' +
                '<button class="btn btn-secondary btn-sm flex-fill" id="popupCancel">' + app.localize('Cancel') + '</button>' +
                '<button class="btn btn-primary btn-sm flex-fill" id="popupConfirm"><i class="fa fa-check mr-1"></i>' + app.localize('Save') + '</button>' +
                '</div>' +
                '</div>' +
                '</div>'
            );

            $('body').append($overlay);
            $overlay.find('#popupTime').focus();

            $overlay.find('#popupConfirm').on('click', function () {
                var time = $overlay.find('#popupTime').val();
                var notes = $overlay.find('#popupNotes').val();
                $overlay.remove();
                onConfirm(time, notes);
            });

            $overlay.find('#popupCancel').on('click', function () {
                $overlay.remove();
            });

            $overlay.find('input').on('keydown', function (e) {
                if (e.key === 'Enter') { $overlay.find('#popupConfirm').click(); }
            });
        }

        // ══════════════════════════════════════════
        // REMOVE VISIT CARD
        // ══════════════════════════════════════════
        $(document).on('click', '.remove-visit', function (e) {
            e.stopPropagation();
            var $card = $(this).closest('.visit-card');
            var companyId = $card.data('company-id');
            var dayIndex = $card.closest('.day-body').data('day-index');

            _hasPendingChanges = true;
            $card.fadeOut(200, function () {
                $card.remove();
                updateDayCount(dayIndex);
                undimSidebarCard(companyId);
            });
        });

        // ══════════════════════════════════════════
        // DAY HEADER CLICK → ADD UNPLANNED VISITS
        // ══════════════════════════════════════════
        $(document).on('click', '.day-header', function () {
            var $col = $(this).closest('.day-column');
            var $body = $col.find('.day-body');
            var dateStr = $body.data('date');
            var dayLabel = $(this).find('.day-name').text() + ' ' + $(this).find('.day-date').text();

            // Count existing unplanned cards for this day
            var $existingUnplanned = $body.find('.visit-card[data-is-unplanned="true"]');
            var existingCount = $existingUnplanned.length;

            // Inline popup for unplanned visit count
            $('.unplanned-popup-overlay').remove();
            var popupHtml =
                '<div class="unplanned-popup-overlay time-popup-overlay">' +
                '<div class="time-popup" style="min-width:280px;">' +
                '<h6><i class="fa fa-random mr-2" style="color:#ff9800;"></i>' + app.localize('UnplannedVisit') + '</h6>' +
                '<div style="color:#6c757d;font-size:13px;margin-bottom:12px;">' + dayLabel + '</div>' +
                '<div class="form-group">' +
                '<label>' + app.localize('HowManyUnplannedVisits') + '</label>' +
                (existingCount > 0 ? '<div style="font-size:12px;color:#ff9800;margin-bottom:4px;"><i class="fa fa-info-circle mr-1"></i>' + app.localize('CurrentUnplannedCount') + ': ' + existingCount + '</div>' : '') +
                '<input type="number" id="unplannedCountInput" class="form-control text-center" value="' + existingCount + '" min="0" max="50" step="1" />' +
                '</div>' +
                '<div class="btn-group-popup">' +
                '<button class="btn btn-secondary btn-sm" id="unplannedCancelBtn">' + app.localize('Cancel') + '</button>' +
                '<button class="btn btn-primary btn-sm" id="unplannedApplyBtn" style="background:#341F97;border-color:#341F97;"><i class="fa fa-check mr-1"></i>' + app.localize('Apply') + '</button>' +
                '</div></div></div>';

            $('body').append(popupHtml);

            $('#unplannedCountInput').focus().select();

            $('#unplannedCancelBtn').on('click', function () { $('.unplanned-popup-overlay').remove(); });
            $('.unplanned-popup-overlay').on('click', function (e) { if (e.target === this) $(this).remove(); });

            $('#unplannedApplyBtn').on('click', function () {
                var numCount = parseInt($('#unplannedCountInput').val()) || 0;
                if (numCount < 0) numCount = 0;

                if (numCount !== existingCount) _hasPendingChanges = true;

                if (numCount > existingCount) {
                    var toAdd = numCount - existingCount;
                    for (var i = 0; i < toAdd; i++) {
                        var unplannedItem = {
                            salesCompanyId: null,
                            companyName: '',
                            plannedDate: dateStr + 'T00:00:00',
                            plannedTime: '',
                            notes: '',
                            isUnplanned: true,
                            isCompleted: false,
                            id: 0,
                            planName: ''
                        };
                        $body.append(createVisitCard(unplannedItem));
                    }
                } else if (numCount < existingCount) {
                    var toRemove = existingCount - numCount;
                    for (var j = 0; j < toRemove; j++) {
                        $existingUnplanned.last().remove();
                        $existingUnplanned = $body.find('.visit-card[data-is-unplanned="true"]');
                    }
                }

                updateAllDayCounts();
                renderExecutionDayButtons();
                updateExecutionChecklist();
                $('.unplanned-popup-overlay').remove();
            });
        });

        // ══════════════════════════════════════════
        // SAVED PLANS - LOAD & SELECT
        // ══════════════════════════════════════════
        function loadSavedPlansList() {
            _salesWeeklyPlansService.getSavedPlans().done(function (plans) {
                var $dd = $('#savedPlansDropdown');
                $dd.find('option:not(:first)').remove();

                $.each(plans, function (i, p) {
                    var label = (p.planName || app.localize('Unnamed')) +
                        ' (' + (p.startDate ? moment(p.startDate).format('MMM DD') : '') +
                        ' - ' + p.itemCount + ' ' + app.localize('Visits') + ')';
                    $dd.append('<option value="' + p.id + '" data-filter="' + escapeHtml(p.filterContext || '') + '" data-start-date="' + (p.startDate || '') + '">' + label + '</option>');
                });
            });
        }

        // Load plan button
        $('#loadPlanBtn').on('click', function () {
            var planId = $('#savedPlansDropdown').val();
            if (!planId) {
                abp.message.warn(app.localize('PleaseSelectAPlan'));
                return;
            }

            // Get the plan's filter context and start date
            var $selected = $('#savedPlansDropdown option:selected');
            var filterContextStr = $selected.data('filter');
            var startDateStr = $selected.data('start-date');

            // Set plan state
            _hasPendingChanges = false;
            currentPlanId = parseInt(planId);
            $('#planName').val($selected.text().split(' (')[0]);

            // Set week start from plan's StartDate (range will be fully restored via loadPlanForWeek)
            if (startDateStr) {
                currentPlanStartDate = new Date(startDateStr);
                currentWeekStart = new Date(currentPlanStartDate);
                currentWeekEnd = new Date(currentWeekStart);
                currentWeekEnd.setDate(currentWeekEnd.getDate() + 6);
                updateWeekLabel();
            }

            // Restore filter context
            if (filterContextStr) {
                try {
                    var ctx = JSON.parse(filterContextStr);
                    restoreFilterContext(ctx);
                } catch (e) { }
            }

            // Load plan items via getPlanById
            loadPlanForWeek(currentWeekStart);
        });

        // New plan button
        $('#NewPlanButton').on('click', function () {
            resetToBlankPlan();
        });

        function resetToBlankPlan() {
            _hasPendingChanges = false;
            currentPlanId = null;
            currentPlanStartDate = null;
            planItemsCache = {};
            $('#planName').val('');
            $('#savedPlansDropdown').val('');
            currentWeekStart = getMonday(new Date());
            currentWeekStart.setHours(0, 0, 0, 0);
            currentWeekEnd = new Date(currentWeekStart);
            currentWeekEnd.setDate(currentWeekEnd.getDate() + 6);
            planRangeStart = new Date(currentWeekStart);
            planRangeEnd = new Date(currentWeekEnd);
            updateWeekLabel();
            weekStartPicker.setDate([planRangeStart, planRangeEnd], false);
            renderWeeklyGrid([]);

            // Reset all filters
            _isCascading = true;
            try {
                $('#filterSalesPerson').val('').trigger('change');
                $('#filterSalesTeam').val('').trigger('change');
                $('#filterSalesAreas').val(null).trigger('change');
                $('#filterBusinessSectors').val(null).trigger('change');
                $('#subFilterUser').val('').trigger('change');
                $('#subFilterTeam').val('').trigger('change');
            } catch (e) { }
            _isCascading = false;

            // Reset radio to default (sector)
            $('input[name="planByRadio"]').prop('checked', false);
            $('input[name="planByRadio"][value="sector"]').prop('checked', true);
            arrangeFilters('sector');
            clearCompanyCards();
            $('#teamMembersContainer').hide();
        }

        function restoreFilterContext(ctx) {
            if (!ctx) return;
            _isCascading = true;

            // Set radio
            if (ctx.filterType) {
                $('input[name="planByRadio"][value="' + ctx.filterType + '"]').prop('checked', true);
                arrangeFilters(ctx.filterType);
            }

            // Set area IDs
            if (ctx.areaIds && ctx.areaIds.length > 0) {
                var areaStrIds = ctx.areaIds.map(function (id) { return id.toString(); });
                $('#filterSalesAreas').val(areaStrIds).trigger('change');
            }

            // Set sector IDs
            if (ctx.sectorIds && ctx.sectorIds.length > 0) {
                var sectorStrIds = ctx.sectorIds.map(function (id) { return id.toString(); });
                $('#filterBusinessSectors').val(sectorStrIds).trigger('change');
            }

            // Set user/team
            if (ctx.salesTeamId) {
                if (ctx.filterType === 'person') {
                    $('#filterSalesPerson').val(ctx.salesTeamId).trigger('change');
                } else if (ctx.filterType === 'team') {
                    $('#filterSalesTeam').val(ctx.salesTeamId).trigger('change');
                    // Load team members directly since _isCascading blocks the change handler
                    loadTeamMembers(parseInt(ctx.salesTeamId));
                } else {
                    // Area/Sector mode - set sub picker
                    if (ctx.isTeam) {
                        $('input[name="subUserTeamRadio"][value="team"]').prop('checked', true).trigger('change');
                        $('#subFilterTeam').val(ctx.salesTeamId).trigger('change');
                    } else {
                        $('input[name="subUserTeamRadio"][value="user"]').prop('checked', true).trigger('change');
                        $('#subFilterUser').val(ctx.salesTeamId).trigger('change');
                    }
                }
            }

            _isCascading = false;
        }

        // ══════════════════════════════════════════
        // SAVE WEEKLY PLAN
        // ══════════════════════════════════════════
        $('#SaveWeeklyPlanButton').off('click').on('click', function () {
            var planName = $('#planName').val();
            if (!planName || !planName.trim()) {
                // Expand panel if collapsed so user can see the field
                var $panel = $('#planSetupBody');
                if (!$panel.hasClass('show')) {
                    $panel.collapse('show');
                }
                $('#planName').addClass('is-invalid').focus();
                abp.message.warn(app.localize('PleaseEnterPlanName'));
                return;
            }

            // Collect ALL items from entire cache (includes current grid)
            var allItems = collectAllCacheItems();
            if (allItems.length === 0) {
                abp.message.warn(app.localize('PleaseAddVisitsToCalendar'));
                return;
            }

            // Use plan range dates for startDate/endDate
            var planStartStr = moment(planRangeStart).format('YYYY-MM-DDTHH:mm:ss') + 'Z';
            var planEndStr = moment(planRangeEnd).format('YYYY-MM-DDTHH:mm:ss') + 'Z';

            abp.message.confirm(
                app.localize('SavePlanConfirmationMessage'),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (!isConfirmed) return;

                    abp.ui.setBusy();
                    _salesWeeklyPlansService.saveWeeklyPlanItems({
                        startDate: planStartStr,
                        endDate: planEndStr,
                        planId: currentPlanId,
                        planName: planName.trim(),
                        filterContext: JSON.stringify(buildFilterContext()),
                        notes: '',
                        items: allItems
                    }).done(function () {
                        abp.notify.success(app.localize('SavedSuccessfully'));
                        loadSavedPlansList();
                        resetToBlankPlan();
                    }).always(function () {
                        abp.ui.clearBusy();
                    });
                }
            );
        });

        // ══════════════════════════════════════════
        // UTILITIES
        // ══════════════════════════════════════════
        function escapeHtml(text) {
            if (!text) return '';
            return text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
                .replace(/"/g, '&quot;').replace(/'/g, '&#039;');
        }

        // ══════════════════════════════════════════
        // ROUTE OPTIMIZER (OSRM + Leaflet)
        // ══════════════════════════════════════════
        var routeMap = null;
        var routingControl = null;
        var _optimizedWaypoints = [];
        var _currentRouteDay = null;

        if (typeof L !== 'undefined') {
            delete L.Icon.Default.prototype._getIconUrl;
            L.Icon.Default.mergeOptions({
                iconRetinaUrl: abp.appPath + 'lib/leaflet/images/marker-icon-2x.png',
                iconUrl: abp.appPath + 'lib/leaflet/images/marker-icon.png',
                shadowUrl: abp.appPath + 'lib/leaflet/images/marker-shadow.png'
            });
        }

        $(document).on('click', '.optimize-day-btn', function () {
            var dayIndex = parseInt($(this).data('day-index'));
            openRouteOptimizer(dayIndex);
        });

        $('#closeRoutePanel').on('click', function () {
            $('#routeOptimizerPanel').removeClass('active');
            if (routingControl && routeMap) {
                routeMap.removeControl(routingControl);
                routingControl = null;
            }
        });

        $('#reOptimizeBtn').on('click', function () {
            if (_currentRouteDay !== null) { optimizeRoute(_currentRouteDay); }
        });

        function openRouteOptimizer(dayIndex) {
            _currentRouteDay = dayIndex;
            var colDate = new Date(currentWeekStart);
            colDate.setDate(colDate.getDate() + dayIndex);
            var weekDayNames = getWeekDayNames();
            $('#routeDayLabel').text(weekDayNames[dayIndex] + ', ' + moment(colDate).format('DD MMM YYYY'));
            $('#routeOptimizerPanel').addClass('active');
            setTimeout(function () { initRouteMap(); optimizeRoute(dayIndex); }, 200);
        }

        function initRouteMap() {
            if (routeMap) { routeMap.invalidateSize(); return; }
            var isArabic = abp.localization.currentLanguage.name === 'ar';
            routeMap = L.map('routeMap', { attributionControl: false }).setView([26.0667, 50.5577], 12);
            var tileUrl = isArabic
                ? 'https://mt{s}.google.com/vt/lyrs=m&x={x}&y={y}&z={z}&hl=ar'
                : 'https://mt{s}.google.com/vt/lyrs=m&x={x}&y={y}&z={z}&hl=en';
            L.tileLayer(tileUrl, {
                subdomains: '0123', maxZoom: 20
            }).addTo(routeMap);
        }

        function optimizeRoute(dayIndex) {
            var stops = [];
            $('#dayBody_' + dayIndex + ' .visit-card').each(function () {
                var $card = $(this);
                stops.push({
                    companyId: parseInt($card.data('company-id')),
                    name: $card.data('company-name'),
                    time: $card.data('time') || ''
                });
            });

            if (stops.length === 0) { abp.message.warn(app.localize('NoVisitsForThisDay')); return; }

            $('#routeLoading').show();
            $('#routeStopsList').html('');
            $('#routeSummary').hide();
            $('#routeActions').hide();

            var companyIds = stops.map(function (s) { return s.companyId; });
            getCompanyCoordinates(companyIds, function (coordMap) {
                var waypoints = [];
                var validStops = [];
                var startAddress = $('#routeStartPoint').val() || 'Bahrain Bay, Manama';
                var returnToStart = $('#returnToStart').is(':checked');

                geocodeAddress(startAddress, function (startLatLng) {
                    if (!startLatLng) { startLatLng = [26.0667, 50.5577]; }
                    waypoints.push({ lat: startLatLng[0], lng: startLatLng[1], name: startAddress, isStart: true });

                    $.each(stops, function (i, stop) {
                        var coord = coordMap[stop.companyId];
                        if (coord && coord.lat && coord.lng) {
                            waypoints.push({ lat: coord.lat, lng: coord.lng, name: stop.name, time: stop.time, companyId: stop.companyId });
                            validStops.push(stop);
                        }
                    });

                    if (validStops.length === 0) {
                        $('#routeLoading').hide();
                        $('#routeStopsList').html('<div class="text-center text-muted p-4" style="font-size:12px;">' + app.localize('NoCompaniesWithCoordinates') + '</div>');
                        return;
                    }

                    if (returnToStart) {
                        waypoints.push({ lat: startLatLng[0], lng: startLatLng[1], name: startAddress, isEnd: true });
                    } else {
                        var endAddress = $('#routeEndPoint').val();
                        if (endAddress) {
                            geocodeAddress(endAddress, function (endLatLng) {
                                if (endLatLng) { waypoints.push({ lat: endLatLng[0], lng: endLatLng[1], name: endAddress, isEnd: true }); }
                                callOsrmTrip(waypoints);
                            });
                            return;
                        }
                    }
                    callOsrmTrip(waypoints);
                });
            });
        }

        function getCompanyCoordinates(companyIds, callback) {
            var coordMap = {};
            if (!companyIds || companyIds.length === 0) { callback(coordMap); return; }

            _salesWeeklyPlansService.getCompaniesByIds(companyIds).done(function (companies) {
                if (!companies || !Array.isArray(companies)) { callback(coordMap); return; }

                var needGeocode = [];
                $.each(companies, function (i, c) {
                    if (c.latitude && c.longitude) {
                        coordMap[c.id] = { lat: c.latitude, lng: c.longitude };
                    } else if (c.address) {
                        needGeocode.push(c);
                    }
                });

                // Geocode companies that have address but no lat/lng
                if (needGeocode.length === 0) { callback(coordMap); return; }

                var geocoded = 0;
                $.each(needGeocode, function (i, c) {
                    geocodeAddress(c.address, function (latlng) {
                        if (latlng) {
                            coordMap[c.id] = { lat: latlng[0], lng: latlng[1] };
                        }
                        geocoded++;
                        if (geocoded === needGeocode.length) { callback(coordMap); }
                    });
                });
            }).fail(function () { callback(coordMap); });
        }

        function geocodeAddress(address, callback) {
            $.ajax({
                url: 'https://nominatim.openstreetmap.org/search',
                data: { q: address, format: 'json', limit: 1, countrycodes: 'bh' },
                dataType: 'json'
            }).done(function (results) {
                if (results && results.length > 0) { callback([parseFloat(results[0].lat), parseFloat(results[0].lon)]); }
                else { callback(null); }
            }).fail(function () { callback(null); });
        }

        function callOsrmTrip(waypoints) {
            if (waypoints.length < 3) { drawDirectRoute(waypoints); return; }
            var coords = waypoints.map(function (w) { return w.lng + ',' + w.lat; }).join(';');
            var osrmUrl = 'https://router.project-osrm.org/trip/v1/driving/' + coords +
                '?source=first&destination=last&roundtrip=false&overview=full&geometries=geojson&steps=true';

            $.ajax({ url: osrmUrl, dataType: 'json', timeout: 15000 }).done(function (data) {
                if (data.code === 'Ok' && data.trips && data.trips.length > 0) {
                    var trip = data.trips[0];
                    var optimizedOrder = data.waypoints.map(function (wp) { return wp.waypoint_index; });
                    var orderedWaypoints = optimizedOrder.map(function (idx) { return waypoints[idx]; });
                    _optimizedWaypoints = orderedWaypoints;
                    displayRoute(orderedWaypoints, trip);
                } else { drawDirectRoute(waypoints); }
            }).fail(function () { drawDirectRoute(waypoints); });
        }

        function drawDirectRoute(waypoints) { _optimizedWaypoints = waypoints; displayRouteWithLRM(waypoints); }

        function displayRoute(waypoints, tripData) {
            if (routingControl) { routeMap.removeControl(routingControl); routingControl = null; }
            routeMap.eachLayer(function (layer) { if (!(layer instanceof L.TileLayer)) { routeMap.removeLayer(layer); } });
            if (tripData.geometry && tripData.geometry.coordinates) {
                var latlngs = tripData.geometry.coordinates.map(function (c) { return [c[1], c[0]]; });
                L.polyline(latlngs, { color: '#341F97', weight: 5, opacity: 0.8 }).addTo(routeMap);
                routeMap.fitBounds(L.latLngBounds(latlngs), { padding: [30, 30] });
            }
            $.each(waypoints, function (i, wp) {
                var icon = createNumberedIcon(i, wp.isStart, wp.isEnd);
                L.marker([wp.lat, wp.lng], { icon: icon }).bindPopup('<b>' + (i + 1) + '. ' + escapeHtml(wp.name) + '</b>').addTo(routeMap);
            });
            renderRouteStops(waypoints, tripData);
            $('#routeLoading').hide();
        }

        function displayRouteWithLRM(waypoints) {
            if (routingControl) { routeMap.removeControl(routingControl); }
            routeMap.eachLayer(function (layer) { if (!(layer instanceof L.TileLayer)) { routeMap.removeLayer(layer); } });
            var lrmWaypoints = waypoints.map(function (w) { return L.latLng(w.lat, w.lng); });
            routingControl = L.Routing.control({
                waypoints: lrmWaypoints,
                router: L.Routing.osrmv1({ serviceUrl: 'https://router.project-osrm.org/route/v1' }),
                lineOptions: { styles: [{ color: '#341F97', weight: 5, opacity: 0.8 }] },
                show: false, addWaypoints: false, fitSelectedRoutes: true,
                createMarker: function (i, wp) {
                    var point = waypoints[i];
                    var icon = createNumberedIcon(i, point ? point.isStart : false, point ? point.isEnd : false);
                    return L.marker(wp.latLng, { icon: icon }).bindPopup('<b>' + (i + 1) + '. ' + escapeHtml(point ? point.name : '') + '</b>');
                }
            }).addTo(routeMap);
            routingControl.on('routesfound', function (e) { renderRouteStopsFromLRM(waypoints, e.routes[0]); $('#routeLoading').hide(); });
            routingControl.on('routingerror', function () { $('#routeLoading').hide(); $('#routeStopsList').html('<div class="text-center text-danger p-3" style="font-size:12px;">' + app.localize('RouteCalculationFailed') + '</div>'); });
        }

        function createNumberedIcon(index, isStart, isEnd) {
            var color = isStart ? '#28a745' : (isEnd ? '#dc3545' : '#341F97');
            var label = isStart ? 'S' : (isEnd ? 'E' : (index).toString());
            return L.divIcon({
                className: 'custom-route-marker',
                html: '<div style="background:' + color + '; color:white; width:28px; height:28px; border-radius:50%; display:flex; align-items:center; justify-content:center; font-weight:700; font-size:12px; border:2px solid white; box-shadow:0 2px 6px rgba(0,0,0,0.3);">' + label + '</div>',
                iconSize: [28, 28], iconAnchor: [14, 14], popupAnchor: [0, -14]
            });
        }

        function renderRouteStops(waypoints, tripData) {
            var $list = $('#routeStopsList'); $list.empty();
            var totalDistance = 0, totalDuration = 0, legs = tripData.legs || [];
            $.each(waypoints, function (i, wp) {
                var distText = '', durText = '';
                if (i > 0 && legs[i - 1]) {
                    var legDist = (legs[i - 1].distance / 1000).toFixed(1); var legDur = Math.round(legs[i - 1].duration / 60);
                    totalDistance += legs[i - 1].distance; totalDuration += legs[i - 1].duration;
                    distText = legDist + ' km'; durText = legDur + ' min';
                }
                var numClass = wp.isStart ? 'start' : (wp.isEnd ? 'end' : '');
                $list.append('<div class="route-stop-item"><div class="route-stop-number ' + numClass + '">' + (wp.isStart ? 'S' : (wp.isEnd ? 'E' : i)) + '</div><div class="route-stop-info"><div class="stop-name">' + escapeHtml(wp.name) + '</div>' + (wp.time ? '<div class="stop-detail"><i class="fa fa-clock"></i> ' + wp.time + '</div>' : '') + '</div>' + (distText ? '<div class="route-stop-distance">' + distText + '<br/>' + durText + '</div>' : '') + '</div>');
            });
            $('#totalDistance').text((totalDistance / 1000).toFixed(1)); $('#totalDuration').text(Math.round(totalDuration / 60));
            $('#totalStops').text(waypoints.length - 2); $('#routeSummary').show(); $('#routeActions').show();
        }

        function renderRouteStopsFromLRM(waypoints, route) {
            var $list = $('#routeStopsList'); $list.empty();
            $.each(waypoints, function (i, wp) {
                var numClass = wp.isStart ? 'start' : (wp.isEnd ? 'end' : '');
                $list.append('<div class="route-stop-item"><div class="route-stop-number ' + numClass + '">' + (wp.isStart ? 'S' : (wp.isEnd ? 'E' : i)) + '</div><div class="route-stop-info"><div class="stop-name">' + escapeHtml(wp.name) + '</div>' + (wp.time ? '<div class="stop-detail"><i class="fa fa-clock"></i> ' + wp.time + '</div>' : '') + '</div></div>');
            });
            $('#totalDistance').text((route.summary.totalDistance / 1000).toFixed(1)); $('#totalDuration').text(Math.round(route.summary.totalTime / 60));
            $('#totalStops').text(waypoints.length - 2); $('#routeSummary').show(); $('#routeActions').show();
        }

        // Share functions
        function buildGoogleMapsUrl() {
            if (_optimizedWaypoints.length < 2) return '';
            var start = _optimizedWaypoints[0]; var end = _optimizedWaypoints[_optimizedWaypoints.length - 1];
            var stops = _optimizedWaypoints.slice(1, -1);
            var url = 'https://www.google.com/maps/dir/?api=1&origin=' + start.lat + ',' + start.lng + '&destination=' + end.lat + ',' + end.lng + '&travelmode=driving';
            if (stops.length > 0) { url += '&waypoints=' + stops.map(function (s) { return s.lat + ',' + s.lng; }).join('|'); }
            return url;
        }

        function buildShareText() {
            var dayLabel = $('#routeDayLabel').text();
            var text = '\ud83d\udccd *Sales Visit Route - ' + dayLabel + '*\n\n';
            $.each(_optimizedWaypoints, function (i, wp) {
                if (wp.isStart) { text += '\ud83d\udfe2 Start: ' + wp.name + '\n'; }
                else if (wp.isEnd) { text += '\ud83d\udd34 End: ' + wp.name + '\n'; }
                else { text += '\ud83d\udccc ' + i + '. ' + wp.name + (wp.time ? ' (' + wp.time + ')' : '') + '\n'; }
            });
            text += '\n\ud83d\udccf Total: ' + $('#totalDistance').text() + ' km | \u23f1 ' + $('#totalDuration').text() + ' min';
            text += '\n\n\ud83d\uddfa\ufe0f Open in Google Maps:\n' + buildGoogleMapsUrl();
            return text;
        }

        $('#shareWhatsApp').on('click', function () { window.open('https://wa.me/?text=' + encodeURIComponent(buildShareText()), '_blank'); });
        $('#shareEmail').on('click', function () { window.location.href = 'mailto:?subject=' + encodeURIComponent('Sales Visit Route - ' + $('#routeDayLabel').text()) + '&body=' + encodeURIComponent(buildShareText()); });
        $('#openGoogleMaps').on('click', function () { var url = buildGoogleMapsUrl(); if (url) { window.open(url, '_blank'); } });

        // ══════════════════════════════════════════
        // DAILY EXECUTION TAB
        // ══════════════════════════════════════════

        // When switching to execution tab, render checklist
        $('#weeklyPlanTabs a[href="#executionTab"]').on('shown.bs.tab', function () {
            renderExecutionDayButtons();
            var today = moment().format('YYYY-MM-DD');
            selectExecutionDay(today);
        });

        function renderExecutionDayButtons() {
            var $btns = $('#executionDayButtons');
            $btns.empty();
            for (var d = 0; d < 7; d++) {
                var date = moment(currentWeekStart).add(d, 'days');
                var dateStr = date.format('YYYY-MM-DD');
                var isToday = date.isSame(moment(), 'day');
                var visitCount = $('#dayBody_' + d + ' .visit-card').length;
                var cls = 'execution-day-btn' + (isToday ? ' active' : '') + (visitCount > 0 ? ' has-visits' : '');
                $btns.append(
                    '<button class="' + cls + '" data-date="' + dateStr + '" data-day-index="' + d + '">' +
                    date.format('ddd') + '<br><small>' + date.format('DD') + '</small>' +
                    '</button>'
                );
            }
        }

        $(document).on('click', '.execution-day-btn', function () {
            $('.execution-day-btn').removeClass('active');
            $(this).addClass('active');
            selectExecutionDay($(this).data('date'));
        });

        function selectExecutionDay(dateStr) {
            _selectedExecutionDay = dateStr;
            $('#executionDayLabel').text(moment(dateStr).format('dddd, DD MMM YYYY'));
            renderExecutionChecklist(dateStr);
        }

        function renderExecutionChecklist(dateStr) {
            var $list = $('#executionChecklist');
            $list.empty();

            // Find the day column matching this date
            var $dayBody = $('.day-body[data-date="' + dateStr + '"]');
            var $cards = $dayBody.find('.visit-card');

            if ($cards.length === 0) {
                $list.html(
                    '<div class="execution-empty">' +
                    '<i class="fa fa-calendar-day"></i>' +
                    app.localize('NoVisitsPlanned') +
                    '</div>'
                );
                updateExecutionProgress(0, 0);
                return;
            }

            var completed = 0;
            var unplannedCounter = 0;
            $cards.each(function () {
                var $card = $(this);
                var isCompleted = $card.hasClass('completed');
                if (isCompleted) completed++;
                var companyName = $card.data('company-name');
                var companyId = $card.data('company-id');
                var time = $card.data('time') || '';
                var notes = $card.data('notes') || '';
                var itemId = $card.data('item-id') || 0;
                var isUnplanned = $card.data('is-unplanned') === true || $card.data('is-unplanned') === 'true';

                var displayName = companyName;
                if (isUnplanned) {
                    unplannedCounter++;
                    displayName = (isCompleted && companyName) ? companyName : (app.localize('UnplannedVisit') + ' #' + unplannedCounter);
                }

                $list.append(
                    '<div class="execution-item' + (isCompleted ? ' completed' : '') + (isUnplanned ? ' unplanned' : '') + '" data-item-id="' + itemId + '" data-company-id="' + companyId + '">' +
                    '<div class="exec-status ' + (isCompleted ? 'done' : 'pending') + '">' +
                    '<i class="fa ' + (isCompleted ? 'fa-check' : 'fa-clock') + '"></i></div>' +
                    '<div class="exec-info">' +
                    '<div class="exec-company">' + escapeHtml(displayName) + '</div>' +
                    '<div class="exec-detail">' +
                    (time ? '<i class="fa fa-clock mr-1"></i>' + time + '&nbsp;&nbsp;' : '') +
                    (notes ? '<i class="fa fa-sticky-note mr-1"></i>' + escapeHtml(notes) : '') +
                    '</div></div>' +
                    '<div class="exec-actions">' +
                    (isCompleted
                        ? '<span class="badge1 badge-success"><i class="fa fa-check mr-1"></i>' + app.localize('Completed') + '</span> '
                        : '<button class="btn btn-sm btn-primary log-visit-btn" data-company-id="' + (isUnplanned ? '' : companyId) + '" data-date="' + dateStr + '" data-item-id="' + itemId + '" data-is-unplanned="' + isUnplanned + '">' +
                          '<i class="fa fa-pen mr-1"></i>' + app.localize('LogVisit') + '</button> ') +
                    '<button class="btn btn-sm btn-outline-primary edit-visit-btn ml-1" data-company-id="' + companyId + '" data-date="' + dateStr + '" data-item-id="' + itemId + '" style="font-size:11px; padding:2px 8px;">' +
                    '<i class="fa fa-pen mr-1"></i>' + app.localize('Edit') + '</button>' +
                    '</div></div>'
                );
            });

            updateExecutionProgress(completed, $cards.length);
        }

        function updateExecutionProgress(completed, total) {
            var pct = total > 0 ? Math.round((completed / total) * 100) : 0;
            $('#executionProgress').css('width', pct + '%');
            $('#executionProgressText').text(completed + '/' + total + ' ' + app.localize('Completed'));
        }

        function updateExecutionChecklist() {
            if (_selectedExecutionDay) {
                renderExecutionChecklist(_selectedExecutionDay);
            }
        }

        // Add Unplanned Visit button → open SalesVisits modal with only date pre-filled
        $('#addUnplannedVisitBtn').on('click', function () {
            var visitDate = _selectedExecutionDay || moment().format('YYYY-MM-DD');
            _pendingPlanItemId = null;
            _pendingVisitCard = null;
            _createOrEditVisitModal.open({ visitDate: visitDate });
        });

        // Log Visit button click in execution tab → open SalesVisits modal
        $(document).on('click', '.log-visit-btn', function (e) {
            e.stopPropagation();
            var companyId = $(this).data('company-id');
            var visitDate = $(this).data('date');
            var itemId = $(this).data('item-id');
            var isUnplanned = $(this).data('is-unplanned') === true || $(this).data('is-unplanned') === 'true';
            _pendingPlanItemId = itemId;
            _pendingVisitCard = $('.visit-card[data-item-id="' + itemId + '"]').first();

            if (isUnplanned) {
                // Unplanned visit → open modal WITHOUT pre-selected company
                _createOrEditVisitModal.open({ visitDate: visitDate });
            } else {
                _createOrEditVisitModal.open({ salesCompanyId: companyId, visitDate: visitDate });
            }
        });

        // Edit completed visit → find existing visit and open modal for editing
        $(document).on('click', '.edit-visit-btn', function (e) {
            e.stopPropagation();
            var $btn = $(this);
            var companyId = $btn.data('company-id');
            var visitDate = $btn.data('date');
            $btn.prop('disabled', true);
            _salesVisitsService.getVisitIdByCompanyAndDate(companyId, visitDate).done(function (visitId) {
                if (visitId) {
                    _createOrEditVisitModal.open({ id: visitId });
                } else {
                    // No visit found, open as new with company pre-filled
                    _createOrEditVisitModal.open({ salesCompanyId: companyId, visitDate: visitDate });
                }
            }).always(function () {
                $btn.prop('disabled', false);
            });
        });

        // ══════════════════════════════════════════
        // INITIAL LOAD
        // ══════════════════════════════════════════
        arrangeFilters('sector');
        updateWeekLabel();
        renderWeeklyGrid([]);
        loadSavedPlansList();

        // Auto-load plan if planId is passed via URL (e.g. from Execution Hub Edit)
        var urlParams = new URLSearchParams(window.location.search);
        var urlPlanId = urlParams.get('planId');
        if (urlPlanId) {
            currentPlanId = parseInt(urlPlanId);
            loadPlanForWeek(currentWeekStart);
        }

        // ══════════════════════════════════════════
        // UNSAVED CHANGES GUARD
        // ══════════════════════════════════════════

        // Browser back/close/refresh guard
        $(window).on('beforeunload', function () {
            if (_hasPendingChanges) {
                return app.localize('UnsavedChangesWarning');
            }
        });

        // In-page link navigation guard (Home button, sidebar links, etc.)
        $(document).on('click', 'a[href]', function (e) {
            if (!_hasPendingChanges) return;

            var href = $(this).attr('href');
            // Skip anchors, javascript: links, and tab links
            if (!href || href === '#' || href.indexOf('#') === 0 || href.indexOf('javascript:') === 0) return;

            e.preventDefault();
            var targetUrl = href;

            abp.message.confirm(
                app.localize('UnsavedChangesMessage'),
                app.localize('UnsavedChanges'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        // Save first, then navigate
                        var planName = $('#planName').val();
                        if (!planName || !planName.trim()) {
                            var $panel = $('#planSetupBody');
                            if (!$panel.hasClass('show')) {
                                $panel.collapse('show');
                            }
                            $('#planName').addClass('is-invalid').focus();
                            abp.message.warn(app.localize('PleaseEnterPlanName'));
                            return;
                        }
                        var allItems = collectAllCacheItems();
                        if (allItems.length === 0) {
                            _hasPendingChanges = false;
                            window.location.href = targetUrl;
                            return;
                        }
                        var planStartStr2 = moment(planRangeStart).format('YYYY-MM-DDTHH:mm:ss') + 'Z';
                        var planEndStr2 = moment(planRangeEnd).format('YYYY-MM-DDTHH:mm:ss') + 'Z';

                        abp.ui.setBusy();
                        _salesWeeklyPlansService.saveWeeklyPlanItems({
                            startDate: planStartStr2,
                            endDate: planEndStr2,
                            planId: currentPlanId,
                            planName: planName.trim(),
                            filterContext: JSON.stringify(buildFilterContext()),
                            notes: '',
                            items: allItems
                        }).done(function () {
                            _hasPendingChanges = false;
                            abp.notify.success(app.localize('SavedSuccessfully'));
                            window.location.href = targetUrl;
                        }).always(function () {
                            abp.ui.clearBusy();
                        });
                    } else {
                        // Navigate without saving
                        _hasPendingChanges = false;
                        window.location.href = targetUrl;
                    }
                }
            );
        });

    });
})();
