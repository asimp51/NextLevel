ï»¿(function ($) {
    app.modals.CreateOrEditBCPlanModal = function () {

        var _bcPlansService = abp.services.app.bcPlans;

        var _modalManager;
        var _$bcPlanInformationForm = null;

		        var _BCPlantblTeamLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCPlans/TblTeamLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCPlans/_BCPlanTblTeamLookupTableModal.js',
            modalClass: 'TblTeamLookupTableModal'
        });        var _BCPlanbcRevoveryStrategyLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCPlans/BCRevoveryStrategyLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCPlans/_BCPlanBCRevoveryStrategyLookupTableModal.js',
            modalClass: 'BCRevoveryStrategyLookupTableModal'
        });        var _BCPlanbiProcessLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCPlans/BIProcessLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCPlans/_BCPlanBIProcessLookupTableModal.js',
            modalClass: 'BIProcessLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcPlanInformationForm = _modalManager.getModal().find('form[name=BCPlanInformationsForm]');
            _$bcPlanInformationForm.validate();
            
            // Initialize BCP Builder functionality
            initializeBCPBuilder();
        };
        
        function initializeBCPBuilder() {
            var modal = _modalManager.getModal();
            
            // Initialize Select2 for multiselect dropdowns
            modal.find('#recoveryStrategiesSelect, #linkedProcessesSelect, #teamsSelect').select2({
                placeholder: 'Select options...',
                allowClear: true,
                width: '100%'
            });
            
            // Make table rows sortable
            modal.find('#raciTableBody').sortable({
                handle: '.drag-handle',
                helper: 'clone',
                placeholder: 'ui-sortable-placeholder',
                axis: 'y',
                cursor: 'move',
                tolerance: 'pointer',
                start: function(e, ui) {
                    ui.placeholder.html('<td colspan="' + ui.item.find('td').length + '"></td>');
                }
            });
            
            // Editable title functionality
            modal.find('#bcpTitle').on('click', function() {
                if (!$(this).attr('contenteditable') || $(this).attr('contenteditable') === 'false') {
                    $(this).attr('contenteditable', 'true').addClass('editing').focus();
                    var range = document.createRange();
                    range.selectNodeContents(this);
                    var sel = window.getSelection();
                    sel.removeAllRanges();
                    sel.addRange(range);
                }
            });
            
            modal.find('#bcpTitle').on('blur keypress', function(e) {
                if (e.type === 'blur' || (e.type === 'keypress' && e.which === 13)) {
                    $(this).attr('contenteditable', 'false').removeClass('editing');
                    modal.find('#BCPlan_Title').val($(this).text());
                    e.preventDefault();
                }
            });
            
            // RACI cell click functionality
            modal.on('click', '.raci-cell', function() {
                var currentValue = $(this).text();
                var values = ['', 'R', 'A', 'C', 'I'];
                var currentIndex = values.indexOf(currentValue);
                var nextIndex = (currentIndex + 1) % values.length;
                var newValue = values[nextIndex];
                
                $(this).text(newValue);
                $(this).removeClass('R A C I').addClass(newValue);
            });
            
            // Add activity functionality
            modal.find('#addActivity').on('click', function() {
                var newActivityName = prompt('Enter activity name:');
                if (newActivityName) {
                    var columnCount = modal.find('#raciMatrix thead tr th').length;
                    var newRow = '<tr data-activity="' + newActivityName.toLowerCase().replace(/\s+/g, '-') + '">';
                    newRow += '<td><span class="drag-handle">â‹®â‹®</span>' + newActivityName + '</td>';
                    for (var i = 1; i < columnCount; i++) {
                        newRow += '<td class="raci-cell"></td>';
                    }
                    newRow += '</tr>';
                    modal.find('#raciTableBody').append(newRow);
                }
            });
            
            // Remove activity functionality
            modal.find('#removeActivity').on('click', function() {
                var $rows = modal.find('#raciTableBody tr');
                if ($rows.length > 0) {
                    $rows.last().remove();
                }
            });
            
            // Add role functionality
            modal.find('#addRole').on('click', function() {
                var newRoleName = prompt('Enter role name:');
                if (newRoleName) {
                    modal.find('#raciMatrix thead tr').append('<th>' + newRoleName + '</th>');
                    modal.find('#raciTableBody tr').each(function() {
                        $(this).append('<td class="raci-cell"></td>');
                    });
                }
            });
            
            // Remove role functionality
            modal.find('#removeRole').on('click', function() {
                var $headers = modal.find('#raciMatrix thead tr th');
                if ($headers.length > 1) {
                    $headers.last().remove();
                    modal.find('#raciTableBody tr').each(function() {
                        $(this).find('td').last().remove();
                    });
                }
            });
            
            // Save matrix functionality
            modal.find('#saveMatrix').on('click', function() {
                var matrixData = [];
                modal.find('#raciTableBody tr').each(function() {
                    var rowData = {
                        activity: $(this).data('activity'),
                        name: $(this).find('td:first').text().replace('â‹®â‹®', '').trim(),
                        roles: []
                    };
                    $(this).find('.raci-cell').each(function(index) {
                        var headerText = modal.find('#raciMatrix thead tr th').eq(index + 1).text();
                        rowData.roles.push({
                            role: headerText,
                            responsibility: $(this).text()
                        });
                    });
                    matrixData.push(rowData);
                });
                
                console.log('Matrix saved:', matrixData);
                abp.notify.success('Matrix saved successfully!');
            });
            
            // Reset matrix functionality
            modal.find('#resetMatrix').on('click', function() {
                abp.message.confirm(
                    'Are you sure you want to reset the matrix?',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            modal.find('.raci-cell').each(function() {
                                $(this).text('').removeClass('R A C I');
                            });
                        }
                    }
                );
            });
            
            // Tab switching functionality
            modal.find('a[data-toggle="tab"]').on('shown.bs.tab', function(e) {
                if ($(e.target).attr('href') === '#bcp') {
                    updateBCPView();
                }
            });
            
            // Update BCP view with current form data
            function updateBCPView() {
                modal.find('#displayTitle').text(modal.find('#BCPlan_Title').val() || '-');
                modal.find('#displayDescription').text(modal.find('#BCPlan_Description').val() || '-');
                modal.find('#displayScope').text(modal.find('#BCPlan_Scope').val() || '-');
                modal.find('#displayObjective').text(modal.find('#BCPlan_Objective').val() || '-');
                modal.find('#displayCriteria').text(modal.find('#BCPlan_Criteria').val() || '-');
                
                // Update recovery strategies
                var recoveryStrategies = modal.find('#recoveryStrategiesSelect').select2('data').map(function(item) {
                    return item.text;
                }).join(', ');
                modal.find('#displayRecoveryStrategies').text(recoveryStrategies || '-');
                
                // Update linked processes
                var linkedProcesses = modal.find('#linkedProcessesSelect').select2('data').map(function(item) {
                    return item.text;
                }).join(', ');
                modal.find('#displayLinkedProcesses').text(linkedProcesses || '-');
                
                // Update teams
                var teams = modal.find('#teamsSelect').select2('data').map(function(item) {
                    return item.text;
                }).join(', ');
                modal.find('#displayTeams').text(teams || '-');
                
                // Generate matrix display
                generateMatrixDisplay();
            }
            
            // Generate matrix display for BCP tab
            function generateMatrixDisplay() {
                var matrixHtml = '<div class="table-responsive"><table class="table table-bordered table-hover">';
                
                // Header
                matrixHtml += '<thead class="thead-dark"><tr><th>Activity</th>';
                modal.find('#raciMatrix thead tr th').each(function(index) {
                    if (index > 0) {
                        matrixHtml += '<th>' + $(this).text() + '</th>';
                    }
                });
                matrixHtml += '</tr></thead><tbody>';
                
                // Body
                modal.find('#raciTableBody tr').each(function() {
                    var activityName = $(this).find('td:first').text().replace('â‹®â‹®', '').trim();
                    matrixHtml += '<tr><td><strong>' + activityName + '</strong></td>';
                    $(this).find('.raci-cell').each(function() {
                        var value = $(this).text();
                        var className = $(this).attr('class').includes('R') ? 'table-danger' :
                                       $(this).attr('class').includes('A') ? 'table-success' :
                                       $(this).attr('class').includes('C') ? 'table-warning' :
                                       $(this).attr('class').includes('I') ? 'table-info' : '';
                        matrixHtml += '<td class="' + className + ' text-center"><strong>' + value + '</strong></td>';
                    });
                    matrixHtml += '</tr>';
                });
                
                matrixHtml += '</tbody></table></div>';
                
                // Add RACI legend
                matrixHtml += '<div class="mt-3"><h6>RACI Legend:</h6>';
                matrixHtml += '<div class="row">';
                matrixHtml += '<div class="col-md-3"><span class="badge badge-danger">R</span> Responsible</div>';
                matrixHtml += '<div class="col-md-3"><span class="badge badge-success">A</span> Accountable</div>';
                matrixHtml += '<div class="col-md-3"><span class="badge badge-warning">C</span> Consulted</div>';
                matrixHtml += '<div class="col-md-3"><span class="badge badge-info">I</span> Informed</div>';
                matrixHtml += '</div></div>';
                
                modal.find('#matrixDisplay').html(matrixHtml);
            }
            
            // Initialize BCP view on modal open
            setTimeout(function() {
                updateBCPView();
                loadRaciMatrixForEdit();
            }, 500);
        }
        
        function loadRaciMatrixForEdit() {
            var modal = _modalManager.getModal();
            var disruptionJsonInput = modal.find('input[name="disruptionJson"]');
            
            if (disruptionJsonInput.length > 0 && disruptionJsonInput.val()) {
                try {
                    var raciMatrixData = JSON.parse(disruptionJsonInput.val());
                    
                    // Handle both old format (array) and new format (object with headers/activities)
                    var headers = [];
                    var activities = [];
                    
                    if (Array.isArray(raciMatrixData)) {
                        // Old format - extract from first activity
                        if (raciMatrixData.length > 0 && raciMatrixData[0].roles) {
                            headers = raciMatrixData[0].roles.map(function(role) { return role.role; });
                            activities = raciMatrixData;
                        }
                    } else if (raciMatrixData.headers && raciMatrixData.activities) {
                        // New format
                        headers = raciMatrixData.headers;
                        activities = raciMatrixData.activities;
                    }
                    
                    if (headers.length > 0 && activities.length > 0) {
                        // Clear existing table
                        modal.find('#raciTableBody').empty();
                        
                        // Rebuild header
                        var headerHtml = '<tr><th>Activities / Roles</th>';
                        headers.forEach(function(header) {
                            headerHtml += '<th>' + header + '</th>';
                        });
                        headerHtml += '</tr>';
                        modal.find('#raciMatrix thead').html(headerHtml);
                        
                        // Rebuild table body
                        activities.forEach(function(activity) {
                            var rowHtml = '<tr data-activity="' + (activity.activity || activity.name.toLowerCase().replace(/\s+/g, '-')) + '">';
                            rowHtml += '<td><span class="drag-handle">â‹®â‹®</span>' + activity.name + '</td>';
                            
                            activity.roles.forEach(function(roleData) {
                                var responsibility = roleData.responsibility || '';
                                var cssClass = responsibility ? 'raci-cell ' + responsibility : 'raci-cell';
                                rowHtml += '<td class="' + cssClass + '">' + responsibility + '</td>';
                            });
                            
                            rowHtml += '</tr>';
                            modal.find('#raciTableBody').append(rowHtml);
                        });
                        
                        // Re-initialize sortable after rebuilding
                        modal.find('#raciTableBody').sortable('destroy');
                        modal.find('#raciTableBody').sortable({
                            handle: '.drag-handle',
                            helper: 'clone',
                            placeholder: 'ui-sortable-placeholder',
                            axis: 'y',
                            cursor: 'move',
                            tolerance: 'pointer',
                            start: function(e, ui) {
                                ui.placeholder.html('<td colspan="' + ui.item.find('td').length + '"></td>');
                            }
                        });
                    }
                } catch (e) {
                    console.log('Error parsing RACI matrix data:', e);
                    // Keep default matrix if parsing fails
                }
            }
            
            // Load pre-selected values for multi-select dropdowns
            loadMultiSelectValues();
        }
        
        function loadMultiSelectValues() {
            var modal = _modalManager.getModal();
            
            // Load recovery strategies
            var recoveryStrategiesInput = modal.find('input[name="recoveryStrategies"]');
            if (recoveryStrategiesInput.length > 0 && recoveryStrategiesInput.val()) {
                var recoveryStrategiesText = recoveryStrategiesInput.val();
                // Try to match text with option values
                modal.find('#recoveryStrategiesSelect option').each(function() {
                    if (recoveryStrategiesText.includes($(this).text())) {
                        $(this).prop('selected', true);
                    }
                });
                modal.find('#recoveryStrategiesSelect').trigger('change');
            }
            
            // Load linked processes
            var linkedProcessInput = modal.find('input[name="linkedProcess"]');
            if (linkedProcessInput.length > 0 && linkedProcessInput.val()) {
                var linkedProcessText = linkedProcessInput.val();
                modal.find('#linkedProcessesSelect option').each(function() {
                    if (linkedProcessText.includes($(this).text())) {
                        $(this).prop('selected', true);
                    }
                });
                modal.find('#linkedProcessesSelect').trigger('change');
            }
            
            // Load teams
            var teamsInput = modal.find('input[name="teams"]');
            if (teamsInput.length > 0 && teamsInput.val()) {
                var teamsText = teamsInput.val();
                modal.find('#teamsSelect option').each(function() {
                    if (teamsText.includes($(this).text())) {
                        $(this).prop('selected', true);
                    }
                });
                modal.find('#teamsSelect').trigger('change');
            }
        }

		          $('#OpenTblTeamLookupTableButton').click(function () {

            var bcPlan = _$bcPlanInformationForm.serializeFormToObject();

            _BCPlantblTeamLookupTableModal.open({ id: bcPlan.tblTeamId, displayName: bcPlan.tblTeamTeamName }, function (data) {
                _$bcPlanInformationForm.find('input[name=tblTeamTeamName]').val(data.displayName); 
                _$bcPlanInformationForm.find('input[name=tblTeamId]').val(data.id); 
            });
        });
		
		$('#ClearTblTeamTeamNameButton').click(function () {
                _$bcPlanInformationForm.find('input[name=tblTeamTeamName]').val(''); 
                _$bcPlanInformationForm.find('input[name=tblTeamId]').val(''); 
        });
		
        $('#OpenBCRevoveryStrategyLookupTableButton').click(function () {

            var bcPlan = _$bcPlanInformationForm.serializeFormToObject();

            _BCPlanbcRevoveryStrategyLookupTableModal.open({ id: bcPlan.bcRevoveryStrategyId, displayName: bcPlan.bcRevoveryStrategyTitle }, function (data) {
                _$bcPlanInformationForm.find('input[name=bcRevoveryStrategyTitle]').val(data.displayName); 
                _$bcPlanInformationForm.find('input[name=bcRevoveryStrategyId]').val(data.id); 
            });
        });
		
		$('#ClearBCRevoveryStrategyTitleButton').click(function () {
                _$bcPlanInformationForm.find('input[name=bcRevoveryStrategyTitle]').val(''); 
                _$bcPlanInformationForm.find('input[name=bcRevoveryStrategyId]').val(''); 
        });
		
        $('#OpenBIProcessLookupTableButton').click(function () {

            var bcPlan = _$bcPlanInformationForm.serializeFormToObject();

            _BCPlanbiProcessLookupTableModal.open({ id: bcPlan.biProcessId, displayName: bcPlan.biProcessTitle }, function (data) {
                _$bcPlanInformationForm.find('input[name=biProcessTitle]').val(data.displayName); 
                _$bcPlanInformationForm.find('input[name=biProcessId]').val(data.id); 
            });
        });
		
		$('#ClearBIProcessTitleButton').click(function () {
                _$bcPlanInformationForm.find('input[name=biProcessTitle]').val(''); 
                _$bcPlanInformationForm.find('input[name=biProcessId]').val(''); 
        });
		


        this.save = function () {
            if (!_$bcPlanInformationForm.valid()) {
                return;
            }
            if ($('#BCPlan_TblTeamId').prop('required') && $('#BCPlan_TblTeamId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblTeam')));
                return;
            }
            if ($('#BCPlan_BCRevoveryStrategyId').prop('required') && $('#BCPlan_BCRevoveryStrategyId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BCRevoveryStrategy')));
                return;
            }
            if ($('#BCPlan_BIProcessId').prop('required') && $('#BCPlan_BIProcessId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BIProcess')));
                return;
            }

            var modal = _modalManager.getModal();
            var bcPlan = _$bcPlanInformationForm.serializeFormToObject();
            
            // Collect RACI matrix data
            var raciMatrixData = {
                headers: [],
                activities: []
            };
            
            // Collect headers (roles)
            modal.find('#raciMatrix thead tr th').each(function(index) {
                if (index > 0) { // Skip first column (Activities/Roles)
                    raciMatrixData.headers.push($(this).text());
                }
            });
            
            // Collect activities and responsibilities
            modal.find('#raciTableBody tr').each(function() {
                var rowData = {
                    activity: $(this).data('activity'),
                    name: $(this).find('td:first').text().replace('â‹®â‹®', '').trim(),
                    roles: []
                };
                $(this).find('.raci-cell').each(function(index) {
                    var headerText = modal.find('#raciMatrix thead tr th').eq(index + 1).text();
                    rowData.roles.push({
                        role: headerText,
                        responsibility: $(this).text()
                    });
                });
                raciMatrixData.activities.push(rowData);
            });
            
            // Collect recovery strategies
            var selectedRecoveryStrategies = modal.find('#recoveryStrategiesSelect').val() || [];
            var recoveryStrategiesText = modal.find('#recoveryStrategiesSelect option:selected').map(function() {
                return $(this).text();
            }).get().join(', ');
            
            // Collect linked processes
            var selectedLinkedProcesses = modal.find('#linkedProcessesSelect').val() || [];
            var linkedProcessesText = modal.find('#linkedProcessesSelect option:selected').map(function() {
                return $(this).text();
            }).get().join(', ');
            
            // Collect teams
            var selectedTeams = modal.find('#teamsSelect').val() || [];
            var teamsText = modal.find('#teamsSelect option:selected').map(function() {
                return $(this).text();
            }).get().join(', ');
            
            // Add BCP Builder data to bcPlan object
            bcPlan.disruptionJson = JSON.stringify(raciMatrixData);
            bcPlan.recoveryStrategies = recoveryStrategiesText;
            bcPlan.linkedProcess = linkedProcessesText;
            bcPlan.teams = teamsText;
            
			 _modalManager.setBusy(true);
			 _bcPlansService.createOrEdit(
				bcPlan
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCPlanModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);