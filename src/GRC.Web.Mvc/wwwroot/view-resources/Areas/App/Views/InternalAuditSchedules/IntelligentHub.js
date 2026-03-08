(function () {
    var auditHub = (function () {

        // ── State ──
        var _selectedScheduleId = null;
        var _selectedAudit = null;
        var _filterData = null;
        var _audits = [];

        // ── DOM References ──
        var $yearFilter = $('#hubYearFilter');
        var $quarterFilter = $('#hubQuarterFilter');
        var $departmentFilter = $('#hubDepartmentFilter');
        var $auditTypeFilter = $('#hubAuditTypeFilter');
        var $searchInput = $('#hubSearchInput');
        var $auditList = $('#hubAuditList');
        var $selectionPanel = $('#hubSelectionPanel');
        var $headerBanner = $('#hubSelectionBanner');
        var $analysisResult = $('#hubAnalysisResult');
        var $analysisTitle = $('#hubAnalysisTitle');
        var $contentTitle = $('#hubContentTitle');
        var $contentSubtitle = $('#hubContentSubtitle');
        var $hubOptions = $('.hub-option');
        var $mobileOverlay = $('#hubMobileOverlay');

        // ── Helpers ──

        function formatDate(dateStr) {
            if (!dateStr) return '—';
            var d = moment(dateStr);
            return d.isValid() ? d.format('MMM DD, YYYY') : '—';
        }

        function formatShortDate(dateStr) {
            if (!dateStr) return '—';
            var d = moment(dateStr);
            return d.isValid() ? d.format('DD MMM YYYY') : '—';
        }

        function escapeHtml(text) {
            if (!text) return '';
            return $('<span/>').text(text).html();
        }

        function getStatusBadgeClass(status) {
            switch (status) {
                case 0: return 'badge-secondary';
                case 1: return 'badge-primary';
                case 2: return 'badge-info';
                case 3: return 'badge-success';
                case 4: return 'badge-danger';
                case 5: return 'badge-warning';
                default: return 'badge-secondary';
            }
        }

        function getStatusColor(status) {
            switch (status) {
                case 0: return '#6c757d';
                case 1: return '#007bff';
                case 2: return '#17a2b8';
                case 3: return '#28a745';
                case 4: return '#dc3545';
                case 5: return '#ffc107';
                default: return '#6c757d';
            }
        }

        function getRiskBadgeClass(riskLevel) {
            if (!riskLevel) return 'badge-secondary';
            var level = riskLevel.toLowerCase();
            if (level === 'high' || level === 'critical') return 'badge-danger';
            if (level === 'medium' || level === 'moderate') return 'badge-warning';
            if (level === 'low') return 'badge-success';
            return 'badge-info';
        }

        function getClassificationBadgeClass(classificationId) {
            switch (classificationId) {
                case 1: return 'badge-danger';   // Major
                case 2: return 'badge-warning';  // Minor
                case 3: return 'badge-info';     // Observation
                default: return 'badge-secondary';
            }
        }

        function showLoading(container) {
            $(container).html(
                '<div class="text-center py-5">' +
                '  <div class="spinner-border text-primary" role="status">' +
                '    <span class="sr-only">Loading...</span>' +
                '  </div>' +
                '  <p class="mt-2 text-muted">Loading data...</p>' +
                '</div>'
            );
        }

        function showEmpty(container, message) {
            $(container).html(
                '<div class="text-center py-5">' +
                '  <i class="fal fa-inbox fa-3x text-muted mb-3 d-block"></i>' +
                '  <p class="text-muted">' + escapeHtml(message || 'No data available.') + '</p>' +
                '</div>'
            );
        }

        function buildProgressBar(percent, size) {
            var pct = Math.round(percent || 0);
            var colorClass = pct >= 75 ? 'bg-success' : (pct >= 50 ? 'bg-info' : (pct >= 25 ? 'bg-warning' : 'bg-danger'));
            var height = size === 'sm' ? 'height: 6px;' : (size === 'lg' ? 'height: 20px;' : 'height: 12px;');
            return '<div class="progress" style="' + height + '">' +
                   '  <div class="progress-bar ' + colorClass + '" role="progressbar" style="width: ' + pct + '%" aria-valuenow="' + pct + '" aria-valuemin="0" aria-valuemax="100">' +
                   (size !== 'sm' ? pct + '%' : '') +
                   '  </div>' +
                   '</div>';
        }

        function buildStatCard(icon, label, value, colorClass) {
            return '<div class="col-md-3 col-sm-6 mb-3">' +
                   '  <div class="card border-0 shadow-sm h-100">' +
                   '    <div class="card-body text-center p-3">' +
                   '      <div class="rounded-circle d-inline-flex align-items-center justify-content-center mb-2" style="width:48px;height:48px;background:' + (colorClass || '#e9ecef') + '20;">' +
                   '        <i class="' + escapeHtml(icon) + ' fa-lg" style="color:' + (colorClass || '#6c757d') + ';"></i>' +
                   '      </div>' +
                   '      <h3 class="mb-0 font-weight-bold">' + escapeHtml(String(value != null ? value : '—')) + '</h3>' +
                   '      <small class="text-muted">' + escapeHtml(label) + '</small>' +
                   '    </div>' +
                   '  </div>' +
                   '</div>';
        }

        // ── AJAX Helper ──

        function ajaxGet(url, params, callback) {
            $.ajax({
                url: abp.appPath + url,
                type: 'GET',
                data: params || {},
                success: function (response) {
                    if (response && response.success !== false) {
                        callback(response.data || response.result || response);
                    } else {
                        abp.notify.error('Failed to load data.');
                    }
                },
                error: function () {
                    abp.notify.error('An error occurred while loading data.');
                }
            });
        }

        // ══════════════════════════════════════════
        // INITIALIZATION
        // ══════════════════════════════════════════

        function init() {
            loadFilterData();
            bindEvents();
        }

        function bindEvents() {
            // Filter changes
            $yearFilter.on('change', onFilterChange);
            $quarterFilter.on('change', onFilterChange);
            $departmentFilter.on('change', onFilterChange);
            $auditTypeFilter.on('change', onFilterChange);

            // Search
            var searchTimeout = null;
            $searchInput.on('keyup', function () {
                clearTimeout(searchTimeout);
                searchTimeout = setTimeout(function () {
                    loadAuditList();
                }, 400);
            });

            // Hub options
            $hubOptions.on('click', function () {
                var option = $(this).data('option');
                $hubOptions.removeClass('active');
                $(this).addClass('active');
                onHubOptionSelected(option);
            });

            // Mobile toggle
            $mobileHubToggle.on('click', function () {
                $hubSidebar.toggleClass('show');
            });
        }

        // ══════════════════════════════════════════
        // FILTERS
        // ══════════════════════════════════════════

        function loadFilterData() {
            ajaxGet('App/InternalAuditSchedules/GetAuditHubFilterData', null, function (data) {
                _filterData = data;
                populateDropdown($yearFilter, data.years, 'value', 'text', 'All Years');
                populateDropdown($quarterFilter, data.quarters, 'value', 'text', 'All Quarters');
                populateDropdown($departmentFilter, data.departments, 'id', 'displayName', 'All Departments');
                populateDropdown($auditTypeFilter, data.auditTypes, 'value', 'text', 'All Audit Types');
                loadAuditList();
            });
        }

        function populateDropdown($select, items, valueProp, textProp, placeholder) {
            $select.empty();
            $select.append('<option value="">' + escapeHtml(placeholder) + '</option>');
            if (items && items.length) {
                for (var i = 0; i < items.length; i++) {
                    $select.append('<option value="' + escapeHtml(String(items[i][valueProp])) + '">' + escapeHtml(items[i][textProp]) + '</option>');
                }
            }
        }

        function onFilterChange() {
            loadAuditList();
        }

        function getFilterParams() {
            return {
                year: $yearFilter.val() || '',
                quarter: $quarterFilter.val() || '',
                departmentId: $departmentFilter.val() || '',
                auditTypeId: $auditTypeFilter.val() || '',
                searchText: $searchInput.val() || ''
            };
        }

        // ══════════════════════════════════════════
        // AUDIT LIST
        // ══════════════════════════════════════════

        function loadAuditList() {
            showLoading($auditList);
            ajaxGet('App/InternalAuditSchedules/GetAuditHubList', getFilterParams(), function (data) {
                _audits = data || [];
                renderAuditList(_audits);
            });
        }

        function renderAuditList(audits) {
            if (!audits || audits.length === 0) {
                showEmpty($auditList, 'No audits found matching your criteria.');
                return;
            }

            var html = '';
            for (var i = 0; i < audits.length; i++) {
                var a = audits[i];
                var isSelected = _selectedScheduleId && _selectedScheduleId === a.scheduleId;
                html += '<div class="audit-list-item p-3 mb-2 rounded border ' + (isSelected ? 'border-primary bg-light active' : '') + '" ' +
                        'data-schedule-id="' + a.scheduleId + '" style="cursor:pointer;">' +
                        '  <div class="d-flex align-items-start">' +
                        '    <div class="mr-3">' +
                        '      <div class="rounded-circle d-flex align-items-center justify-content-center" style="width:40px;height:40px;background:' + getStatusColor(a.status) + '20;">' +
                        '        <i class="' + escapeHtml(a.iconClass || 'fal fa-clipboard-check') + '" style="color:' + getStatusColor(a.status) + ';"></i>' +
                        '      </div>' +
                        '    </div>' +
                        '    <div class="flex-grow-1 min-w-0">' +
                        '      <div class="d-flex justify-content-between align-items-start mb-1">' +
                        '        <h6 class="mb-0 text-truncate font-weight-bold" title="' + escapeHtml(a.auditName) + '">' + escapeHtml(a.auditName) + '</h6>' +
                        '        <span class="badge ' + getStatusBadgeClass(a.status) + ' ml-2 flex-shrink-0">' + escapeHtml(a.statusName) + '</span>' +
                        '      </div>' +
                        '      <div class="small text-muted">' +
                        '        <span class="mr-2"><i class="fal fa-hashtag mr-1"></i>' + escapeHtml(a.auditCode) + '</span>' +
                        '        <span><i class="fal fa-calendar mr-1"></i>' + formatDate(a.date) + '</span>' +
                        '      </div>' +
                        '      <div class="small text-muted mt-1">' +
                        '        <span class="mr-2"><i class="fal fa-tag mr-1"></i>' + escapeHtml(a.auditTypeName) + '</span>' +
                        (a.leadAuditor ? '<span><i class="fal fa-user mr-1"></i>' + escapeHtml(a.leadAuditor) + '</span>' : '') +
                        '      </div>';

                if (a.progress != null) {
                    html += '      <div class="mt-2">' + buildProgressBar(a.progress, 'sm') + '</div>';
                }

                html += '    </div>' +
                        '  </div>' +
                        '</div>';
            }

            $auditList.html(html);

            // Bind click
            $auditList.find('.audit-list-item').on('click', function () {
                var scheduleId = $(this).data('schedule-id');
                selectAudit(scheduleId);
            });
        }

        // ══════════════════════════════════════════
        // AUDIT SELECTION
        // ══════════════════════════════════════════

        function selectAudit(scheduleId) {
            _selectedScheduleId = scheduleId;

            // Highlight selected item
            $auditList.find('.audit-list-item').removeClass('border-primary bg-light active');
            $auditList.find('.audit-list-item[data-schedule-id="' + scheduleId + '"]').addClass('border-primary bg-light active');

            // Load selection details
            showLoading($selectionPanel);
            ajaxGet('App/InternalAuditSchedules/GetAuditHubSelection', { scheduleId: scheduleId }, function (data) {
                _selectedAudit = data;
                renderSelectionPanel(data);
                renderHeaderBanner(data);

                // Auto-load summary
                $hubOptions.removeClass('active');
                $hubOptions.filter('[data-option="summary"]').addClass('active');
                onHubOptionSelected('summary');
            });

            // Close mobile sidebar
            $hubSidebar.removeClass('show');
        }

        function renderSelectionPanel(data) {
            if (!data) {
                showEmpty($selectionPanel, 'Select an audit to view details.');
                return;
            }

            var html = '<div class="selection-info">' +
                       '  <h5 class="font-weight-bold mb-2">' + escapeHtml(data.auditName) + '</h5>' +
                       '  <span class="badge ' + getStatusBadgeClass(data.status) + ' mb-3">' + escapeHtml(data.statusName) + '</span>';

            if (data.progress != null) {
                html += '  <div class="mb-3">' +
                        '    <small class="text-muted d-block mb-1">Progress: ' + Math.round(data.progress) + '%</small>' +
                        buildProgressBar(data.progress) +
                        '  </div>';
            }

            html += '  <table class="table table-sm table-borderless mb-0 small">' +
                    '    <tbody>' +
                    '      <tr><td class="text-muted" style="width:110px;"><i class="fal fa-hashtag mr-1"></i>Code</td><td class="font-weight-bold">' + escapeHtml(data.auditCode) + '</td></tr>' +
                    '      <tr><td class="text-muted"><i class="fal fa-tag mr-1"></i>Type</td><td>' + escapeHtml(data.auditTypeName) + '</td></tr>' +
                    '      <tr><td class="text-muted"><i class="fal fa-building mr-1"></i>Departments</td><td>' + escapeHtml(data.departmentNames) + '</td></tr>' +
                    '      <tr><td class="text-muted"><i class="fal fa-user mr-1"></i>Lead Auditor</td><td>' + escapeHtml(data.leadAuditor) + '</td></tr>' +
                    '      <tr><td class="text-muted"><i class="fal fa-calendar mr-1"></i>Date</td><td>' + formatDate(data.date) + '</td></tr>';

            if (data.startDate) {
                html += '      <tr><td class="text-muted"><i class="fal fa-play mr-1"></i>Start</td><td>' + formatDate(data.startDate) + '</td></tr>';
            }
            if (data.endDate) {
                html += '      <tr><td class="text-muted"><i class="fal fa-stop mr-1"></i>End</td><td>' + formatDate(data.endDate) + '</td></tr>';
            }
            if (data.manDays) {
                html += '      <tr><td class="text-muted"><i class="fal fa-clock mr-1"></i>Man-Days</td><td>' + data.manDays + '</td></tr>';
            }
            if (data.auditLocation) {
                html += '      <tr><td class="text-muted"><i class="fal fa-map-marker mr-1"></i>Location</td><td>' + escapeHtml(data.auditLocation) + '</td></tr>';
            }
            if (data.criteriaNames) {
                html += '      <tr><td class="text-muted"><i class="fal fa-list mr-1"></i>Criteria</td><td>' + escapeHtml(data.criteriaNames) + '</td></tr>';
            }

            html += '    </tbody>' +
                    '  </table>' +
                    '</div>';

            $selectionPanel.html(html);
        }

        function renderHeaderBanner(data) {
            if (!data) {
                $headerBanner.html('');
                return;
            }

            var html = '<div class="d-flex align-items-center flex-wrap">' +
                       '  <div class="mr-4">' +
                       '    <h4 class="mb-0 font-weight-bold">' + escapeHtml(data.auditName) + '</h4>' +
                       '    <small class="text-muted">' + escapeHtml(data.auditCode) + ' | ' + escapeHtml(data.auditTypeName) + '</small>' +
                       '  </div>' +
                       '  <div class="ml-auto d-flex align-items-center">' +
                       '    <span class="badge ' + getStatusBadgeClass(data.status) + ' mr-3 px-3 py-2">' + escapeHtml(data.statusName) + '</span>';

            if (data.progress != null) {
                html += '    <div style="width:150px;">' +
                        '      <small class="text-muted">' + Math.round(data.progress) + '%</small>' +
                        buildProgressBar(data.progress, 'sm') +
                        '    </div>';
            }

            html += '  </div>' +
                    '</div>';

            $headerBanner.html(html);
        }

        // ══════════════════════════════════════════
        // HUB OPTIONS ROUTER
        // ══════════════════════════════════════════

        function onHubOptionSelected(option) {
            if (!_selectedScheduleId) {
                showEmpty($analysisResult, 'Please select an audit from the list to begin analysis.');
                return;
            }

            showLoading($analysisResult);
            var params = { scheduleId: _selectedScheduleId };

            switch (option) {
                case 'summary':
                    ajaxGet('App/InternalAuditSchedules/GetAuditHubSummary', params, renderSummary);
                    break;
                case 'stats':
                    ajaxGet('App/InternalAuditSchedules/GetAuditHubStats', params, renderStats);
                    break;
                case 'team':
                    ajaxGet('App/InternalAuditSchedules/GetAuditHubTeam', params, renderTeam);
                    break;
                case 'nonconformities':
                    ajaxGet('App/InternalAuditSchedules/GetAuditHubNonconformities', params, renderNonconformities);
                    break;
                case 'ofis':
                    ajaxGet('App/InternalAuditSchedules/GetAuditHubOFIs', params, renderOFIs);
                    break;
                case 'maturity':
                    ajaxGet('App/InternalAuditSchedules/GetAuditHubMaturity', params, renderMaturity);
                    break;
                case 'risk':
                    ajaxGet('App/InternalAuditSchedules/GetAuditHubRisk', params, renderRisk);
                    break;
                case 'recommendations':
                    ajaxGet('App/InternalAuditSchedules/GetAuditHubRecommendations', params, renderRecommendations);
                    break;
                case 'timeline':
                    ajaxGet('App/InternalAuditSchedules/GetAuditHubTimeline', params, renderTimeline);
                    break;
                case 'compare':
                    ajaxGet('App/InternalAuditSchedules/GetAuditHubCompare', params, renderCompare);
                    break;
                default:
                    showEmpty($analysisResult, 'Unknown analysis option.');
                    break;
            }
        }

        // ══════════════════════════════════════════
        // RENDER: SUMMARY
        // ══════════════════════════════════════════

        function renderSummary(data) {
            if (!data) { showEmpty($analysisResult, 'No summary data available.'); return; }

            var html = '<div class="audit-hub-section">' +
                       '  <h5 class="font-weight-bold mb-4"><i class="fal fa-file-alt mr-2"></i>Audit Summary</h5>';

            // Stat cards row
            html += '  <div class="row mb-4">' +
                    buildStatCard('fal fa-exclamation-triangle', 'Total Findings', data.totalFindings, '#dc3545') +
                    buildStatCard('fal fa-times-circle', 'Major', data.majorFindings, '#dc3545') +
                    buildStatCard('fal fa-exclamation-circle', 'Minor', data.minorFindings, '#ffc107') +
                    buildStatCard('fal fa-check-circle', 'Compliance', (data.compliancePercent != null ? Math.round(data.compliancePercent) + '%' : '—'), '#28a745') +
                    '  </div>';

            // Findings breakdown
            html += '  <div class="row mb-4">' +
                    '    <div class="col-md-6">' +
                    '      <div class="card shadow-sm border-0 h-100">' +
                    '        <div class="card-header bg-white border-bottom"><h6 class="mb-0 font-weight-bold">Findings Status</h6></div>' +
                    '        <div class="card-body">' +
                    '          <div class="d-flex justify-content-between mb-2"><span>Open</span><span class="badge badge-danger">' + (data.openFindings || 0) + '</span></div>' +
                    '          <div class="d-flex justify-content-between mb-2"><span>Closed</span><span class="badge badge-success">' + (data.closedFindings || 0) + '</span></div>' +
                    '          <div class="d-flex justify-content-between"><span>Total</span><span class="badge badge-primary">' + (data.totalFindings || 0) + '</span></div>' +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    '    <div class="col-md-6">' +
                    '      <div class="card shadow-sm border-0 h-100">' +
                    '        <div class="card-header bg-white border-bottom"><h6 class="mb-0 font-weight-bold">Checklist Status</h6></div>' +
                    '        <div class="card-body">' +
                    '          <div class="d-flex justify-content-between mb-2"><span>Total Questions</span><span class="font-weight-bold">' + (data.totalQuestions || 0) + '</span></div>' +
                    '          <div class="d-flex justify-content-between mb-2"><span class="text-success">Compliant</span><span>' + (data.compliantCount || 0) + '</span></div>' +
                    '          <div class="d-flex justify-content-between mb-2"><span class="text-danger">Non-Compliant</span><span>' + (data.nonCompliantCount || 0) + '</span></div>' +
                    '          <div class="d-flex justify-content-between mb-2"><span class="text-info">Not Applicable</span><span>' + (data.notApplicableCount || 0) + '</span></div>' +
                    '          <div class="d-flex justify-content-between"><span class="text-warning">Not Audited</span><span>' + (data.notAuditedCount || 0) + '</span></div>' +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    '  </div>';

            // Compliance bar
            if (data.compliancePercent != null) {
                html += '  <div class="card shadow-sm border-0 mb-4">' +
                        '    <div class="card-body">' +
                        '      <h6 class="font-weight-bold mb-3">Overall Compliance</h6>' +
                        buildProgressBar(data.compliancePercent, 'lg') +
                        '    </div>' +
                        '  </div>';
            }

            // Audit details
            html += '  <div class="card shadow-sm border-0 mb-4">' +
                    '    <div class="card-header bg-white border-bottom"><h6 class="mb-0 font-weight-bold">Audit Details</h6></div>' +
                    '    <div class="card-body">' +
                    '      <table class="table table-sm table-borderless">' +
                    '        <tbody>' +
                    '          <tr><td class="text-muted" style="width:180px;">Audit Type</td><td>' + escapeHtml(data.auditType) + '</td></tr>' +
                    '          <tr><td class="text-muted">Lead Auditor</td><td>' + escapeHtml(data.leadAuditor) + '</td></tr>' +
                    '          <tr><td class="text-muted">Departments</td><td>' + escapeHtml(data.departmentNames) + '</td></tr>' +
                    '          <tr><td class="text-muted">Criteria</td><td>' + escapeHtml(data.criteriaNames) + '</td></tr>' +
                    '          <tr><td class="text-muted">Date</td><td>' + formatDate(data.date) + '</td></tr>' +
                    '          <tr><td class="text-muted">Start - End</td><td>' + formatDate(data.startDate) + ' - ' + formatDate(data.endDate) + '</td></tr>' +
                    '          <tr><td class="text-muted">Man-Days</td><td>' + (data.manDays || '—') + '</td></tr>' +
                    '          <tr><td class="text-muted">Status</td><td><span class="badge ' + getStatusBadgeClass(data.status) + '">' + escapeHtml(data.statusName) + '</span></td></tr>';

            if (data.progress != null) {
                html += '          <tr><td class="text-muted">Progress</td><td>' + buildProgressBar(data.progress) + '</td></tr>';
            }

            html += '        </tbody>' +
                    '      </table>' +
                    '    </div>' +
                    '  </div>';

            // Purpose / Objective / Summary / Observation
            if (data.auditPurpose || data.auditObjective || data.auditSummary || data.observation) {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-header bg-white border-bottom"><h6 class="mb-0 font-weight-bold">Narrative</h6></div>' +
                        '    <div class="card-body">';

                if (data.auditPurpose) {
                    html += '<div class="mb-3"><h6 class="font-weight-bold text-muted small text-uppercase">Purpose</h6><p>' + escapeHtml(data.auditPurpose) + '</p></div>';
                }
                if (data.auditObjective) {
                    html += '<div class="mb-3"><h6 class="font-weight-bold text-muted small text-uppercase">Objective</h6><p>' + escapeHtml(data.auditObjective) + '</p></div>';
                }
                if (data.auditSummary) {
                    html += '<div class="mb-3"><h6 class="font-weight-bold text-muted small text-uppercase">Summary</h6><p>' + escapeHtml(data.auditSummary) + '</p></div>';
                }
                if (data.observation) {
                    html += '<div><h6 class="font-weight-bold text-muted small text-uppercase">Observation</h6><p>' + escapeHtml(data.observation) + '</p></div>';
                }

                html += '    </div>' +
                        '  </div>';
            }

            html += '</div>';
            $analysisResult.html(html);
        }

        // ══════════════════════════════════════════
        // RENDER: STATS
        // ══════════════════════════════════════════

        function renderStats(data) {
            if (!data) { showEmpty($analysisResult, 'No statistics available.'); return; }

            var html = '<div class="audit-hub-section">' +
                       '  <h5 class="font-weight-bold mb-4"><i class="fal fa-chart-bar mr-2"></i>Audit Statistics - ' + escapeHtml(data.auditName) + '</h5>';

            // Key metrics
            html += '  <div class="row mb-4">' +
                    buildStatCard('fal fa-exclamation-triangle', 'Total Findings', data.totalFindings, '#dc3545') +
                    buildStatCard('fal fa-check-double', 'Compliance', (data.compliancePercent != null ? Math.round(data.compliancePercent) + '%' : '—'), '#28a745') +
                    buildStatCard('fal fa-users', 'Team Size', data.teamSize, '#007bff') +
                    buildStatCard('fal fa-tachometer-alt', 'Progress', (data.progress != null ? Math.round(data.progress) + '%' : '—'), '#17a2b8') +
                    '  </div>';

            // Second row of stats
            html += '  <div class="row mb-4">' +
                    buildStatCard('fal fa-times-circle', 'Major Findings', data.majorFindings, '#dc3545') +
                    buildStatCard('fal fa-exclamation-circle', 'Minor Findings', data.minorFindings, '#ffc107') +
                    buildStatCard('fal fa-folder-open', 'Open Findings', data.openFindings, '#fd7e14') +
                    buildStatCard('fal fa-folder', 'Closed Findings', data.closedFindings, '#28a745') +
                    '  </div>';

            // Detailed breakdown
            html += '  <div class="row">' +
                    '    <div class="col-md-6 mb-4">' +
                    '      <div class="card shadow-sm border-0 h-100">' +
                    '        <div class="card-header bg-white border-bottom"><h6 class="mb-0 font-weight-bold"><i class="fal fa-clipboard-check mr-2"></i>Checklist Analysis</h6></div>' +
                    '        <div class="card-body">' +
                    '          <div class="mb-3">' +
                    '            <div class="d-flex justify-content-between mb-1"><span>Total Questions</span><strong>' + (data.totalQuestions || 0) + '</strong></div>' +
                    '            <div class="d-flex justify-content-between mb-1"><span>Answered</span><strong>' + (data.answeredQuestions || 0) + '</strong></div>' +
                    '          </div>' +
                    '          <hr/>' +
                    '          <div class="mb-2"><div class="d-flex justify-content-between mb-1"><span>Compliant</span><span class="text-success font-weight-bold">' + (data.compliantCount || 0) + '</span></div>' +
                    buildProgressBar(data.totalQuestions ? (data.compliantCount / data.totalQuestions * 100) : 0, 'sm') +
                    '          </div>' +
                    '          <div class="mb-2"><div class="d-flex justify-content-between mb-1"><span>Non-Compliant</span><span class="text-danger font-weight-bold">' + (data.nonCompliantCount || 0) + '</span></div>' +
                    buildProgressBar(data.totalQuestions ? (data.nonCompliantCount / data.totalQuestions * 100) : 0, 'sm') +
                    '          </div>' +
                    '          <div class="mb-2"><div class="d-flex justify-content-between mb-1"><span>Not Applicable</span><span class="text-info font-weight-bold">' + (data.notApplicableCount || 0) + '</span></div>' +
                    buildProgressBar(data.totalQuestions ? (data.notApplicableCount / data.totalQuestions * 100) : 0, 'sm') +
                    '          </div>' +
                    '          <div class="mb-2"><div class="d-flex justify-content-between mb-1"><span>Not Audited</span><span class="text-warning font-weight-bold">' + (data.notAuditedCount || 0) + '</span></div>' +
                    buildProgressBar(data.totalQuestions ? (data.notAuditedCount / data.totalQuestions * 100) : 0, 'sm') +
                    '          </div>' +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    '    <div class="col-md-6 mb-4">' +
                    '      <div class="card shadow-sm border-0 h-100">' +
                    '        <div class="card-header bg-white border-bottom"><h6 class="mb-0 font-weight-bold"><i class="fal fa-tasks mr-2"></i>Activity Overview</h6></div>' +
                    '        <div class="card-body">' +
                    '          <div class="d-flex justify-content-between mb-3"><span>Total Activities</span><strong>' + (data.totalActivities || 0) + '</strong></div>' +
                    '          <div class="d-flex justify-content-between mb-3"><span>Completed Activities</span><strong>' + (data.completedActivities || 0) + '</strong></div>' +
                    '          <div class="d-flex justify-content-between mb-3"><span>In-Progress Findings</span><span class="badge badge-info">' + (data.inProgressFindings || 0) + '</span></div>' +
                    '          <div class="d-flex justify-content-between mb-3"><span>Man-Days</span><strong>' + (data.manDays || '—') + '</strong></div>' +
                    '          <hr/>' +
                    '          <h6 class="font-weight-bold mb-2">Overall Progress</h6>' +
                    buildProgressBar(data.progress, 'lg') +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    '  </div>';

            html += '</div>';
            $analysisResult.html(html);
        }

        // ══════════════════════════════════════════
        // RENDER: TEAM
        // ══════════════════════════════════════════

        function renderTeam(data) {
            if (!data) { showEmpty($analysisResult, 'No team data available.'); return; }

            var html = '<div class="audit-hub-section">' +
                       '  <h5 class="font-weight-bold mb-4"><i class="fal fa-users mr-2"></i>Audit Team - ' + escapeHtml(data.auditName) + '</h5>';

            // Team stats
            html += '  <div class="row mb-4">' +
                    buildStatCard('fal fa-users', 'Total Members', data.totalMembers, '#007bff') +
                    buildStatCard('fal fa-user-shield', 'Auditors', data.auditorCount, '#28a745') +
                    buildStatCard('fal fa-user-friends', 'Team Members', data.teamCount, '#17a2b8') +
                    buildStatCard('fal fa-user-tie', 'Lead Auditor', data.leadAuditor || '—', '#6f42c1') +
                    '  </div>';

            // Audit info
            html += '  <div class="card shadow-sm border-0 mb-4">' +
                    '    <div class="card-body">' +
                    '      <div class="row">' +
                    '        <div class="col-md-6"><strong>Audit:</strong> ' + escapeHtml(data.auditName) + '</div>' +
                    '        <div class="col-md-3"><strong>Lead:</strong> ' + escapeHtml(data.leadAuditor) + '</div>' +
                    '        <div class="col-md-3"><strong>Date:</strong> ' + formatDate(data.auditDate) + '</div>' +
                    '      </div>' +
                    '    </div>' +
                    '  </div>';

            // Team members table
            if (data.teamMembers && data.teamMembers.length > 0) {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-header bg-white border-bottom">' +
                        '      <h6 class="mb-0 font-weight-bold">Team Members (' + data.teamMembers.length + ')</h6>' +
                        '    </div>' +
                        '    <div class="card-body p-0">' +
                        '      <div class="table-responsive">' +
                        '        <table class="table table-hover mb-0">' +
                        '          <thead class="thead-light">' +
                        '            <tr>' +
                        '              <th style="width:40px;">#</th>' +
                        '              <th>Name</th>' +
                        '              <th>Role</th>' +
                        '              <th>Department</th>' +
                        '              <th>Email</th>' +
                        '            </tr>' +
                        '          </thead>' +
                        '          <tbody>';

                for (var i = 0; i < data.teamMembers.length; i++) {
                    var m = data.teamMembers[i];
                    var roleClass = (m.role && m.role.toLowerCase().indexOf('lead') >= 0) ? 'badge-primary' : 'badge-secondary';
                    html += '            <tr>' +
                            '              <td>' + (i + 1) + '</td>' +
                            '              <td>' +
                            '                <div class="d-flex align-items-center">' +
                            '                  <div class="rounded-circle bg-primary text-white d-flex align-items-center justify-content-center mr-2" style="width:32px;height:32px;font-size:12px;">' +
                            escapeHtml((m.name || '?').charAt(0).toUpperCase()) +
                            '                  </div>' +
                            '                  <span class="font-weight-bold">' + escapeHtml(m.name) + '</span>' +
                            '                </div>' +
                            '              </td>' +
                            '              <td><span class="badge ' + roleClass + '">' + escapeHtml(m.role) + '</span></td>' +
                            '              <td>' + escapeHtml(m.department) + '</td>' +
                            '              <td><a href="mailto:' + escapeHtml(m.email) + '" class="text-primary">' + escapeHtml(m.email) + '</a></td>' +
                            '            </tr>';
                }

                html += '          </tbody>' +
                        '        </table>' +
                        '      </div>' +
                        '    </div>' +
                        '  </div>';
            } else {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-body text-center text-muted py-4">' +
                        '      <i class="fal fa-user-slash fa-2x mb-2 d-block"></i>No team members assigned.' +
                        '    </div>' +
                        '  </div>';
            }

            html += '</div>';
            $analysisResult.html(html);
        }

        // ══════════════════════════════════════════
        // RENDER: NONCONFORMITIES
        // ══════════════════════════════════════════

        function renderNonconformities(data) {
            if (!data) { showEmpty($analysisResult, 'No nonconformity data available.'); return; }

            var html = '<div class="audit-hub-section">' +
                       '  <h5 class="font-weight-bold mb-4"><i class="fal fa-exclamation-triangle mr-2"></i>Nonconformities - ' + escapeHtml(data.auditName) + '</h5>';

            // Summary cards
            html += '  <div class="row mb-4">' +
                    buildStatCard('fal fa-exclamation-triangle', 'Total Findings', data.totalFindings, '#dc3545') +
                    buildStatCard('fal fa-times-circle', 'Major', data.majorCount, '#dc3545') +
                    buildStatCard('fal fa-exclamation-circle', 'Minor', data.minorCount, '#ffc107') +
                    buildStatCard('fal fa-folder-open', 'Open', data.openCount, '#fd7e14') +
                    '  </div>';

            // Status breakdown bar
            html += '  <div class="row mb-4">' +
                    '    <div class="col-md-4 mb-3">' +
                    '      <div class="card shadow-sm border-0 h-100">' +
                    '        <div class="card-body text-center">' +
                    '          <h3 class="text-danger font-weight-bold mb-0">' + (data.openCount || 0) + '</h3>' +
                    '          <small class="text-muted">Open</small>' +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    '    <div class="col-md-4 mb-3">' +
                    '      <div class="card shadow-sm border-0 h-100">' +
                    '        <div class="card-body text-center">' +
                    '          <h3 class="text-info font-weight-bold mb-0">' + (data.inProgressCount || 0) + '</h3>' +
                    '          <small class="text-muted">In Progress</small>' +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    '    <div class="col-md-4 mb-3">' +
                    '      <div class="card shadow-sm border-0 h-100">' +
                    '        <div class="card-body text-center">' +
                    '          <h3 class="text-success font-weight-bold mb-0">' + (data.closedCount || 0) + '</h3>' +
                    '          <small class="text-muted">Closed</small>' +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    '  </div>';

            // Findings table
            if (data.findings && data.findings.length > 0) {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-header bg-white border-bottom d-flex justify-content-between align-items-center">' +
                        '      <h6 class="mb-0 font-weight-bold">Findings Detail (' + data.findings.length + ')</h6>' +
                        '    </div>' +
                        '    <div class="card-body p-0">' +
                        '      <div class="table-responsive">' +
                        '        <table class="table table-hover mb-0">' +
                        '          <thead class="thead-light">' +
                        '            <tr>' +
                        '              <th>Code</th>' +
                        '              <th>Classification</th>' +
                        '              <th>NC Statement</th>' +
                        '              <th>Standard</th>' +
                        '              <th>Department</th>' +
                        '              <th>Status</th>' +
                        '              <th>Date</th>' +
                        '            </tr>' +
                        '          </thead>' +
                        '          <tbody>';

                for (var i = 0; i < data.findings.length; i++) {
                    var f = data.findings[i];
                    html += '            <tr>' +
                            '              <td class="font-weight-bold">' + escapeHtml(f.findingCode) + '</td>' +
                            '              <td><span class="badge ' + getClassificationBadgeClass(f.classificationId) + '">' + escapeHtml(f.classification) + '</span></td>' +
                            '              <td style="max-width:250px;" class="text-truncate" title="' + escapeHtml(f.ncStatement) + '">' + escapeHtml(f.ncStatement) + '</td>' +
                            '              <td>' + escapeHtml(f.standard) + '</td>' +
                            '              <td>' + escapeHtml(f.department) + '</td>' +
                            '              <td><span class="badge ' + getStatusBadgeClass(f.status) + '">' + escapeHtml(f.statusName) + '</span></td>' +
                            '              <td class="text-nowrap">' + formatShortDate(f.creationTime) + '</td>' +
                            '            </tr>';

                    // Expandable details row
                    if (f.finding || f.requirement || f.evidence) {
                        html += '            <tr class="bg-light">' +
                                '              <td colspan="7" class="small text-muted py-2 px-4">';
                        if (f.finding) html += '<div class="mb-1"><strong>Finding:</strong> ' + escapeHtml(f.finding) + '</div>';
                        if (f.requirement) html += '<div class="mb-1"><strong>Requirement:</strong> ' + escapeHtml(f.requirement) + '</div>';
                        if (f.evidence) html += '<div><strong>Evidence:</strong> ' + escapeHtml(f.evidence) + '</div>';
                        if (f.process) html += '<div><strong>Process:</strong> ' + escapeHtml(f.process) + '</div>';
                        html += '              </td>' +
                                '            </tr>';
                    }
                }

                html += '          </tbody>' +
                        '        </table>' +
                        '      </div>' +
                        '    </div>' +
                        '  </div>';
            } else {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-body text-center text-muted py-4">' +
                        '      <i class="fal fa-check-circle fa-2x text-success mb-2 d-block"></i>No nonconformities found for this audit.' +
                        '    </div>' +
                        '  </div>';
            }

            html += '</div>';
            $analysisResult.html(html);
        }

        // ══════════════════════════════════════════
        // RENDER: OFIs
        // ══════════════════════════════════════════

        function renderOFIs(data) {
            if (!data) { showEmpty($analysisResult, 'No OFI data available.'); return; }

            var html = '<div class="audit-hub-section">' +
                       '  <h5 class="font-weight-bold mb-4"><i class="fal fa-lightbulb mr-2"></i>Opportunities for Improvement - ' + escapeHtml(data.auditName) + '</h5>';

            // Count card
            html += '  <div class="row mb-4">' +
                    '    <div class="col-md-4">' +
                    '      <div class="card shadow-sm border-0 bg-info text-white">' +
                    '        <div class="card-body text-center">' +
                    '          <h2 class="font-weight-bold mb-0">' + (data.totalOFIs || 0) + '</h2>' +
                    '          <span>Total OFIs</span>' +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    '  </div>';

            // OFI list
            if (data.ofIs && data.ofIs.length > 0) {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-header bg-white border-bottom"><h6 class="mb-0 font-weight-bold">OFI Details</h6></div>' +
                        '    <div class="card-body p-0">' +
                        '      <div class="table-responsive">' +
                        '        <table class="table table-hover mb-0">' +
                        '          <thead class="thead-light">' +
                        '            <tr>' +
                        '              <th style="width:40px;">#</th>' +
                        '              <th>Description</th>' +
                        '              <th>Department</th>' +
                        '              <th>Process</th>' +
                        '              <th>Status</th>' +
                        '              <th>Date</th>' +
                        '            </tr>' +
                        '          </thead>' +
                        '          <tbody>';

                for (var i = 0; i < data.ofIs.length; i++) {
                    var o = data.ofIs[i];
                    html += '            <tr>' +
                            '              <td>' + (i + 1) + '</td>' +
                            '              <td>' + escapeHtml(o.description) + '</td>' +
                            '              <td>' + escapeHtml(o.department) + '</td>' +
                            '              <td>' + escapeHtml(o.process) + '</td>' +
                            '              <td><span class="badge ' + getStatusBadgeClass(o.status) + '">' + escapeHtml(o.statusName) + '</span></td>' +
                            '              <td class="text-nowrap">' + formatShortDate(o.creationTime) + '</td>' +
                            '            </tr>';
                }

                html += '          </tbody>' +
                        '        </table>' +
                        '      </div>' +
                        '    </div>' +
                        '  </div>';
            } else {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-body text-center text-muted py-4">' +
                        '      <i class="fal fa-inbox fa-2x mb-2 d-block"></i>No opportunities for improvement recorded.' +
                        '    </div>' +
                        '  </div>';
            }

            html += '</div>';
            $analysisResult.html(html);
        }

        // ══════════════════════════════════════════
        // RENDER: MATURITY
        // ══════════════════════════════════════════

        function renderMaturity(data) {
            if (!data) { showEmpty($analysisResult, 'No maturity data available.'); return; }

            var html = '<div class="audit-hub-section">' +
                       '  <h5 class="font-weight-bold mb-4"><i class="fal fa-signal mr-2"></i>Maturity Matrix - ' + escapeHtml(data.auditName) + '</h5>';

            // Overall score
            html += '  <div class="row mb-4">' +
                    '    <div class="col-md-4">' +
                    '      <div class="card shadow-sm border-0">' +
                    '        <div class="card-body text-center">' +
                    '          <h6 class="text-muted mb-2">Overall Score</h6>' +
                    '          <div class="d-inline-flex align-items-center justify-content-center rounded-circle border border-primary" style="width:100px;height:100px;">' +
                    '            <h2 class="text-primary font-weight-bold mb-0">' + (data.overallScore != null ? data.overallScore.toFixed(1) : '—') + '</h2>' +
                    '          </div>' +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    '    <div class="col-md-4">' +
                    '      <div class="card shadow-sm border-0 h-100">' +
                    '        <div class="card-body text-center">' +
                    '          <h6 class="text-muted mb-2">Total Questions</h6>' +
                    '          <h2 class="font-weight-bold mb-0">' + (data.totalQuestions || 0) + '</h2>' +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    '    <div class="col-md-4">' +
                    '      <div class="card shadow-sm border-0 h-100">' +
                    '        <div class="card-body text-center">' +
                    '          <h6 class="text-muted mb-2">Answered</h6>' +
                    '          <h2 class="font-weight-bold mb-0">' + (data.answeredQuestions || 0) + '</h2>' +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    '  </div>';

            // Areas table
            if (data.areas && data.areas.length > 0) {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-header bg-white border-bottom"><h6 class="mb-0 font-weight-bold">Areas Breakdown</h6></div>' +
                        '    <div class="card-body p-0">' +
                        '      <div class="table-responsive">' +
                        '        <table class="table table-hover mb-0">' +
                        '          <thead class="thead-light">' +
                        '            <tr>' +
                        '              <th>Area</th>' +
                        '              <th class="text-center">Questions</th>' +
                        '              <th class="text-center text-success">Compliant</th>' +
                        '              <th class="text-center text-danger">Non-Compliant</th>' +
                        '              <th class="text-center text-info">N/A</th>' +
                        '              <th class="text-center text-warning">Not Audited</th>' +
                        '              <th class="text-center">Compliance %</th>' +
                        '              <th class="text-center">Maturity</th>' +
                        '            </tr>' +
                        '          </thead>' +
                        '          <tbody>';

                for (var i = 0; i < data.areas.length; i++) {
                    var area = data.areas[i];
                    var maturityBadge = getMaturityBadgeClass(area.maturityLevel);
                    html += '            <tr>' +
                            '              <td class="font-weight-bold">' + escapeHtml(area.areaName) + '</td>' +
                            '              <td class="text-center">' + (area.totalQuestions || 0) + '</td>' +
                            '              <td class="text-center"><span class="text-success font-weight-bold">' + (area.compliantCount || 0) + '</span></td>' +
                            '              <td class="text-center"><span class="text-danger font-weight-bold">' + (area.nonCompliantCount || 0) + '</span></td>' +
                            '              <td class="text-center"><span class="text-info">' + (area.notApplicableCount || 0) + '</span></td>' +
                            '              <td class="text-center"><span class="text-warning">' + (area.notAuditedCount || 0) + '</span></td>' +
                            '              <td class="text-center">' +
                            '                <div style="min-width:100px;">' +
                            buildProgressBar(area.compliancePercent, 'sm') +
                            '                  <small class="text-muted">' + Math.round(area.compliancePercent || 0) + '%</small>' +
                            '                </div>' +
                            '              </td>' +
                            '              <td class="text-center"><span class="badge ' + maturityBadge + '">' + escapeHtml(area.maturityLevel || '—') + '</span></td>' +
                            '            </tr>';
                }

                html += '          </tbody>' +
                        '        </table>' +
                        '      </div>' +
                        '    </div>' +
                        '  </div>';
            } else {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-body text-center text-muted py-4">' +
                        '      <i class="fal fa-chart-bar fa-2x mb-2 d-block"></i>No maturity data available for this audit.' +
                        '    </div>' +
                        '  </div>';
            }

            html += '</div>';
            $analysisResult.html(html);
        }

        function getMaturityBadgeClass(level) {
            if (!level) return 'badge-secondary';
            var l = level.toLowerCase();
            if (l === 'optimized' || l === 'excellent' || l === 'level 5') return 'badge-success';
            if (l === 'managed' || l === 'good' || l === 'level 4') return 'badge-info';
            if (l === 'defined' || l === 'adequate' || l === 'level 3') return 'badge-primary';
            if (l === 'repeatable' || l === 'fair' || l === 'level 2') return 'badge-warning';
            if (l === 'initial' || l === 'poor' || l === 'level 1') return 'badge-danger';
            return 'badge-secondary';
        }

        // ══════════════════════════════════════════
        // RENDER: RISK
        // ══════════════════════════════════════════

        function renderRisk(data) {
            if (!data) { showEmpty($analysisResult, 'No risk data available.'); return; }

            var html = '<div class="audit-hub-section">' +
                       '  <h5 class="font-weight-bold mb-4"><i class="fal fa-shield-alt mr-2"></i>Risk Assessment - ' + escapeHtml(data.auditName) + '</h5>';

            // Overall risk
            html += '  <div class="row mb-4">' +
                    '    <div class="col-md-3">' +
                    '      <div class="card shadow-sm border-0">' +
                    '        <div class="card-body text-center">' +
                    '          <h6 class="text-muted mb-2">Overall Risk Level</h6>' +
                    '          <span class="badge ' + getRiskBadgeClass(data.overallRiskLevel) + ' px-4 py-2" style="font-size:1.1rem;">' + escapeHtml(data.overallRiskLevel || '—') + '</span>' +
                    '        </div>' +
                    '      </div>' +
                    '    </div>' +
                    buildStatCard('fal fa-exclamation-triangle', 'Total Findings', data.totalFindings, '#dc3545') +
                    buildStatCard('fal fa-times-circle', 'Major', data.majorFindings, '#dc3545') +
                    buildStatCard('fal fa-exclamation-circle', 'Minor', data.minorFindings, '#ffc107') +
                    '  </div>';

            // Risk areas
            if (data.riskAreas && data.riskAreas.length > 0) {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-header bg-white border-bottom"><h6 class="mb-0 font-weight-bold">Risk Areas</h6></div>' +
                        '    <div class="card-body p-0">' +
                        '      <div class="table-responsive">' +
                        '        <table class="table table-hover mb-0">' +
                        '          <thead class="thead-light">' +
                        '            <tr>' +
                        '              <th>Area</th>' +
                        '              <th class="text-center">Major NCs</th>' +
                        '              <th class="text-center">Minor NCs</th>' +
                        '              <th class="text-center">Total</th>' +
                        '              <th class="text-center">Risk Level</th>' +
                        '            </tr>' +
                        '          </thead>' +
                        '          <tbody>';

                for (var i = 0; i < data.riskAreas.length; i++) {
                    var ra = data.riskAreas[i];
                    var totalRA = (ra.majorCount || 0) + (ra.minorCount || 0);
                    html += '            <tr>' +
                            '              <td class="font-weight-bold">' + escapeHtml(ra.areaName) + '</td>' +
                            '              <td class="text-center"><span class="badge badge-danger">' + (ra.majorCount || 0) + '</span></td>' +
                            '              <td class="text-center"><span class="badge badge-warning">' + (ra.minorCount || 0) + '</span></td>' +
                            '              <td class="text-center font-weight-bold">' + totalRA + '</td>' +
                            '              <td class="text-center"><span class="badge ' + getRiskBadgeClass(ra.riskLevel) + '">' + escapeHtml(ra.riskLevel || '—') + '</span></td>' +
                            '            </tr>';
                }

                html += '          </tbody>' +
                        '        </table>' +
                        '      </div>' +
                        '    </div>' +
                        '  </div>';
            } else {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-body text-center text-muted py-4">' +
                        '      <i class="fal fa-shield-check fa-2x text-success mb-2 d-block"></i>No risk areas identified.' +
                        '    </div>' +
                        '  </div>';
            }

            html += '</div>';
            $analysisResult.html(html);
        }

        // ══════════════════════════════════════════
        // RENDER: RECOMMENDATIONS
        // ══════════════════════════════════════════

        function renderRecommendations(data) {
            if (!data) { showEmpty($analysisResult, 'No recommendations data available.'); return; }

            var html = '<div class="audit-hub-section">' +
                       '  <h5 class="font-weight-bold mb-4"><i class="fal fa-clipboard-list mr-2"></i>Recommendations - ' + escapeHtml(data.auditName) + '</h5>';

            // Summary info
            html += '  <div class="row mb-4">' +
                    buildStatCard('fal fa-exclamation-triangle', 'Total Findings', data.totalFindings, '#dc3545') +
                    buildStatCard('fal fa-folder-open', 'Open Findings', data.openFindings, '#fd7e14') +
                    '  </div>';

            // Audit summary and observation
            if (data.auditSummary || data.observation) {
                html += '  <div class="card shadow-sm border-0 mb-4">' +
                        '    <div class="card-header bg-white border-bottom"><h6 class="mb-0 font-weight-bold">Audit Summary & Observations</h6></div>' +
                        '    <div class="card-body">';

                if (data.auditSummary) {
                    html += '<div class="mb-3"><h6 class="text-muted small text-uppercase font-weight-bold">Summary</h6><p>' + escapeHtml(data.auditSummary) + '</p></div>';
                }
                if (data.observation) {
                    html += '<div><h6 class="text-muted small text-uppercase font-weight-bold">Observations</h6><p>' + escapeHtml(data.observation) + '</p></div>';
                }

                html += '    </div>' +
                        '  </div>';
            }

            // Open findings requiring action
            if (data.openFindingsList && data.openFindingsList.length > 0) {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-header bg-white border-bottom">' +
                        '      <h6 class="mb-0 font-weight-bold"><i class="fal fa-exclamation-circle text-danger mr-2"></i>Open Findings Requiring Action (' + data.openFindingsList.length + ')</h6>' +
                        '    </div>' +
                        '    <div class="card-body">';

                for (var i = 0; i < data.openFindingsList.length; i++) {
                    var f = data.openFindingsList[i];
                    html += '      <div class="border rounded p-3 mb-3">' +
                            '        <div class="d-flex justify-content-between align-items-start mb-2">' +
                            '          <div>' +
                            '            <h6 class="font-weight-bold mb-0">' + escapeHtml(f.findingCode) + '</h6>' +
                            '            <small class="text-muted">' + formatShortDate(f.creationTime) + '</small>' +
                            '          </div>' +
                            '          <div>' +
                            '            <span class="badge ' + getClassificationBadgeClass(f.classificationId) + ' mr-1">' + escapeHtml(f.classification) + '</span>' +
                            '            <span class="badge ' + getStatusBadgeClass(f.status) + '">' + escapeHtml(f.statusName) + '</span>' +
                            '          </div>' +
                            '        </div>';

                    if (f.ncStatement) {
                        html += '        <div class="mb-2"><strong>NC Statement:</strong> ' + escapeHtml(f.ncStatement) + '</div>';
                    }
                    if (f.finding) {
                        html += '        <div class="mb-2"><strong>Finding:</strong> ' + escapeHtml(f.finding) + '</div>';
                    }
                    if (f.requirement) {
                        html += '        <div class="mb-2"><strong>Requirement:</strong> ' + escapeHtml(f.requirement) + '</div>';
                    }
                    if (f.standard) {
                        html += '        <div class="mb-1"><small class="text-muted"><i class="fal fa-book mr-1"></i>' + escapeHtml(f.standard) + '</small></div>';
                    }
                    if (f.department) {
                        html += '        <div class="mb-1"><small class="text-muted"><i class="fal fa-building mr-1"></i>' + escapeHtml(f.department) + '</small></div>';
                    }
                    if (f.process) {
                        html += '        <div><small class="text-muted"><i class="fal fa-cogs mr-1"></i>' + escapeHtml(f.process) + '</small></div>';
                    }

                    html += '      </div>';
                }

                html += '    </div>' +
                        '  </div>';
            } else {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-body text-center text-muted py-4">' +
                        '      <i class="fal fa-check-circle fa-2x text-success mb-2 d-block"></i>No open findings requiring action.' +
                        '    </div>' +
                        '  </div>';
            }

            html += '</div>';
            $analysisResult.html(html);
        }

        // ══════════════════════════════════════════
        // RENDER: TIMELINE
        // ══════════════════════════════════════════

        function renderTimeline(data) {
            if (!data) { showEmpty($analysisResult, 'No timeline data available.'); return; }

            var html = '<div class="audit-hub-section">' +
                       '  <h5 class="font-weight-bold mb-4"><i class="fal fa-history mr-2"></i>Audit Timeline - ' + escapeHtml(data.auditName) + '</h5>';

            if (data.timelineItems && data.timelineItems.length > 0) {
                html += '  <div class="timeline-container">';

                for (var i = 0; i < data.timelineItems.length; i++) {
                    var item = data.timelineItems[i];
                    var isLeft = (i % 2 === 0);
                    var statusColor = item.statusClass || 'primary';

                    html += '    <div class="d-flex mb-4 ' + (isLeft ? '' : 'flex-row-reverse') + '">' +
                            '      <div class="flex-shrink-0 mx-3">' +
                            '        <div class="rounded-circle d-flex align-items-center justify-content-center bg-' + statusColor + ' text-white" style="width:40px;height:40px;">' +
                            '          <i class="' + escapeHtml(item.iconClass || 'fal fa-circle') + '"></i>' +
                            '        </div>' +
                            '      </div>' +
                            '      <div class="card shadow-sm border-0 flex-grow-1" style="max-width:45%;">' +
                            '        <div class="card-body p-3">' +
                            '          <div class="d-flex justify-content-between align-items-start mb-1">' +
                            '            <h6 class="font-weight-bold mb-0">' + escapeHtml(item.title) + '</h6>' +
                            '            <small class="text-muted text-nowrap ml-2">' + formatDate(item.date) + '</small>' +
                            '          </div>' +
                            '          <p class="text-muted mb-0 small">' + escapeHtml(item.description) + '</p>';

                    if (item.type) {
                        html += '          <span class="badge badge-light mt-1">' + escapeHtml(item.type) + '</span>';
                    }

                    html += '        </div>' +
                            '      </div>' +
                            '    </div>';
                }

                html += '  </div>';
            } else {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-body text-center text-muted py-4">' +
                        '      <i class="fal fa-history fa-2x mb-2 d-block"></i>No timeline events recorded.' +
                        '    </div>' +
                        '  </div>';
            }

            html += '</div>';
            $analysisResult.html(html);
        }

        // ══════════════════════════════════════════
        // RENDER: COMPARE
        // ══════════════════════════════════════════

        function renderCompare(data) {
            if (!data) { showEmpty($analysisResult, 'No comparison data available.'); return; }

            var html = '<div class="audit-hub-section">' +
                       '  <h5 class="font-weight-bold mb-4"><i class="fal fa-columns mr-2"></i>Audit Comparison</h5>';

            if (data.audits && data.audits.length > 0) {
                // Comparison table
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-header bg-white border-bottom"><h6 class="mb-0 font-weight-bold">Side-by-Side Comparison (' + data.audits.length + ' Audits)</h6></div>' +
                        '    <div class="card-body p-0">' +
                        '      <div class="table-responsive">' +
                        '        <table class="table table-bordered table-hover mb-0">' +
                        '          <thead class="thead-light">' +
                        '            <tr>' +
                        '              <th class="font-weight-bold" style="min-width:160px;">Metric</th>';

                for (var i = 0; i < data.audits.length; i++) {
                    var isActive = data.audits[i].scheduleId === _selectedScheduleId;
                    html += '              <th class="text-center' + (isActive ? ' table-active' : '') + '" style="min-width:140px;">' +
                            '                <div class="font-weight-bold">' + escapeHtml(data.audits[i].auditName) + '</div>' +
                            '                <small class="text-muted">' + formatShortDate(data.audits[i].date) + '</small>' +
                            '              </th>';
                }

                html += '            </tr>' +
                        '          </thead>' +
                        '          <tbody>';

                // Audit Type
                html += buildCompareRow('Audit Type', data.audits, function (a) { return escapeHtml(a.auditType); });
                // Status
                html += buildCompareRow('Status', data.audits, function (a) {
                    return '<span class="badge ' + getStatusBadgeClass(a.status) + '">' + escapeHtml(a.statusName) + '</span>';
                });
                // Total Findings
                html += buildCompareRow('Total Findings', data.audits, function (a) {
                    return '<span class="font-weight-bold">' + (a.totalFindings || 0) + '</span>';
                });
                // Major Findings
                html += buildCompareRow('Major Findings', data.audits, function (a) {
                    return a.majorFindings ? '<span class="text-danger font-weight-bold">' + a.majorFindings + '</span>' : '0';
                });
                // Minor Findings
                html += buildCompareRow('Minor Findings', data.audits, function (a) {
                    return a.minorFindings ? '<span class="text-warning font-weight-bold">' + a.minorFindings + '</span>' : '0';
                });
                // Compliance %
                html += buildCompareRow('Compliance %', data.audits, function (a) {
                    if (a.compliancePercent == null) return '—';
                    var pct = Math.round(a.compliancePercent);
                    return '<div>' + buildProgressBar(pct, 'sm') + '<small>' + pct + '%</small></div>';
                });
                // Man-Days
                html += buildCompareRow('Man-Days', data.audits, function (a) {
                    return a.manDays || '—';
                });
                // Team Size
                html += buildCompareRow('Team Size', data.audits, function (a) {
                    return a.teamSize || '—';
                });

                html += '          </tbody>' +
                        '        </table>' +
                        '      </div>' +
                        '    </div>' +
                        '  </div>';

                // Visual comparison cards
                html += '  <div class="row mt-4">';
                for (var j = 0; j < data.audits.length; j++) {
                    var ca = data.audits[j];
                    var isSelected = ca.scheduleId === _selectedScheduleId;
                    html += '    <div class="col-md-' + Math.max(3, Math.floor(12 / data.audits.length)) + ' mb-3">' +
                            '      <div class="card shadow-sm h-100 ' + (isSelected ? 'border-primary' : 'border-0') + '">' +
                            '        <div class="card-header bg-white border-bottom text-center">' +
                            '          <h6 class="font-weight-bold mb-0">' + escapeHtml(ca.auditName) + '</h6>' +
                            '          <small class="text-muted">' + formatShortDate(ca.date) + '</small>' +
                            '        </div>' +
                            '        <div class="card-body text-center">' +
                            '          <div class="mb-3">' +
                            '            <span class="badge ' + getStatusBadgeClass(ca.status) + ' px-3 py-2">' + escapeHtml(ca.statusName) + '</span>' +
                            '          </div>' +
                            '          <div class="mb-3">' +
                            '            <h4 class="font-weight-bold mb-0">' + (ca.totalFindings || 0) + '</h4>' +
                            '            <small class="text-muted">Findings</small>' +
                            '          </div>' +
                            '          <div class="d-flex justify-content-center mb-3">' +
                            '            <div class="text-center mx-2"><span class="badge badge-danger">' + (ca.majorFindings || 0) + '</span><br/><small>Major</small></div>' +
                            '            <div class="text-center mx-2"><span class="badge badge-warning">' + (ca.minorFindings || 0) + '</span><br/><small>Minor</small></div>' +
                            '          </div>' +
                            '          <div class="mb-2">' +
                            '            <small class="text-muted">Compliance</small>' +
                            buildProgressBar(ca.compliancePercent, 'sm') +
                            '            <small>' + Math.round(ca.compliancePercent || 0) + '%</small>' +
                            '          </div>' +
                            '        </div>' +
                            '      </div>' +
                            '    </div>';
                }
                html += '  </div>';

            } else {
                html += '  <div class="card shadow-sm border-0">' +
                        '    <div class="card-body text-center text-muted py-4">' +
                        '      <i class="fal fa-columns fa-2x mb-2 d-block"></i>No comparison data available.' +
                        '    </div>' +
                        '  </div>';
            }

            html += '</div>';
            $analysisResult.html(html);
        }

        function buildCompareRow(label, audits, valueFunc) {
            var html = '<tr><td class="font-weight-bold">' + escapeHtml(label) + '</td>';
            for (var i = 0; i < audits.length; i++) {
                var isActive = audits[i].scheduleId === _selectedScheduleId;
                html += '<td class="text-center' + (isActive ? ' table-active' : '') + '">' + valueFunc(audits[i]) + '</td>';
            }
            html += '</tr>';
            return html;
        }

        // ══════════════════════════════════════════
        // PUBLIC API
        // ══════════════════════════════════════════

        function filterAudits() {
            loadAuditList();
        }

        function clearSelection() {
            _selectedScheduleId = null;
            _selectedAudit = null;
            $auditList.find('.hub-audit-item').removeClass('active');
            $selectionPanel.hide();
            $headerBanner.find('.sel-info h4').text('No Audit Selected');
            $headerBanner.find('.sel-info p').text('Select an audit from the sidebar to begin analysis');
            $contentTitle.text('Audit Analysis Center');
            $contentSubtitle.text('Select an audit and choose an analysis option from the Intelligent Hub');
            $hubOptions.removeClass('active');
            $analysisResult.html(
                '<div style="text-align:center;padding:40px 20px;color:#6c757d;">' +
                '<i class="fas fa-clipboard-check" style="font-size:48px;color:#341F97;margin-bottom:15px;display:block;"></i>' +
                '<h4 style="color:#341F97;">Welcome to the Audit Center!</h4>' +
                '<p>Select an audit from the sidebar and then choose an analysis option from the Intelligent Hub on the right.</p>' +
                '</div>'
            );
        }

        function clearAnalysis() {
            $hubOptions.removeClass('active');
            $analysisTitle.html('<i class="fas fa-brain"></i> AI Analysis Results');
            $analysisResult.html(
                '<div style="text-align:center;padding:40px 20px;color:#6c757d;">' +
                '<i class="fas fa-clipboard-check" style="font-size:48px;color:#341F97;margin-bottom:15px;display:block;"></i>' +
                '<h4 style="color:#341F97;">Welcome to the Audit Center!</h4>' +
                '<p>Choose an analysis option from the Intelligent Hub on the right.</p>' +
                '</div>'
            );
        }

        function toggleMobileHub() {
            $mobileOverlay.toggleClass('show');
            if ($mobileOverlay.hasClass('show')) {
                var panelContent = $('#hubPanel').html();
                $('#hubMobilePanel').html(panelContent);
            }
        }

        function closeMobileHub(event) {
            if (event.target === $mobileOverlay[0]) {
                $mobileOverlay.removeClass('show');
            }
        }

        return {
            init: init,
            loadAuditList: loadAuditList,
            selectAudit: selectAudit,
            analyze: onHubOptionSelected,
            filterAudits: filterAudits,
            clearSelection: clearSelection,
            clearAnalysis: clearAnalysis,
            toggleMobileHub: toggleMobileHub,
            closeMobileHub: closeMobileHub
        };

    })();

    // Initialize on DOM ready
    $(function () {
        auditHub.init();
    });

})();
