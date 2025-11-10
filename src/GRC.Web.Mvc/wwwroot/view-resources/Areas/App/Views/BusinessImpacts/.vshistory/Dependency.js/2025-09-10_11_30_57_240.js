ï»¿(function () {
    // External dependency variables - Global scope for event handlers
    var editModeExternalDependencies = null;
    var isExternalDependencyEditMode = false;
    var isExternalVendorLoading = false; // Flag to track vendor loading state
    
    $(function () {

        // Initialize page
        // LoadCompanies();

        var _businessImpactsService = abp.services.app.businessImpacts;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BusinessImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.BusinessImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.BusinessImpacts.Delete')
        };

        // External dependency edit mode variables - MOVED to global scope above

        var _OpenDependencyModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/BusinessImpacts/DependencyModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIProcesses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBIProcessModal'
        });


        // Handle company selection change
        $('#organizationUnitId').on('change', function (e) {
            var id = this.value;
            if (id) {
                GetDepartmentDependencies(id);
            } else {
                ClearDepartmentContent();
            }
        });

        // Load first company and its departments on page load (like ContextOfOrganizations)
        setTimeout(function () {
            debugger
            var firstCompany = $('#organizationUnitId option:first').val(); // Get the first company
            if (firstCompany) {
                $('#organizationUnitId').val(firstCompany);
                GetDepartmentDependencies(firstCompany);
            }
        }, 100);

        // Export report button
        $('#exportReport').on('click', function () {
            var companyId = $('#organizationUnitId').val();
            if (!companyId) {
                abp.notify.warn('Please select a company first');
                return;
            }
            ExportDependenciesReport(companyId);
        });

        function LoadCompanies() {
            // Load organization units (companies) - you may need to adjust this service call
            $.ajax({
                type: "GET",
                url: abp.appPath + 'App/BusinessImpacts/GetCompanies', // You'll need to implement this
                success: function (data) {
                    var $select = $('#organizationUnitId');
                    // $select.empty().append('<option value="">Select Company</option>');
                    debugger
                    if (data && data.result) {
                        $.each(data.result.result, function (index, item) {
                            $select.append($('<option></option>').val(item.id).text(item.displayName));
                        });
                    }
                },
                error: function () {
                    abp.notify.error('Error loading companies');
                }
            });
        }

        function GetDepartmentDependencies(companyId) {
            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BusinessImpacts/GetDepartments',
                dataType: "html",
                data: { Id: companyId },
                success: function (data) {
                    abp.ui.clearBusy();
                    $("#departmentTabs").html("");
                    $("#departmentTabContent").html("");

                    // Insert the returned HTML directly
                    $("#departmentContainer").html(data);

                    // Auto-load content for first department
                    var firstDeptId = $('#myTab .nav-link:first').attr('id');
                    var firstDeptTitle = $('#myTab .nav-link:first').data('title');

                    if (firstDeptId) {
                        LoadDependencyContent(firstDeptId, firstDeptTitle);
                    }

                    // Initialize tab click handlers
                    InitializeDepartmentTabHandlers();
                },
                error: function () {
                    abp.ui.clearBusy();
                    abp.notify.error('Error loading department dependencies');
                }
            });
        }

        function ClearDepartmentContent() {
            $("#departmentTabs").html('<div class="text-muted text-center p-4">Please select a company to view department dependencies</div>');
            $("#departmentTabContent").html('');
        }

        function LoadDependencyContent(departmentId, departmentName) {
            // Load specific department dependency content using DependencyBook method (same as ContextBook)
            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BusinessImpacts/DependencyBook',
                data: { id: departmentId },
                success: function (data) {
                    debugger
                    abp.ui.clearBusy();
                    $('#v-pills-home' + departmentId).html(data);
                },
                error: function () {
                    abp.ui.clearBusy();
                    abp.notify.error('Error loading department dependency content');
                }
            });
        }

        function ExportDependenciesReport(companyId) {
            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BusinessImpacts/ExportDependenciesReport',
                data: { companyId: companyId },
                success: function (data) {
                    abp.ui.clearBusy();
                    if (data.success) {
                        window.open(data.fileUrl, '_blank');
                        abp.notify.success('Dependencies report exported successfully');
                    } else {
                        abp.notify.error('Error exporting report');
                    }
                },
                error: function () {
                    abp.ui.clearBusy();
                    abp.notify.error('Error exporting dependencies report');
                }
            });
        }

        function InitializeDepartmentTabHandlers() {
            // Bootstrap tab event handler for proper tab switching (same as ContextOfOrganizations)
            $(document).off('shown.bs.tab', '#myTab .nav-link');
            $(document).on('shown.bs.tab', '#myTab .nav-link', function (e) {
                var departmentId = $(e.target).attr('id');
                var departmentName = $(e.target).data('title');

                if (departmentId && departmentName) {
                    LoadDependencyContent(departmentId, departmentName);
                }
            });
        }

        // Handle Add Dependency button clicks
        $(document).on('click', '.add-dependency-btn', function (e) {
            e.preventDefault();
            var dataTitle = $('.nav-link.active').data('title');

            var processId = $(this).data('process-id');
            var processName = $(this).data('process-name');
            var departmentId = $(this).data('department-id');
            var departmentName = dataTitle;
            _OpenDependencyModal.open({ processId: processId, processName: processName, departmentId: departmentId, departmentName: departmentName });
        });

        // Handle View Dependencies button clicks
        $(document).on('click', '.view-dependencies-btn', function (e) {
            e.preventDefault();

            var processId = $(this).data('process-id');
            var processName = $(this).data('process-name');

            ViewProcessDependencies(processId, processName);
        });

        // Dependency Modal Functions
        function OpenDependencyModal(processId, processName, departmentId, departmentName) {
            // Set modal data
            $('#currentProcessId').val(processId);
            $('#currentDepartmentId').val(departmentId);
            $('#modalProcessName').text(processName);
            $('#modalDepartmentName').text(departmentName);

            // Load departments for dropdowns
            LoadDepartmentsForModal();

            // Show modal
            $('#dependencyModal').modal('show');
        }

        function LoadDepartmentsForModal() {
            var companyId = $('#organizationUnitId').val();
            if (!companyId) return;

            $.ajax({
                type: "GET",
                url: abp.appPath + 'App/BusinessImpacts/GetAllDepartments',
                data: { companyId: companyId },
                success: function (data) {
                    var options = '';
                    if (data.result) {
                        $.each(data.result, function (index, dept) {
                            options += '<option value="' + dept.id + '">' + dept.displayName + '</option>';
                        });
                    }

                    $('#upstreamDepartments, #downstreamDepartments').html(options);
                    $('#upstreamDepartments, #downstreamDepartments').select2({
                        dropdownParent: $('#dependencyModal'),
                        placeholder: 'Select departments...',

                    });

                    $('#upstreamProcesses, #downstreamProcesses').select2({
                        dropdownParent: $('#dependencyModal'),
                        placeholder: 'Select processes...',

                    });
                },
                error: function () {
                    abp.notify.error('Error loading departments for modal');
                }
            });
        }

        // Handle department selection in modal to load processes
        $(document).on('change', '#UpDepartments', function () {
            console.log('Upstream department change detected');
            // Set flag to prevent premature table clearing during process loading
            isUpstreamDepartmentLoading = true;

            // Save current process selections before loading new processes
            var currentProcesses = $('#upstreamProcesses').val() || [];
            console.log('Saved current upstream processes:', currentProcesses);

            LoadProcessesForDepartments($(this).val(), '#upstreamProcesses', 'upstream', function (success) {
                console.log('Upstream process loading completed, success:', success);

                if (success && currentProcesses.length > 0) {
                    // Restore process selections that are still available
                    setTimeout(function () {
                        var availableProcesses = $('#upstreamProcesses option').map(function () { return this.value; }).get();
                        var restoreProcesses = currentProcesses.filter(function (id) {
                            return availableProcesses.includes(id);
                        });
                        console.log('Restoring upstream processes:', restoreProcesses);

                        if (restoreProcesses.length > 0) {
                            // Reset flag before triggering change to allow table update
                            isUpstreamDepartmentLoading = false;
                            $('#upstreamProcesses').val(restoreProcesses).trigger('change');
                        } else {
                            // Reset flag but don't clear table if it has JSON data
                            isUpstreamDepartmentLoading = false;
                            console.log('No processes to restore, but keeping existing table if it has JSON data');
                            // Only trigger change if table is actually empty (no JSON data)
                            var hasJSONData = $('#upstreamTableBody tr').length > 0;
                            if (!hasJSONData) {
                                $('#upstreamProcesses').trigger('change');
                            }
                        }
                    }, 100);
                } else {
                    // Reset flag when no restoration needed
                    setTimeout(function () {
                        isUpstreamDepartmentLoading = false;
                        // Trigger change to update table (likely clear it)
                        $('#upstreamProcesses').trigger('change');
                    }, 100);
                }
            });
        });

        $(document).on('change', '#DnDepartments', function () {
            console.log('Downstream department change detected');
            // Set flag to prevent premature table clearing during process loading
            isDownstreamDepartmentLoading = true;

            // Save current process selections before loading new processes
            var currentProcesses = $('#downstreamProcesses').val() || [];
            console.log('Saved current downstream processes:', currentProcesses);

            LoadProcessesForDepartments($(this).val(), '#downstreamProcesses', 'downstream', function (success) {
                console.log('Downstream process loading completed, success:', success);

                if (success && currentProcesses.length > 0) {
                    // Restore process selections that are still available
                    setTimeout(function () {
                        var availableProcesses = $('#downstreamProcesses option').map(function () { return this.value; }).get();
                        var restoreProcesses = currentProcesses.filter(function (id) {
                            return availableProcesses.includes(id);
                        });
                        console.log('Restoring downstream processes:', restoreProcesses);

                        if (restoreProcesses.length > 0) {
                            // Reset flag before triggering change to allow table update
                            isDownstreamDepartmentLoading = false;
                            $('#downstreamProcesses').val(restoreProcesses).trigger('change');
                        } else {
                            // Reset flag even if no processes to restore
                            isDownstreamDepartmentLoading = false;
                            // Trigger change with empty selection to clear table
                            $('#downstreamProcesses').trigger('change');
                        }
                    }, 100);
                } else {
                    // Reset flag but don't clear table if it has JSON data
                    isDownstreamDepartmentLoading = false;
                    console.log('No processes to restore, but keeping existing downstream table if it has JSON data');
                    // Only trigger change if table is actually empty (no JSON data)
                    var hasJSONData = $('#downstreamTableBody tr').length > 0;
                    if (!hasJSONData) {
                        $('#downstreamProcesses').trigger('change');
                    }
                }
            });
        });

        function LoadProcessesForDepartments(departmentIds, processSelectId, type, callback) {
            console.log('=== LoadProcessesForDepartments called ===');
            console.log('Department IDs:', departmentIds);
            console.log('Target selector:', processSelectId);
            console.log('Type:', type);
            console.log('Has callback:', !!callback);

            if (!departmentIds || departmentIds.length === 0) {
                console.log('No departments provided, disabling dropdown');
                $(processSelectId).prop('disabled', true);
                $(processSelectId).empty().append('<option value="">Select departments first</option>');
                $(processSelectId).trigger('change');
                if (callback) callback(false);
                return;
            }

            console.log('Making AJAX call to GetProcessesByDepartments with:', departmentIds);

            var requestData = { departmentIds: departmentIds };
            var jsonData = JSON.stringify(requestData);
            console.log('Request data object:', requestData);
            console.log('JSON string being sent:', jsonData);

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BusinessImpacts/GetProcessesByDepartments',
                data: jsonData,
                contentType: "application/json; charset=utf-8",
                success: function (response) {
                    debugger
                    console.log('=== AJAX Success Response ===');
                    console.log('Full response:', response);
                    console.log('Response.success:', response.success);
                    console.log('Response.result length:', response.result ? response.result.result.length : 'N/A');

                    if (response.success && response.result) {
                        console.log('Calling PopulateProcessDropdown with', response.result.result.length, 'processes');
                        PopulateProcessDropdown(response.result.result, processSelectId);
                        console.log('Process dropdown populated, calling callback with success=true');
                        if (callback) callback(true, response.result);
                    } else {
                        console.error('Failed to load processes - success:', response.success, 'message:', response.message);
                        $(processSelectId).prop('disabled', true);
                        $(processSelectId).empty().append('<option value="">No processes found</option>');
                        if (callback) callback(false);
                    }
                },
                error: function (xhr, status, error) {
                    console.error('=== AJAX Error ===');
                    console.error('Status:', status);
                    console.error('Error:', error);
                    console.error('Response text:', xhr.responseText);

                    $(processSelectId).prop('disabled', true);
                    $(processSelectId).empty().append('<option value="">Error loading processes</option>');
                    if (callback) callback(false);
                }
            });
        }

        function PopulateProcessDropdown(processes, targetSelector) {
            $(targetSelector).empty();
            $(targetSelector).prop('disabled', false);

            // Add default option
            $(targetSelector).append('<option value="">Select processes</option>');

            // Group processes by department
            var groupedProcesses = {};
            $.each(processes, function (index, process) {
                var deptName = process.organizationUnitDisplayName || 'Unknown Department';

                if (!groupedProcesses[deptName]) {
                    groupedProcesses[deptName] = [];
                }
                groupedProcesses[deptName].push(process);
            });

            // Add optgroups for each department
            $.each(groupedProcesses, function (deptName, deptProcesses) {
                var optgroup = $('<optgroup>').attr('label', deptName);

                $.each(deptProcesses, function (index, process) {
                    var option = $('<option>')
                        .val(process.id)
                        .text(process.title)
                        .data('department', deptName)
                        .data('department-id', process.organizationUnitId || process.OrganizationUnitId); // Store department ID
                    optgroup.append(option);

                    // Log process structure for debugging
                    console.log('Process option created:', {
                        id: process.id,
                        title: process.title,
                        departmentName: deptName,
                        departmentId: process.organizationUnitId || process.OrganizationUnitId,
                        fullProcess: process
                    });
                });

                $(targetSelector).append(optgroup);
            });

            // Reinitialize Select2 if present
            if ($(targetSelector).hasClass('select2-hidden-accessible')) {
                $(targetSelector).trigger('change');
            }
        }

        // Flags to track when departments are being loaded to avoid premature table clearing
        var isUpstreamDepartmentLoading = false;
        var isDownstreamDepartmentLoading = false;

        // Flags to track when JSON data is being loaded to prevent table hiding
        var isUpstreamJSONLoading = false;
        var isDownstreamJSONLoading = false;

        // Handle process selection to show dependency table
        $(document).on('change', '#upstreamProcesses', function () {
            // If upstream departments are being loaded, don't clear table immediately
            if (isUpstreamDepartmentLoading) {
                console.log('Upstream department loading in progress, deferring upstream table update');
                return;
            }

            var selectedProcesses = $(this).val() || [];
            var existingProcesses = [];

            // Get currently displayed processes in table
            $('#upstreamTableBody tr').each(function () {
                var processId = $(this).data('process-id');
                if (processId) {
                    existingProcesses.push(String(processId));
                }
            });

            // Convert selected processes to strings for comparison
            var selectedProcessesStr = selectedProcesses.map(function (id) { return String(id); }).sort();
            var existingProcessesStr = existingProcesses.sort();

            console.log('Upstream process change - Selected:', selectedProcessesStr, 'Existing in table:', existingProcessesStr);

            // Only skip recreation if the selections exactly match what's already displayed
            if (selectedProcessesStr.length === existingProcessesStr.length &&
                selectedProcessesStr.every(function (val, index) { return val === existingProcessesStr[index]; })) {
                console.log('Upstream table already shows the correct processes, no update needed');
                return;
            }

            console.log('Updating upstream table to match process selection');
            console.log('Selected processes for table update:', selectedProcessesStr);
            UpdateDependencyTable('upstream');
        });

        $(document).on('change', '#downstreamProcesses', function () {
            // If downstream departments are being loaded, don't clear table immediately
            if (isDownstreamDepartmentLoading) {
                console.log('Downstream department loading in progress, deferring downstream table update');
                return;
            }

            var selectedProcesses = $(this).val() || [];
            var existingProcesses = [];

            // Get currently displayed processes in table
            $('#downstreamTableBody tr').each(function () {
                var processId = $(this).data('process-id');
                if (processId) {
                    existingProcesses.push(String(processId));
                }
            });

            // Convert selected processes to strings for comparison
            var selectedProcessesStr = selectedProcesses.map(function (id) { return String(id); }).sort();
            var existingProcessesStr = existingProcesses.sort();

            console.log('Downstream process change - Selected:', selectedProcessesStr, 'Existing in table:', existingProcessesStr);

            // Only skip recreation if the selections exactly match what's already displayed
            if (selectedProcessesStr.length === existingProcessesStr.length &&
                selectedProcessesStr.every(function (val, index) { return val === existingProcessesStr[index]; })) {
                console.log('Downstream table already shows the correct processes, no update needed');
                return;
            }

            console.log('Updating downstream table to match process selection');
            console.log('Selected processes for downstream table update:', selectedProcessesStr);
            UpdateDependencyTable('downstream');
        });

        function UpdateDependencyTable(type) {
            console.log('=== UpdateDependencyTable called for:', type, '===');
            var processSelectId = '#' + type + 'Processes';
            var tableContainerId = '#' + type + 'TableContainer';
            var tableBodyId = '#' + type + 'TableBody';
            var deptCountId = '#' + type + 'DeptCount';
            var processCountId = '#' + type + 'ProcessCount';

            console.log('Process select ID:', processSelectId);
            console.log('Process dropdown exists?', $(processSelectId).length);

            var selectedProcesses = $(processSelectId).val();
            console.log('Selected processes raw:', selectedProcesses);
            console.log('Selected processes type:', typeof selectedProcesses);

            if (!selectedProcesses || selectedProcesses.length === 0) {
                // Don't hide table if we're currently loading JSON data
                var isJSONLoading = (type === 'upstream' && isUpstreamJSONLoading) || (type === 'downstream' && isDownstreamJSONLoading);
                if (isJSONLoading) {
                    console.log('No processes selected but JSON loading in progress, keeping table visible for:', type);
                    return;
                } else {
                    console.log('No processes selected, hiding table:', tableContainerId);
                    $(tableContainerId).hide();
                    return;
                }
            }

            console.log('Processes selected, proceeding with table creation...');

            // Preserve existing dependency levels before clearing table
            var existingLevels = {};
            $(tableBodyId + ' tr').each(function () {
                var processId = $(this).data('process-id');
                var level = $(this).find('.dependency-slider').val();
                if (processId && level) {
                    existingLevels[processId] = parseInt(level);
                }
            });
            console.log('Preserving existing dependency levels:', existingLevels);

            // Clear existing table
            $(tableBodyId).html('');

            // Group processes by department
            var processGroups = {};
            var uniqueDepartments = new Set();

            $.each(selectedProcesses, function (index, processId) {
                var processOption = $(processSelectId + ' option[value="' + processId + '"]');
                var processName = processOption.text();
                var departmentName = processOption.data('department');
                var departmentId = processOption.data('department-id');

                console.log('Processing process ID:', processId);
                console.log('  - Option found?', processOption.length);
                console.log('  - Process name:', processName);
                console.log('  - Department name from data():', departmentName);
                console.log('  - Department ID from data():', departmentId);
                console.log('  - Option HTML:', processOption[0] ? processOption[0].outerHTML : 'Not found');

                uniqueDepartments.add(departmentName);

                if (!processGroups[departmentName]) {
                    processGroups[departmentName] = [];
                }
                processGroups[departmentName].push({
                    id: processId,
                    name: processName,
                    departmentId: departmentId
                });
            });

            console.log('Process groups:', processGroups);
            console.log('Unique departments:', Array.from(uniqueDepartments));

            // Create table rows with rowspan for departments (same structure as JSON loading)
            var rowIndex = 0;
            $.each(processGroups, function (departmentName, processes) {
                console.log('Creating rows for department:', departmentName, 'with', processes.length, 'processes');

                $.each(processes, function (processIndex, process) {
                    var isFirstProcessInDept = processIndex === 0;
                    var departmentRowspan = processes.length;

                    // Get existing level or default to 2
                    var dependencyLevel = existingLevels[process.id] || 2;

                    var row = '<tr data-process-id="' + process.id + '" data-type="' + type + '" data-department-id="' + process.departmentId + '">';

                    // Add department cell only for first process in department (with rowspan)
                    if (isFirstProcessInDept) {
                        if (departmentRowspan > 1) {
                            row += '<td class="align-middle" rowspan="' + departmentRowspan + '"><strong>' + departmentName + '</strong></td>';
                        } else {
                            row += '<td class="align-middle"><strong>' + departmentName + '</strong></td>';
                        }
                    }

                    row += '<td class="align-middle">' + process.name + '</td>';
                    row += '<td class="text-center">';
                    row += '  <div class="dependency-level-container">';
                    var sliderClass = type === 'upstream' ? 'dependency-slider upstream-slider' : 'dependency-slider downstream-slider';
                    row += '    <input type="range" class="form-control-range ' + sliderClass + '" id="modal_slider_' + rowIndex + '" min="1" max="3" value="' + dependencyLevel + '" data-process-id="' + process.id + '" data-type="' + type + '">';
                    row += '    <div class="slider-labels mt-1">';
                    row += '      <span class="badge1 badge-success level-low' + (dependencyLevel == 1 ? ' active' : '') + '">Low</span>';
                    row += '      <span class="badge1 badge-warning level-medium' + (dependencyLevel == 2 ? ' active' : '') + '">Medium</span>';
                    row += '      <span class="badge1 badge-danger level-high' + (dependencyLevel == 3 ? ' active' : '') + '">High</span>';
                    row += '    </div>';
                    row += '  </div>';
                    row += '</td>';
                    row += '</tr>';

                    $(tableBodyId).append(row);
                    rowIndex++;

                    console.log('Added row for process:', process.name, 'with level:', dependencyLevel);
                });
            });

            // Update counts
            $(deptCountId).text(uniqueDepartments.size);
            $(processCountId).text(selectedProcesses.length);

            console.log('Final table - Departments:', uniqueDepartments.size, 'Processes:', selectedProcesses.length);

            // Show table and initialize sliders
            console.log('Attempting to show table container:', tableContainerId);
            console.log('Table container exists?', $(tableContainerId).length);
            console.log('Table container display before show:', $(tableContainerId).css('display'));

            // Check parent containers
            var $container = $(tableContainerId);
            var parents = $container.parentsUntil('body').add('body');
            console.log('Parent containers check:');
            parents.each(function (index, element) {
                var $el = $(element);
                var tag = element.tagName.toLowerCase();
                var id = element.id ? '#' + element.id : '';
                var classes = element.className ? '.' + element.className.replace(/ /g, '.') : '';
                var display = $el.css('display');
                var visibility = $el.css('visibility');
                var opacity = $el.css('opacity');
                console.log(`${index}: ${tag}${id}${classes} - display:${display}, visibility:${visibility}, opacity:${opacity}, visible:${$el.is(':visible')}`);
            });

            $(tableContainerId).show();

            console.log('Table container display after show:', $(tableContainerId).css('display'));
            console.log('Table container visible?', $(tableContainerId).is(':visible'));
            console.log('Table container visibility:', $(tableContainerId).css('visibility'));
            console.log('Table container opacity:', $(tableContainerId).css('opacity'));

            // Check if we're in the correct tab
            var isUpstream = tableContainerId === '#upstreamTableContainer';
            var expectedTab = isUpstream ? '#v-pills-upstream' : '#v-pills-downstream';
            var $expectedTab = $(expectedTab);
            var isActiveTab = $expectedTab.hasClass('active') || $expectedTab.hasClass('show');
            console.log('Expected tab:', expectedTab, 'Is active:', isActiveTab, 'Classes:', $expectedTab.attr('class'));

            // If we're updating a table that's not in the active tab, ensure tab is visible
            if (!isActiveTab) {
                console.log('Table container is not in active tab, checking tab pane visibility');
                console.log('Tab pane display:', $expectedTab.css('display'));
                console.log('Tab pane visible:', $expectedTab.is(':visible'));
            }

            // Initialize sliders (same as JSON loading functions)
            InitializeDependencySliders();

            // Double check after initialization
            setTimeout(function () {
                console.log('Table container display after timeout:', $(tableContainerId).css('display'));
                console.log('Table container visible after timeout?', $(tableContainerId).is(':visible'));
            }, 50);
        }

        function InitializeDependencySliders() {
            console.log('Initializing dependency sliders...');
            var upstreamSliders = $('.upstream-slider');
            var downstreamSliders = $('.downstream-slider');
            console.log('Found', upstreamSliders.length, 'upstream sliders');
            console.log('Found', downstreamSliders.length, 'downstream sliders');

            // Initialize upstream sliders
            upstreamSliders.off('input').on('input', function () {
                var slider = $(this);
                var value = parseInt(slider.val());
                var container = slider.closest('.dependency-level-container');
                var processId = slider.data('process-id');
                var type = 'upstream';

                console.log('Upstream slider changed - Process ID:', processId, 'New Level:', value);

                // Update badge states
                container.find('.badge1').removeClass('active');
                if (value === 1) {
                    container.find('.level-low').addClass('active');
                } else if (value === 2) {
                    container.find('.level-medium').addClass('active');
                } else if (value === 3) {
                    container.find('.level-high').addClass('active');
                }

                // Update tab badge with highest level after slider change
                if (window.updateTabHighestLevel) {
                    window.updateTabHighestLevel(type);
                    console.log('Updated upstream tab highest level');
                } else {
                    console.warn('updateTabHighestLevel function not found');
                }
            });

            // Initialize downstream sliders
            downstreamSliders.off('input').on('input', function () {
                var slider = $(this);
                var value = parseInt(slider.val());
                var container = slider.closest('.dependency-level-container');
                var processId = slider.data('process-id');
                var type = 'downstream';

                console.log('Downstream slider changed - Process ID:', processId, 'New Level:', value);

                // Update badge states
                container.find('.badge1').removeClass('active');
                if (value === 1) {
                    container.find('.level-low').addClass('active');
                } else if (value === 2) {
                    container.find('.level-medium').addClass('active');
                } else if (value === 3) {
                    container.find('.level-high').addClass('active');
                }

                // Update tab badge with highest level after slider change
                if (window.updateTabHighestLevel) {
                    window.updateTabHighestLevel(type);
                    console.log('Updated downstream tab highest level');
                } else {
                    console.warn('updateTabHighestLevel function not found');
                }
            });

            console.log('Dependency sliders initialized successfully');
        }

        function CreateDependencyTableRow(departmentName, process, type) {
            var rowId = type + '_' + process.id;

            var row = '<tr data-process-id="' + process.id + '" data-type="' + type + '">';
            row += '<td>' + departmentName + '</td>';
            row += '<td>' + process.name + '</td>';
            row += '<td>';
            row += '  <div class="dependency-level-container">';
            row += '    <input type="range" class="form-control-range dependency-slider" id="slider_' + rowId + '" min="1" max="3" value="2" data-process-id="' + process.id + '" data-type="' + type + '">';
            row += '    <div class="slider-labels">';
            row += '      <span class="badge level-low" data-level="1">Low</span>';
            row += '      <span class="badge level-medium active" data-level="2">Medium</span>';
            row += '      <span class="badge level-high" data-level="3">High</span>';
            row += '    </div>';
            row += '  </div>';
            row += '</td>';
            row += '</tr>';

            return row;
        }

        // Handle dependency level slider changes - REMOVED: Conflicted with InitializeDependencySliders()
        // $(document).on('input', '.dependency-slider', function () {
        //     var level = $(this).val();
        //     var row = $(this).closest('tr');
        //     var badges = row.find('.slider-labels .badge');
        //
        //     badges.removeClass('active');
        //     badges.filter('[data-level="' + level + '"]').addClass('active');
        // });


        // Save Dependencies
        $(document).on('click', '#saveDependencies', function () {
            SaveProcessDependencies();
        });

        function SaveProcessDependencies() {
            var processId = $('#currentProcessId').val();
            var upstreamDeps = CollectDependencyData('upstream');
            var downstreamDeps = CollectDependencyData('downstream');
            var externalDeps = CollectDependencyData('external');

            console.log('Saving dependencies - Process ID:', processId);
            console.log('Upstream dependencies:', upstreamDeps);
            console.log('Downstream dependencies:', downstreamDeps);
            console.log('External dependencies:', externalDeps);

            abp.ui.setBusy($('#dependencyModal'));

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BusinessImpacts/SaveProcessDependencies',
                data: {
                    processId: processId,
                    upstreamDependencies: JSON.stringify(upstreamDeps),
                    downstreamDependencies: JSON.stringify(downstreamDeps),
                    externalDependencies: JSON.stringify(externalDeps)
                },
                success: function (data) {
                    abp.ui.clearBusy($('#dependencyModal'));
                    if (data.success) {
                        abp.notify.success('All dependencies (upstream, downstream, and external) saved successfully');
                        $('#dependencyModal').modal('hide');
                    } else {
                        abp.notify.error(data.message || 'Error saving dependencies');
                    }
                },
                error: function () {
                    abp.ui.clearBusy($('#dependencyModal'));
                    abp.notify.error('Error saving dependencies');
                }
            });
        }

        function CollectDependencyData(type) {
            console.log('=== CollectDependencyData called for type:', type, '===');
            var dependencies = [];
            var tableBodyId = '#' + type + 'TableBody';
            var tableSelector = tableBodyId + ' tr';

            console.log('Looking for rows in:', tableSelector);
            var rows = $(tableSelector);
            console.log('Found', rows.length, 'rows to process');

            if (type === 'external') {
                // Handle external dependencies (vendor-service based)
                rows.each(function (index) {
                    var row = $(this);
                    var slider = row.find('.external-dependency-slider');

                    if (slider.length > 0) {
                        var vendorId = parseInt(slider.data('vendor-id'));
                        var serviceName = slider.data('service-name');
                        var level = parseInt(slider.val());

                        // Extract vendor name from the first cell (might have rowspan)
                        var vendorCell = row.find('td:first');
                        var vendorName = vendorCell.text().trim();

                        console.log('External Row', index + 1, '- Processing:', {
                            vendorId: vendorId,
                            vendorName: vendorName,
                            serviceName: serviceName,
                            level: level,
                            type: type
                        });

                        // Build the external dependency object
                        var dependency = {
                            VendorId: vendorId,
                            VendorName: vendorName,
                            ServiceName: serviceName,
                            DependencyLevel: level,
                            Type: 'External'
                        };

                        dependencies.push(dependency);
                        console.log('Added external dependency:', dependency);
                    }
                });
            } else {
                // Handle upstream/downstream dependencies (process based)
                rows.each(function (index) {
                    var row = $(this);
                    var processId = row.data('process-id');
                    var sliderClass = type === 'upstream' ? '.upstream-slider' : '.downstream-slider';
                    var level = row.find(sliderClass).val();

                    // Handle rowspan properly - check if first cell has a department or is the process cell
                    var firstCell = row.find('td:first');
                    var secondCell = row.find('td:nth-child(2)');

                    var departmentName = '';
                    var processTitle = '';

                    // If there are two cells, first is department, second is process
                    if (secondCell.length > 0) {
                        departmentName = firstCell.text().trim();
                        processTitle = secondCell.text().trim();
                    } else {
                        // Only one cell means this row is under a rowspan department
                        // Get department name from the previous row that has the rowspan
                        var prevRowWithDept = row.prevAll('tr').find('td[rowspan]').first();
                        departmentName = prevRowWithDept.length > 0 ? prevRowWithDept.text().trim() : '';
                        processTitle = firstCell.text().trim();
                    }

                    console.log('Row', index + 1, '- Processing:', {
                        processId: processId,
                        level: level,
                        departmentName: departmentName,
                        processTitle: processTitle,
                        type: type
                    });

                    // Get department ID from row data attribute
                    var departmentId = row.data('department-id');

                    // Build the dependency object in PascalCase format as required by server
                    var dependency = {
                        ProcessId: parseInt(processId),
                        ProcessTitle: processTitle,
                        DepartmentId: parseInt(departmentId) || null,
                        DepartmentName: departmentName,
                        DependencyLevel: parseInt(level),
                        Type: type.charAt(0).toUpperCase() + type.slice(1) // "Upstream" or "Downstream"
                    };

                    dependencies.push(dependency);
                    console.log('Added dependency:', dependency);
                });
            }

            console.log('=== CollectDependencyData completed ===');
            console.log('Total dependencies collected:', dependencies.length);
            console.log('Dependencies:', dependencies);
            return dependencies;
        }

        function ViewProcessDependencies(processId, processName) {
            // Implementation for viewing existing dependencies
            abp.notify.info('View Dependencies functionality will be implemented');
        }

        // Functions for _DependencyModal.cshtml
        window.LoadUpstreamDependenciesInModal = function (jsonData) {
            if (!jsonData) return;

            try {
                var dependencies = JSON.parse(jsonData);
                console.log('Loading upstream dependencies in modal:', dependencies);

                PopulateUpstreamTableFromJSON(dependencies);

            } catch (e) {
                console.error('Error loading upstream dependencies in modal:', e);
            }
        };

        window.LoadDownstreamDependenciesInModal = function (jsonData) {
            if (!jsonData) return;

            try {
                var dependencies = JSON.parse(jsonData);
                console.log('Loading downstream dependencies in modal:', dependencies);

                PopulateDownstreamTableFromJSON(dependencies);

            } catch (e) {
                console.error('Error loading downstream dependencies in modal:', e);
            }
        };

        function PopulateUpstreamTableFromJSON(dependencies) {
            var tableBody = $('#upstreamTableBody');
            tableBody.empty();

            console.log('=== PopulateUpstreamTableFromJSON ===');
            console.log('Total dependencies received:', dependencies.length);

            // Group dependencies by department for rowspan
            var groupedDependencies = {};
            var upstreamDeps = [];

            $.each(dependencies, function (index, dep) {
                console.log('Processing dependency', index + 1, ':', dep);

                // Check both lowercase and uppercase property names (same as ProcessVC)
                var depType = dep.type || dep.Type;
                console.log('Dependency type:', depType);

                if (depType === 'Upstream') {
                    var processId = dep.processId || dep.ProcessId;
                    var departmentId = dep.departmentId || dep.DepartmentId;
                    var departmentName = dep.departmentName || dep.DepartmentName;
                    var processTitle = dep.processTitle || dep.ProcessTitle;
                    var dependencyLevel = dep.dependencyLevel || dep.DependencyLevel;

                    console.log('Upstream dependency found:');
                    console.log('  - Process ID:', processId);
                    console.log('  - Department ID:', departmentId);
                    console.log('  - Department Name:', departmentName);
                    console.log('  - Process Title:', processTitle);
                    console.log('  - Dependency Level:', dependencyLevel);

                    var depData = {
                        processId: processId,
                        departmentId: departmentId,
                        departmentName: departmentName,
                        processTitle: processTitle,
                        dependencyLevel: dependencyLevel
                    };

                    upstreamDeps.push(depData);

                    // Group by department for rowspan
                    var deptKey = departmentId + '_' + departmentName;
                    console.log('  - Department key:', deptKey);

                    if (!groupedDependencies[deptKey]) {
                        groupedDependencies[deptKey] = {
                            departmentId: departmentId,
                            departmentName: departmentName,
                            processes: []
                        };
                        console.log('  - Created new department group:', deptKey);
                    }
                    groupedDependencies[deptKey].processes.push(depData);
                    console.log('  - Added to department group. Total processes in', deptKey + ':', groupedDependencies[deptKey].processes.length);
                } else {
                    console.log('  - Skipping non-upstream dependency');
                }
            });

            console.log('Final grouped dependencies:', groupedDependencies);
            console.log('Total upstream deps found:', upstreamDeps.length);
            console.log('Total department groups:', Object.keys(groupedDependencies).length);

            var rowIndex = 0;
            var rowsAdded = 0;

            // Create table rows with rowspan for departments
            console.log('=== Creating Upstream Table Rows ===');
            $.each(groupedDependencies, function (deptKey, deptData) {
                console.log('Processing upstream department group:', deptKey, 'with', deptData.processes.length, 'processes');

                $.each(deptData.processes, function (processIndex, process) {
                    var isFirstProcessInDept = processIndex === 0;
                    var departmentRowspan = deptData.processes.length;

                    console.log('  Creating upstream row for process:', process.processTitle, 'in department:', deptData.departmentName);
                    console.log('  - First in dept:', isFirstProcessInDept, 'Rowspan:', departmentRowspan);

                    var row = `<tr data-process-id="${process.processId}" data-department-id="${process.departmentId}">`;

                    // Add department cell only for first process in department (with rowspan)
                    if (isFirstProcessInDept) {
                        if (departmentRowspan > 1) {
                            row += `<td class="align-middle" rowspan="${departmentRowspan}"><strong>${deptData.departmentName}</strong></td>`;
                            console.log('  - Added upstream department cell with rowspan:', departmentRowspan);
                        } else {
                            row += `<td class="align-middle"><strong>${deptData.departmentName}</strong></td>`;
                            console.log('  - Added upstream department cell without rowspan');
                        }
                    } else {
                        console.log('  - Skipped upstream department cell (not first in group)');
                    }

                    row += `
                            <td class="align-middle">${process.processTitle}</td>
                            <td class="text-center">
                                <div class="dependency-level-container">
                                    <input type="range" 
                                           class="form-control-range dependency-slider" 
                                           id="modal_slider_${rowIndex}" 
                                           min="1" 
                                           max="3" 
                                           value="${process.dependencyLevel}" 
                                           data-process-id="${process.processId}">
                                    <div class="slider-labels mt-1">
                                        <span class="badge1 badge-success level-low ${process.dependencyLevel == 1 ? 'active' : ''}">Low</span>
                                        <span class="badge1 badge-warning level-medium ${process.dependencyLevel == 2 ? 'active' : ''}">Medium</span>
                                        <span class="badge1 badge-danger level-high ${process.dependencyLevel == 3 ? 'active' : ''}">High</span>
                                    </div>
                                </div>
                            </td>
                        </tr>`;

                    tableBody.append(row);
                    console.log('  - Appended upstream row to table. Total rows so far:', rowsAdded + 1);
                    rowIndex++;
                    rowsAdded++;
                });
            });

            console.log('=== Upstream Table Creation Complete ===');
            console.log('Total upstream rows added:', rowsAdded);

            if (rowsAdded > 0) {
                // Update table header counts
                var uniqueDepartments = Object.keys(groupedDependencies).length;
                $('#upstreamDeptCount').text(uniqueDepartments);
                $('#upstreamProcessCount').text(rowsAdded);

                // Extract unique department and process IDs for reverse population - FIXED VERSION
                var uniqueDepartmentIds = [];
                var uniqueProcessIds = [];

                console.log('=== Extracting Department IDs - FIXED VERSION ===');
                console.log('Total upstream deps to scan:', upstreamDeps.length);

                // Use for loop instead of $.each to ensure we process ALL dependencies
                for (var i = 0; i < upstreamDeps.length; i++) {
                    var dep = upstreamDeps[i];
                    console.log('Processing dep', i + 1, '- Dept:', dep.departmentName, 'Process:', dep.processTitle);

                    // Extract department ID
                    if (dep.departmentId != null && dep.departmentId !== undefined && dep.departmentId !== '') {
                        var deptIdString = String(dep.departmentId); // Convert to string for comparison
                        var alreadyExists = false;

                        // Check if this department ID already exists
                        for (var j = 0; j < uniqueDepartmentIds.length; j++) {
                            if (String(uniqueDepartmentIds[j]) === deptIdString) {
                                alreadyExists = true;
                                break;
                            }
                        }

                        if (!alreadyExists) {
                            uniqueDepartmentIds.push(dep.departmentId);
                            console.log('  â†’ Added unique department ID:', dep.departmentId, '(', dep.departmentName, ')');
                        } else {
                            console.log('  â†’ Department ID', dep.departmentId, 'already exists, skipping');
                        }
                    }

                    // Extract process ID
                    if (dep.processId != null && dep.processId !== undefined && dep.processId !== '') {
                        var procIdString = String(dep.processId); // Convert to string for comparison
                        var procAlreadyExists = false;

                        // Check if this process ID already exists
                        for (var k = 0; k < uniqueProcessIds.length; k++) {
                            if (String(uniqueProcessIds[k]) === procIdString) {
                                procAlreadyExists = true;
                                break;
                            }
                        }

                        if (!procAlreadyExists) {
                            uniqueProcessIds.push(dep.processId);
                            console.log('  â†’ Added unique process ID:', dep.processId, '(', dep.processTitle, ')');
                        } else {
                            console.log('  â†’ Process ID', dep.processId, 'already exists, skipping');
                        }
                    }
                }

                console.log('=== Final Extraction Results ===');
                console.log('Unique Department IDs found:', uniqueDepartmentIds);
                console.log('Unique Process IDs found:', uniqueProcessIds);

                console.log('Reverse populating upstream dropdowns - Departments:', uniqueDepartmentIds, 'Processes:', uniqueProcessIds);
                console.log('Department IDs type:', typeof uniqueDepartmentIds[0], 'Sample:', uniqueDepartmentIds[0]);

                // Set flag to prevent premature table hiding during JSON loading
                isUpstreamJSONLoading = true;

                // Convert department IDs to numbers if they're strings, filter out invalid values
                var departmentIdsAsNumbers = uniqueDepartmentIds
                    .filter(function (id) { return id != null && id !== ''; })
                    .map(function (id) {
                        var num = parseInt(id, 10);
                        console.log('Converting department ID:', id, 'â†’', num);
                        return num;
                    })
                    .filter(function (num) { return !isNaN(num); });

                console.log('Converted department IDs:', departmentIdsAsNumbers);

                // Select departments in UpDepartments dropdown (this will trigger LoadProcessesForDepartments)
                $('#UpDepartments').val(departmentIdsAsNumbers).trigger('change');
                console.log('Selected departments in dropdown:', $('#UpDepartments').val());

                // Load processes for selected departments, then select the specific processes
                LoadProcessesForDepartments(departmentIdsAsNumbers, '#upstreamProcesses', 'upstream', function (success, processData) {
                    console.log('LoadProcessesForDepartments callback - success:', success);

                    if (success) {
                        console.log('Processes loaded successfully, now selecting:', uniqueProcessIds);

                        // Only select process IDs if we have them from JSON data
                        if (uniqueProcessIds && uniqueProcessIds.length > 0) {
                            // Longer delay to ensure DOM is updated after AJAX response
                            setTimeout(function () {
                                console.log('Attempting to select process IDs:', uniqueProcessIds);
                                $('#upstreamProcesses').val(uniqueProcessIds).trigger('change');
                                console.log('Selected processes in dropdown:', $('#upstreamProcesses').val());

                                // Clear JSON loading flag after process selection is complete
                                isUpstreamJSONLoading = false;
                                console.log('Upstream JSON loading completed, flag cleared');
                            }, 300);
                        } else {
                            console.log('No process IDs to select from JSON data');
                            // Clear JSON loading flag even when no processes to select
                            isUpstreamJSONLoading = false;
                            console.log('Upstream JSON loading completed (no processes), flag cleared');
                        }
                    } else {
                        console.error('Failed to load processes for reverse population');
                        // Clear JSON loading flag on error
                        isUpstreamJSONLoading = false;
                        console.log('Upstream JSON loading failed, flag cleared');
                    }
                });

                // Show table and initialize sliders
                $('#upstreamTableContainer').show();

                // Update tab badge with highest level after loading data
                setTimeout(function () {
                    if (window.updateTabHighestLevel) {
                        window.updateTabHighestLevel('upstream');
                    }
                }, 100);
            }
        }

        function PopulateDownstreamTableFromJSON(dependencies) {
            var tableBody = $('#downstreamTableBody');
            tableBody.empty();

            console.log('=== PopulateDownstreamTableFromJSON ===');
            console.log('Total dependencies received for downstream:', dependencies.length);

            // Group dependencies by department for rowspan  
            var groupedDependencies = {};
            var downstreamDeps = [];

            $.each(dependencies, function (index, dep) {
                console.log('Processing downstream dependency', index + 1, ':', dep);

                // Check both lowercase and uppercase property names
                var depType = dep.type || dep.Type;
                console.log('Downstream dependency type:', depType);

                if (depType === 'Downstream') {
                    var processId = dep.processId || dep.ProcessId;
                    var departmentId = dep.departmentId || dep.DepartmentId;
                    var departmentName = dep.departmentName || dep.DepartmentName;
                    var processTitle = dep.processTitle || dep.ProcessTitle;
                    var dependencyLevel = dep.dependencyLevel || dep.DependencyLevel;

                    console.log('Downstream dependency found:');
                    console.log('- Process ID:', processId);
                    console.log('- Department ID:', departmentId);
                    console.log('- Department Name:', departmentName);
                    console.log('- Process Title:', processTitle);

                    // Check for duplicate department IDs with different names
                    if (groupedDependencies[departmentName]) {
                        var existingDeptId = groupedDependencies[departmentName][0].departmentId;
                        if (existingDeptId !== departmentId) {
                            console.warn('POTENTIAL DATA ISSUE: Same department name with different IDs!');
                            console.warn('Existing dept "' + departmentName + '" has ID:', existingDeptId);
                            console.warn('New dept "' + departmentName + '" has ID:', departmentId);
                        }
                    }
                    console.log('  - Dependency Level:', dependencyLevel);

                    var depData = {
                        processId: processId,
                        departmentId: departmentId,
                        departmentName: departmentName,
                        processTitle: processTitle,
                        dependencyLevel: dependencyLevel
                    };

                    downstreamDeps.push(depData);

                    // Group by department for rowspan
                    var deptKey = departmentId + '_' + departmentName;
                    if (!groupedDependencies[deptKey]) {
                        groupedDependencies[deptKey] = {
                            departmentId: departmentId,
                            departmentName: departmentName,
                            processes: []
                        };
                    }
                    groupedDependencies[deptKey].processes.push(depData);
                }
            });

            var rowIndex = 0;
            var rowsAdded = 0;

            // Create table rows with rowspan for departments
            $.each(groupedDependencies, function (deptKey, deptData) {
                $.each(deptData.processes, function (processIndex, process) {
                    var isFirstProcessInDept = processIndex === 0;
                    var departmentRowspan = deptData.processes.length;

                    var row = `<tr data-process-id="${process.processId}" data-department-id="${process.departmentId}">`;

                    // Add department cell only for first process in department (with rowspan)
                    if (isFirstProcessInDept) {
                        if (departmentRowspan > 1) {
                            row += `<td class="align-middle" rowspan="${departmentRowspan}"><strong>${deptData.departmentName}</strong></td>`;
                        } else {
                            row += `<td class="align-middle"><strong>${deptData.departmentName}</strong></td>`;
                        }
                    }

                    row += `
                            <td class="align-middle">${process.processTitle}</td>
                            <td class="text-center">
                                <div class="dependency-level-container">
                                    <input type="range" 
                                           class="form-control-range downstream-dependency-slider" 
                                           id="modal_downstream_slider_${rowIndex}" 
                                           min="1" 
                                           max="3" 
                                           value="${process.dependencyLevel}" 
                                           data-process-id="${process.processId}">
                                    <div class="slider-labels mt-1">
                                        <span class="badge1 badge-success level-low ${process.dependencyLevel == 1 ? 'active' : ''}">Low</span>
                                        <span class="badge1 badge-warning level-medium ${process.dependencyLevel == 2 ? 'active' : ''}">Medium</span>
                                        <span class="badge1 badge-danger level-high ${process.dependencyLevel == 3 ? 'active' : ''}">High</span>
                                    </div>
                                </div>
                            </td>
                        </tr>`;

                    tableBody.append(row);
                    rowIndex++;
                    rowsAdded++;
                });
            });

            if (rowsAdded > 0) {
                // Update table header counts
                var uniqueDepartments = Object.keys(groupedDependencies).length;
                $('#downstreamDeptCount').text(uniqueDepartments);
                $('#downstreamProcessCount').text(rowsAdded);

                // Extract unique department and process IDs for reverse population - FIXED VERSION
                var uniqueDepartmentIds = [];
                var uniqueProcessIds = [];

                console.log('=== Extracting Downstream Department IDs - FIXED VERSION ===');
                console.log('Total downstream deps to scan:', downstreamDeps.length);

                // Use for loop instead of $.each to ensure we process ALL dependencies
                for (var i = 0; i < downstreamDeps.length; i++) {
                    var dep = downstreamDeps[i];
                    console.log('Processing downstream dep', i + 1, '- Dept:', dep.departmentName, 'Process:', dep.processTitle);

                    // Extract department ID
                    if (dep.departmentId != null && dep.departmentId !== undefined && dep.departmentId !== '') {
                        var deptIdString = String(dep.departmentId); // Convert to string for comparison
                        var alreadyExists = false;

                        // Check if this department ID already exists
                        for (var j = 0; j < uniqueDepartmentIds.length; j++) {
                            if (String(uniqueDepartmentIds[j]) === deptIdString) {
                                alreadyExists = true;
                                break;
                            }
                        }

                        if (!alreadyExists) {
                            uniqueDepartmentIds.push(dep.departmentId);
                            console.log('  â†’ Added unique downstream department ID:', dep.departmentId, '(', dep.departmentName, ')');
                        } else {
                            console.log('  â†’ Downstream department ID', dep.departmentId, 'already exists, skipping');
                        }
                    }

                    // Extract process ID
                    if (dep.processId != null && dep.processId !== undefined && dep.processId !== '') {
                        var procIdString = String(dep.processId); // Convert to string for comparison
                        var procAlreadyExists = false;

                        // Check if this process ID already exists
                        for (var k = 0; k < uniqueProcessIds.length; k++) {
                            if (String(uniqueProcessIds[k]) === procIdString) {
                                procAlreadyExists = true;
                                break;
                            }
                        }

                        if (!procAlreadyExists) {
                            uniqueProcessIds.push(dep.processId);
                            console.log('  â†’ Added unique downstream process ID:', dep.processId, '(', dep.processTitle, ')');
                        } else {
                            console.log('  â†’ Downstream process ID', dep.processId, 'already exists, skipping');
                        }
                    }
                }

                console.log('=== Final Downstream Extraction Results ===');
                console.log('Unique Downstream Department IDs found:', uniqueDepartmentIds);
                console.log('Unique Downstream Process IDs found:', uniqueProcessIds);

                console.log('Reverse populating downstream dropdowns - Departments:', uniqueDepartmentIds, 'Processes:', uniqueProcessIds);
                console.log('Department IDs type:', typeof uniqueDepartmentIds[0], 'Sample:', uniqueDepartmentIds[0]);

                // Set flag to prevent premature table hiding during JSON loading
                isDownstreamJSONLoading = true;

                // Convert department IDs to numbers if they're strings, filter out invalid values
                var departmentIdsAsNumbers = uniqueDepartmentIds
                    .filter(function (id) { return id != null && id !== ''; })
                    .map(function (id) {
                        var num = parseInt(id, 10);
                        console.log('Converting department ID:', id, 'â†’', num);
                        return num;
                    })
                    .filter(function (num) { return !isNaN(num); });

                console.log('Converted department IDs:', departmentIdsAsNumbers);

                // Select departments in DnDepartments dropdown (this will trigger LoadProcessesForDepartments)
                $('#DnDepartments').val(departmentIdsAsNumbers).trigger('change');
                console.log('Selected departments in dropdown:', $('#DnDepartments').val());

                // Load processes for selected departments, then select the specific processes
                LoadProcessesForDepartments(departmentIdsAsNumbers, '#downstreamProcesses', 'downstream', function (success, processData) {
                    console.log('LoadProcessesForDepartments callback - success:', success);

                    if (success) {
                        console.log('Processes loaded successfully, now selecting:', uniqueProcessIds);

                        // Only select process IDs if we have them from JSON data
                        if (uniqueProcessIds && uniqueProcessIds.length > 0) {
                            // Longer delay to ensure DOM is updated after AJAX response
                            setTimeout(function () {
                                console.log('Attempting to select process IDs:', uniqueProcessIds);
                                $('#downstreamProcesses').val(uniqueProcessIds).trigger('change');
                                console.log('Selected processes in dropdown:', $('#downstreamProcesses').val());

                                // Clear JSON loading flag after process selection is complete
                                isDownstreamJSONLoading = false;
                                console.log('Downstream JSON loading completed, flag cleared');
                            }, 300);
                        } else {
                            console.log('No process IDs to select from JSON data');
                            // Clear JSON loading flag even when no processes to select
                            isDownstreamJSONLoading = false;
                            console.log('Downstream JSON loading completed (no processes), flag cleared');
                        }
                    } else {
                        console.error('Failed to load processes for reverse population');
                        // Clear JSON loading flag on error
                        isDownstreamJSONLoading = false;
                        console.log('Downstream JSON loading failed, flag cleared');
                    }
                });

                // Show table and initialize sliders
                $('#downstreamTableContainer').show();

                // Update tab badge with highest level after loading data
                setTimeout(function () {
                    if (window.updateTabHighestLevel) {
                        window.updateTabHighestLevel('downstream');
                    }
                }, 100);
            }
        }

        // Initialize empty state
        ClearDepartmentContent();
    });

    // ========== EXTERNAL DEPENDENCY EVENT HANDLERS ==========
    // Following the same pattern as upstream/downstream dependencies
    
    $(document).on('change', '#Vendors', function () {
        console.log('Vendor change detected');
        // Set flag to prevent premature table clearing during service loading
        isExternalVendorLoading = true;

        // Save current service selections before loading new services
        var currentServices = $('#Services').val() || [];
        console.log('Saved current services before vendor change:', currentServices);

        // Call LoadServicesForVendors with callback pattern like upstream/downstream
        LoadServicesForVendorsWithCallback($(this).val(), function (success) {
            console.log('Service loading completed, success:', success);

            // Check if we have pending services from edit mode (takes priority) or current services
            var servicesToRestore = window.pendingServiceSelection || currentServices;
            
            if (success && servicesToRestore && servicesToRestore.length > 0) {
                // Restore service selections that are still available
                setTimeout(function () {
                    var availableServices = $('#Services option').map(function () { return this.value; }).get();
                    var restoreServices = servicesToRestore.filter(function (service) {
                        return availableServices.includes(service);
                    });
                    
                    var isFromEditMode = !!window.pendingServiceSelection;
                    console.log('Restoring services:', restoreServices, isFromEditMode ? '(from edit mode)' : '(from current selection)');

                    if (restoreServices.length > 0) {
                        // Reset flag before triggering change to allow table update
                        isExternalVendorLoading = false;
                        $('#Services').val(restoreServices).trigger('change');
                        
                        // Clear pending selection after successful restoration
                        if (window.pendingServiceSelection) {
                            window.pendingServiceSelection = null;
                        }
                    } else {
                        // Reset flag even if no services to restore
                        isExternalVendorLoading = false;
                        console.log('No services to restore, but keeping existing table if it has JSON data');
                        // Only trigger change if table is actually empty (no JSON data)
                        var hasJSONData = $('#externalDependencyTable tbody tr').length > 0;
                        if (!hasJSONData) {
                            $('#Services').trigger('change');
                        }
                        
                        // Clear pending selection 
                        if (window.pendingServiceSelection) {
                            window.pendingServiceSelection = null;
                        }
                    }
                }, 100);
            } else {
                // Reset flag when no restoration needed
                setTimeout(function () {
                    isExternalVendorLoading = false;
                    // Trigger change to update table (likely clear it)
                    $('#Services').trigger('change');
                }, 100);
            }
        });
    });

    $(document).on('change', '#Services', function () {
        console.log('Services change detected');

        // Don't process if we're in the middle of vendor loading
        if (isExternalVendorLoading) {
            console.log('Skipping services change - vendor loading in progress');
            return;
        }

        var selectedServices = $(this).val();
        var selectedVendors = $('#Vendors').val();

        console.log('Processing services change:', {
            selectedServices: selectedServices,
            selectedVendors: selectedVendors,
            isEditMode: isExternalDependencyEditMode
        });

        // Debounce to prevent multiple rapid calls during service restoration
        setTimeout(function() {
            if (selectedServices && selectedServices.length > 0 && selectedVendors && selectedVendors.length > 0) {
                console.log('ðŸŽ¯ Creating external dependency table with vendors:', selectedVendors, 'services:', selectedServices);
                
                // Pass edit mode data if available
                var editModeData = isExternalDependencyEditMode ? editModeExternalDependencies : null;
                if (window.PopulateExternalDependencyTable) {
                    console.log('Calling PopulateExternalDependencyTable...');
                    window.PopulateExternalDependencyTable(selectedVendors, selectedServices, editModeData);
                } else {
                    console.error('PopulateExternalDependencyTable function not found on window object');
                }
                
                // Only clear edit mode flag after successful table population
                if (isExternalDependencyEditMode) {
                    console.log('Edit mode data used for table population, clearing flag for future changes');
                    isExternalDependencyEditMode = false;
                    editModeExternalDependencies = null;
                }
            } else {
                console.log('Hiding external table - insufficient selections:', {
                    selectedServices: selectedServices,
                    selectedVendors: selectedVendors
                });
                $('#externalTableContainer').hide();
            }
        }, 200);
    });

    // LoadServicesForVendors with callback pattern - following upstream/downstream pattern
    function LoadServicesForVendorsWithCallback(vendorIds, callback) {
        if (!vendorIds || vendorIds.length === 0) {
            $('#Services').prop('disabled', true);
            $('#Services').empty().append('<option value="">Select vendors first</option>');
            $('#externalTableContainer').hide();
            callback(false);
            return;
        }

        console.log('Loading services for vendors with callback:', vendorIds);
        $('#Services').prop('disabled', true);
        $('#Services').empty().append('<option value="">Loading...</option>');

        // Load services for each vendor individually to create optgroups
        var vendorServicesMap = {};
        var processedVendors = 0;
        var totalVendors = vendorIds.length;
        var hasErrors = false;

        // Get vendor names from dropdown
        var vendorData = {};
        $('#Vendors option:selected').each(function () {
            vendorData[$(this).val()] = $(this).text();
        });

        $.each(vendorIds, function (vendorIndex, vendorId) {
            $.ajax({
                url: abp.appPath + 'App/Vendors/GetServicesForVendors',
                type: 'POST',
                data: { vendorIds: [vendorId] },
                success: function (data) {
                    vendorServicesMap[vendorId] = data.result.result || [];
                    processedVendors++;
                    
                    if (processedVendors === totalVendors) {
                        // All vendor services loaded, now populate dropdown with optgroups
                        $('#Services').prop('disabled', false);
                        $('#Services').empty().append('<option value="">Select Services</option>');

                        // Create optgroups for each vendor
                        $.each(vendorIds, function (index, vendorId) {
                            var vendorName = vendorData[vendorId] || 'Unknown Vendor';
                            var services = vendorServicesMap[vendorId] || [];
                            
                            if (services.length > 0) {
                                var optgroup = $('<optgroup>').attr('label', vendorName);
                                $.each(services, function (serviceIndex, service) {
                                    optgroup.append('<option value="' + service + '">' + service + '</option>');
                                });
                                $('#Services').append(optgroup);
                            }
                        });

                        console.log('Services loading completed successfully');
                        callback(!hasErrors);
                    }
                },
                error: function (error) {
                    console.error('Error loading services for vendor', vendorId, ':', error);
                    vendorServicesMap[vendorId] = [];
                    hasErrors = true;
                    processedVendors++;
                    
                    if (processedVendors === totalVendors) {
                        $('#Services').prop('disabled', false);
                        $('#Services').empty().append('<option value="">Error loading services</option>');
                        console.log('Services loading completed with errors');
                        callback(false);
                    }
                }
            });
        });
    }

    // Global External Dependency Functions (called from _DependencyModal.cshtml)

    // LoadExternalDependenciesInModal - restored to Dependency.js to match upstream/downstream pattern  
    window.LoadExternalDependenciesInModal = function (jsonData) {
        if (!jsonData) return;

        try {
            var dependencies = JSON.parse(jsonData);
            console.log('Loading external dependencies in modal:', dependencies);

            if (dependencies && dependencies.length > 0) {
                // Store edit mode data globally for matrix population
                editModeExternalDependencies = dependencies;
                isExternalDependencyEditMode = true;

                // Extract unique vendor IDs and service names
                var vendorIds = [];
                var serviceNames = [];

                $.each(dependencies, function (index, dep) {
                    var vendorId = dep.VendorId || dep.vendorId;
                    var serviceName = dep.ServiceName || dep.serviceName;

                    if (vendorId && vendorIds.indexOf(vendorId) === -1) {
                        vendorIds.push(vendorId);
                    }

                    if (serviceName && serviceNames.indexOf(serviceName) === -1) {
                        serviceNames.push(serviceName);
                    }
                });

                // Store the services we need to select after vendor loading completes
                window.pendingServiceSelection = serviceNames;
                
                // Select vendors in dropdown - this will trigger the vendor change event
                $('#Vendors').val(vendorIds).trigger('change');
                
                // The services will be selected in the vendor change callback once loading completes
            }

        } catch (e) {
            console.error('Error loading external dependencies in modal:', e);
        }
    };

    //             $.each(dependencies, function (index, dep) {
    //                 var vendorId = dep.VendorId || dep.vendorId;
    //                 var vendorName = dep.VendorName || dep.vendorName;
    //                 var serviceName = dep.ServiceName || dep.serviceName;

    //                 if (vendorId && vendorIds.indexOf(vendorId) === -1) {
    //                     vendorIds.push(vendorId);
    //                     vendorData[vendorId] = vendorName;
    //                 }

    //                 if (serviceName && serviceNames.indexOf(serviceName) === -1) {
    //                     serviceNames.push(serviceName);
    //                 }
    //             });

    //             // Select vendors in dropdown
    //             $('#Vendors').val(vendorIds).trigger('change');

    //             // Wait for services to load with optgroups, then select them and populate table
    //             setTimeout(function () {
    //                 console.log('Waiting for vendor optgroups to load...');
    //                 // Services will be loaded in optgroups by LoadServicesForVendors function
    //                 // Just select the services after they're loaded

    //                 // Wait a bit more for optgroups to be populated
    //                 setTimeout(function () {
    //                     console.log('Selecting services after optgroups loaded:', serviceNames);
    //                     $('#Services').val(serviceNames).trigger('change');

    //                     // Wait for table to be populated, then set dependency levels
    //                     setTimeout(function () {
    //                         SetExternalDependencyLevels(dependencies);
    //                     }, 500);
    //                 }, 1000);
    //             }, 1500);
    //         }

    //     } catch (e) {
    //         console.error('Error loading external dependencies in modal:', e);
    //     }
    // };

    // COMMENTED OUT: LoadExternalDependenciesInModal function moved to _CreateOrEditModal.js to avoid duplication
    // window.LoadExternalDependenciesInModal = function (jsonData) {
    //     // This functionality has been moved to _CreateOrEditModal.js
    // };

    window.LoadUpstreamDependenciesInModal = function (jsonData) {
        if (window.LoadBIProcessUpstreamDependenciesFromJSON) {
            window.LoadBIProcessUpstreamDependenciesFromJSON(jsonData);
        } else {
            console.error('LoadBIProcessUpstreamDependenciesFromJSON function not available');
        }
    };

    window.LoadDownstreamDependenciesInModal = function (jsonData) {
        if (window.LoadBIProcessDownstreamDependenciesFromJSON) {
            window.LoadBIProcessDownstreamDependenciesFromJSON(jsonData);
        } else {
            console.error('LoadBIProcessDownstreamDependenciesFromJSON function not available');
        }
    };

    // COMMENTED OUT: Duplicate of SetExternalDependencyLevels in _CreateOrEditModal.js
    // function SetExternalDependencyLevels(dependencies) {
    //     console.log('SetExternalDependencyLevels called with dependencies:', dependencies);

    //     // Store edit mode data globally for table population
    //     editModeExternalDependencies = dependencies;
    //     isExternalDependencyEditMode = true;

    //     // The table will be populated with correct levels when services are selected
    //     // This function now just stores the data for later use
    //     console.log('External dependencies stored for edit mode table population');

    //     // Update tab badge after setting levels
    //     setTimeout(function () {
    //         if (window.updateTabHighestLevel) {
    //             window.updateTabHighestLevel('external');
    //         }
    //     }, 100);
    // }

    // COMMENTED OUT: Moved to _CreateOrEditModal.js to avoid duplication
    // window.InitializeDependencyModalEditMode = function() {
    // This function should be called when the dependency modal opens in edit mode
    // It will check for existing JSON data and load dependencies accordingly

    // Check for upstream dependencies JSON data (from hidden field)
    var upstreamJson = $('#hiddenUpstreamDependenciesJson').val();
    if (upstreamJson && upstreamJson !== '' && upstreamJson !== 'null') {
        console.log('Loading upstream dependencies from JSON:', upstreamJson);
        LoadUpstreamDependenciesInModal(upstreamJson);
    }

    // Check for downstream dependencies JSON data (from hidden field)
    var downstreamJson = $('#hiddenDownstreamDependenciesJson').val();
    if (downstreamJson && downstreamJson !== '' && downstreamJson !== 'null') {
        console.log('Loading downstream dependencies from JSON:', downstreamJson);
        LoadDownstreamDependenciesInModal(downstreamJson);
    }

    // Check for external dependencies JSON data (from hidden field)
    var externalJson = $('#hiddenExternalDependenciesJson').val();
    if (externalJson && externalJson !== '' && externalJson !== 'null') {
        console.log('Loading external dependencies from JSON:', externalJson);
        LoadExternalDependenciesInModal(externalJson);
    }


    // COMMENTED OUT: Moved to _CreateOrEditModal.js to avoid duplication
    // window.InitializeExternalDependencyEventHandlers = function () {
    // Handle vendor changes - COMMENTED OUT: Moved to _CreateOrEditModal.js
    // $('#Vendors').on('change', function () {
    //     LoadServicesForVendors($(this).val());
    // });

    // COMMENTED OUT: Service change handler moved to _CreateOrEditModal.js to avoid duplication
    // var serviceChangeTimeout;
    // $('#Services').on('change', function () {
    //     // This functionality has been moved to InitializeExternalDependencyEventHandlers() in _CreateOrEditModal.js
    // });
    // };

    // COMMENTED OUT: LoadServicesForVendors function moved to _CreateOrEditModal.js to avoid duplication
    /*
    function LoadServicesForVendors(vendorIds) {
        if (!vendorIds || vendorIds.length === 0) {
            $('#Services').prop('disabled', true);
            $('#Services').empty().append('<option value="">@L("SelectVendorsFirst")</option>');
            $('#Services').trigger('change');
            $('#externalTableContainer').hide();
            return;
        }

        // Save current service selections before loading new services
        var currentServices = $('#Services').val() || [];
        console.log('Saved current services before vendor change:', currentServices);

        $('#Services').prop('disabled', true);
        $('#Services').empty().append('<option value="">@L("Loading")</option>');

        // Load services for each vendor individually to create optgroups
        var vendorServicesMap = {};
        var processedVendors = 0;
        var totalVendors = vendorIds.length;

        // Get vendor names from dropdown
        var vendorData = {};
        $('#Vendors option:selected').each(function () {
            vendorData[$(this).val()] = $(this).text();
        });

        $.each(vendorIds, function (vendorIndex, vendorId) {
            $.ajax({
                url: abp.appPath + 'App/Vendors/GetServicesForVendors',
                type: 'POST',
                data: { vendorIds: [vendorId] }, // Get services for specific vendor
                success: function (data) {
                    vendorServicesMap[vendorId] = data.result.result || [];
                    processedVendors++;

                    if (processedVendors === totalVendors) {
                        // All vendor services loaded, now populate dropdown with optgroups
                        console.log('All vendor services loaded:', vendorServicesMap);
                        $('#Services').prop('disabled', false);
                        $('#Services').empty().append('<option value="">@L("SelectServices")</option>');

                        // Create optgroups for each vendor
                        $.each(vendorIds, function (index, vendorId) {
                            var vendorName = vendorData[vendorId] || 'Unknown Vendor';
                            var services = vendorServicesMap[vendorId] || [];

                            if (services.length > 0) {
                                var optgroup = $('<optgroup>').attr('label', vendorName);
                                $.each(services, function (serviceIndex, service) {
                                    optgroup.append('<option value="' + service + '">' + service + '</option>');
                                });
                                $('#Services').append(optgroup);
                            }
                        });

                        // Restore service selections that are still available
                        if (currentServices.length > 0) {
                            setTimeout(function () {
                                var availableServices = $('#Services option').map(function () { return this.value; }).get();
                                var restoreServices = currentServices.filter(function (service) {
                                    return availableServices.includes(service);
                                });
                                console.log('Restoring services:', restoreServices);

                                if (restoreServices.length > 0) {
                                    $('#Services').val(restoreServices).trigger('change');
                                    console.log('Services restored successfully:', restoreServices);
                                } else {
                                    console.log('No services to restore, triggering change to update table');
                                    $('#Services').trigger('change');
                                }
                            }, 100);
                        } else {
                            $('#Services').trigger('change');
                        }
                    }
                },
                error: function (error) {
                    console.error('Error loading services for vendor', vendorId, ':', error);
                    vendorServicesMap[vendorId] = []; // Set empty array on error
                    processedVendors++;

                    if (processedVendors === totalVendors) {
                        // Handle error case - show empty dropdown
                        $('#Services').prop('disabled', false);
                        $('#Services').empty().append('<option value="">@L("ErrorLoadingServices")</option>');
                    }
                }
            });
        });
    }
    */

    // COMMENTED OUT: Global variables to track external dependency edit mode moved to _CreateOrEditModal.js
    // var isExternalDependencyEditMode = false;
    // var editModeExternalDependencies = [];

    // COMMENTED OUT: PopulateExternalDependencyTable function moved to _CreateOrEditModal.js to avoid duplication
    /*
    function PopulateExternalDependencyTable(vendorIds, serviceNames, editModeData) {
        console.log('Populating external dependency table', vendorIds, serviceNames);

        var tableBody = $('#externalTableBody');
        tableBody.empty();

        if (!vendorIds || vendorIds.length === 0 || !serviceNames || serviceNames.length === 0) {
            $('#externalTableContainer').hide();
            return;
        }

        // Get vendor names from dropdown
        var vendorData = {};
        $('#Vendors option:selected').each(function () {
            vendorData[$(this).val()] = $(this).text();
        });

        // Check if we have edit mode data (from JSON loading)
        if (editModeData && editModeData.length > 0) {
            console.log('Using edit mode data for external dependencies:', editModeData);
            populateTableFromEditModeData(vendorIds, serviceNames, editModeData, vendorData, tableBody);
        } else {
            console.log('Using live data - loading services for each vendor');
            populateTableFromLiveData(vendorIds, serviceNames, vendorData, tableBody);
        }
    }

    function populateTableFromEditModeData(vendorIds, serviceNames, editModeData, vendorData, tableBody) {
        // Group edit mode data by vendor
        var vendorServiceMap = {};
        var totalServiceRows = 0;

        // Build vendor-service map from edit mode data
        $.each(editModeData, function (index, dependency) {
            var vendorId = dependency.VendorId || dependency.vendorId;
            var serviceName = dependency.ServiceName || dependency.serviceName;
            var dependencyLevel = dependency.DependencyLevel || dependency.dependencyLevel || 2;

            if (vendorId && serviceName) {
                if (!vendorServiceMap[vendorId]) {
                    vendorServiceMap[vendorId] = {
                        name: vendorData[vendorId] || 'Unknown Vendor',
                        services: []
                    };
                }
                vendorServiceMap[vendorId].services.push({
                    name: serviceName,
                    level: dependencyLevel
                });
            }
        });

        console.log('Edit mode vendor-service map:', vendorServiceMap);

        // Create table rows from edit mode data
        $.each(vendorIds, function (vendorIndex, vendorId) {
            if (vendorServiceMap[vendorId]) {
                var vendorInfo = vendorServiceMap[vendorId];
                var isFirstService = true;

                $.each(vendorInfo.services, function (serviceIndex, serviceInfo) {
                    var row = $('<tr>');

                    // Vendor column (with rowspan for first service)
                    if (isFirstService) {
                        var vendorCell = $('<td>').attr('rowspan', vendorInfo.services.length).text(vendorInfo.name);
                        row.append(vendorCell);
                        isFirstService = false;
                    }

                    // Service column
                    row.append($('<td>').text(serviceInfo.name));

                    // Dependency Level column
                    var levelCell = $('<td>').addClass('text-center');
                    var sliderContainer = $('<div>').addClass('dependency-level-container');

                    var slider = $('<input>')
                        .attr('type', 'range')
                        .attr('min', '1')
                        .attr('max', '3')
                        .attr('value', serviceInfo.level)
                        .addClass('form-control-range external-dependency-slider')
                        .attr('data-vendor-id', vendorId)
                        .attr('data-service-name', serviceInfo.name);

                    var badgeContainer = $('<div>').addClass('slider-labels mt-2 d-flex justify-content-between');
                    badgeContainer.append('<span class="badge1 badge-success level-low' + (serviceInfo.level == 1 ? ' active' : '') + '">Low</span>');
                    badgeContainer.append('<span class="badge1 badge-warning level-medium' + (serviceInfo.level == 2 ? ' active' : '') + '">Medium</span>');
                    badgeContainer.append('<span class="badge1 badge-danger level-high' + (serviceInfo.level == 3 ? ' active' : '') + '">High</span>');

                    sliderContainer.append(slider);
                    sliderContainer.append(badgeContainer);
                    levelCell.append(sliderContainer);
                    row.append(levelCell);

                    tableBody.append(row);
                    totalServiceRows++;
                });
            }
        });

        // Update counts and finalize
        $('#externalVendorCount').text(vendorIds.length);
        $('#externalServiceCount').text(totalServiceRows);
        $('#externalTableContainer').show();
        // COMMENTED OUT: InitializeExternalDependencySliders call moved to _CreateOrEditModal.js
        // InitializeExternalDependencySliders();

        setTimeout(function () {
            if (window.updateTabHighestLevel) {
                window.updateTabHighestLevel('external');
            }
        }, 100);
    }

    function PopulateExternalDependencyTable(vendorIds, serviceNames, editModeData) {
        console.log('PopulateExternalDependencyTable called with:', {
            vendorIds: vendorIds,
            serviceNames: serviceNames,
            editModeData: editModeData
        });

        $('#externalTableContainer').show();
        var tableBody = $('#externalDependencyTable tbody');

        // IMPORTANT: Clear existing table content first to prevent duplication
        tableBody.empty();
        console.log('Table body cleared before repopulation');

        // Get vendor names from dropdown
        var vendorData = {};
        $('#Vendors option:selected').each(function () {
            vendorData[$(this).val()] = $(this).text();
        });

        // Check if we have edit mode data
        if (editModeData && editModeData.length > 0) {
            console.log('Using edit mode data for external dependencies:', editModeData);
            populateTableFromEditModeData(vendorIds, serviceNames, editModeData, vendorData, tableBody);
        } else {
            console.log('Using live data - loading services for each vendor');
            populateTableFromLiveData(vendorIds, serviceNames, vendorData, tableBody);
        }
    }

    function populateTableFromLiveData(vendorIds, serviceNames, vendorData, tableBody) {
        // Get services for each individual vendor to create proper vendor-service mapping
        var processedVendors = 0;
        var totalVendors = vendorIds.length;
        var vendorServicesMap = {};
        var totalServiceRows = 0;

        // Function to populate table after all vendor services are loaded
        function populateTableWithVendorServices() {
            console.log('Populating table with vendor-specific services:', vendorServicesMap);

            // Create table rows with proper vendor-service relationships
            $.each(vendorIds, function (vendorIndex, vendorId) {
                var vendorName = vendorData[vendorId] || 'Unknown Vendor';
                var vendorServices = vendorServicesMap[vendorId] || [];

                // Filter to only show selected services that this vendor actually provides
                var vendorSelectedServices = vendorServices.filter(function (service) {
                    return serviceNames.includes(service);
                });

                console.log('Vendor', vendorName, 'provides selected services:', vendorSelectedServices);

                if (vendorSelectedServices.length > 0) {
                    var isFirstService = true;

                    $.each(vendorSelectedServices, function (serviceIndex, serviceName) {
                        var row = $('<tr>');

                        // Vendor column (with rowspan for first service)
                        if (isFirstService) {
                            var vendorCell = $('<td>').attr('rowspan', vendorSelectedServices.length).text(vendorName);
                            row.append(vendorCell);
                            isFirstService = false;
                        }

                        // Service column
                        row.append($('<td>').text(serviceName));

                        // Dependency Level column
                        var levelCell = $('<td>').addClass('text-center');
                        var sliderContainer = $('<div>').addClass('dependency-level-container');

                        var slider = $('<input>')
                            .attr('type', 'range')
                            .attr('min', '1')
                            .attr('max', '3')
                            .attr('value', '2')
                            .addClass('form-control-range external-dependency-slider')
                            .attr('data-vendor-id', vendorId)
                            .attr('data-service-name', serviceName);

                        var badgeContainer = $('<div>').addClass('slider-labels mt-2 d-flex justify-content-between');
                        badgeContainer.append('<span class="badge1 badge-success level-low">Low</span>');
                        badgeContainer.append('<span class="badge1 badge-warning level-medium active">Medium</span>');
                        badgeContainer.append('<span class="badge1 badge-danger level-high">High</span>');

                        sliderContainer.append(slider);
                        sliderContainer.append(badgeContainer);
                        levelCell.append(sliderContainer);
                        row.append(levelCell);

                        tableBody.append(row);
                        totalServiceRows++;
                    });
                }
            });

            // Update counts
            $('#externalVendorCount').text(vendorIds.length);
            $('#externalServiceCount').text(totalServiceRows);

            // Show table and initialize sliders
            $('#externalTableContainer').show();
            // COMMENTED OUT: InitializeExternalDependencySliders call moved to _CreateOrEditModal.js
        // InitializeExternalDependencySliders();

            // Update tab badge
            setTimeout(function () {
                if (window.updateTabHighestLevel) {
                    window.updateTabHighestLevel('external');
                }
            }, 100);
        }

        // Load services for each vendor individually to get the correct vendor-service mapping
        $.each(vendorIds, function (vendorIndex, vendorId) {
            $.ajax({
                url: abp.appPath + 'App/Vendors/GetServicesForVendors',
                type: 'POST',
                data: { vendorIds: [vendorId] }, // Get services for this specific vendor only
                success: function (data) {
                    vendorServicesMap[vendorId] = data.result.result || [];
                    console.log('Loaded services for vendor', vendorId, ':', vendorServicesMap[vendorId]);

                    processedVendors++;
                    if (processedVendors === totalVendors) {
                        // All vendor services loaded, now populate the table
                        populateTableWithVendorServices();
                    }
                },
                error: function (error) {
                    console.error('Error loading services for vendor', vendorId, ':', error);
                    vendorServicesMap[vendorId] = []; // Set empty array on error

                    processedVendors++;
                    if (processedVendors === totalVendors) {
                        // All vendor services processed (even with errors), populate table
                        populateTableWithVendorServices();
                    }
                }
            });
        });
    }
    */

    // COMMENTED OUT: InitializeExternalDependencySliders function moved to _CreateOrEditModal.js to avoid duplication
    /*
    function InitializeExternalDependencySliders() {
        $('.external-dependency-slider').on('input', function () {
            var slider = $(this);
            var value = parseInt(slider.val());
            var container = slider.closest('.dependency-level-container');

            // Update badge states
            container.find('.badge1').removeClass('active');
            if (value === 1) {
                container.find('.level-low').addClass('active');
            } else if (value === 2) {
                container.find('.level-medium').addClass('active');
            } else if (value === 3) {
                container.find('.level-high').addClass('active');
            }

            // Update tab badge
            setTimeout(function () {
                if (window.updateTabHighestLevel) {
                    window.updateTabHighestLevel('external');
                }
            }, 50);
        });
    }
    */

})();