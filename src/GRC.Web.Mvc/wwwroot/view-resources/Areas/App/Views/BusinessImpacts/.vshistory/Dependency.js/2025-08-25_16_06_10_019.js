ï»¿(function () {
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

                    // Initialize Select2
                    $('#upstreamDepartments, #downstreamDepartments').select2({
                        dropdownParent: $('#dependencyModal'),
                        placeholder: 'Select departments...',
                        allowClear: true
                    });

                    $('#upstreamProcesses, #downstreamProcesses').select2({
                        dropdownParent: $('#dependencyModal'),
                        placeholder: 'Select processes...',
                        allowClear: true
                    });
                },
                error: function () {
                    abp.notify.error('Error loading departments for modal');
                }
            });
        }

        // Handle department selection in modal to load processes
        $(document).on('change', '#UpDepartments', function () {
            LoadProcessesForDepartments($(this).val(), '#upstreamProcesses', 'upstream');
        });

        $(document).on('change', '#DnDepartments', function () {
            LoadProcessesForDepartments($(this).val(), '#downstreamProcesses', 'downstream');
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
                    console.log('=== AJAX Success Response ===');
                    console.log('Full response:', response);
                    console.log('Response.success:', response.success);
                    console.log('Response.result length:', response.result ? response.result.length : 'N/A');
                    
                    if (response.success && response.result) {
                        console.log('Calling PopulateProcessDropdown with', response.result.length, 'processes');
                        PopulateProcessDropdown(response.result, processSelectId);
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
            $.each(processes, function(index, process) {
                var deptName = process.organizationUnitDisplayName || 'Unknown Department';
                
                if (!groupedProcesses[deptName]) {
                    groupedProcesses[deptName] = [];
                }
                groupedProcesses[deptName].push(process);
            });
            
            // Add optgroups for each department
            $.each(groupedProcesses, function(deptName, deptProcesses) {
                var optgroup = $('<optgroup>').attr('label', deptName);
                
                $.each(deptProcesses, function(index, process) {
                    var option = $('<option>')
                        .val(process.id)
                        .text(process.title)
                        .data('department', deptName);
                    optgroup.append(option);
                });
                
                $(targetSelector).append(optgroup);
            });
            
            // Reinitialize Select2 if present
            if ($(targetSelector).hasClass('select2-hidden-accessible')) {
                $(targetSelector).trigger('change');
            }
        }

        // Handle process selection to show dependency table
        $(document).on('change', '#upstreamProcesses', function () {
            UpdateDependencyTable('upstream');
        });

        $(document).on('change', '#downstreamProcesses', function () {
            UpdateDependencyTable('downstream');
        });

        function UpdateDependencyTable(type) {
            var processSelectId = '#' + type + 'Processes';
            var tableContainerId = '#' + type + 'TableContainer';
            var tableBodyId = '#' + type + 'TableBody';
            var deptCountId = '#' + type + 'DeptCount';
            var processCountId = '#' + type + 'ProcessCount';

            var selectedProcesses = $(processSelectId).val();

            if (!selectedProcesses || selectedProcesses.length === 0) {
                $(tableContainerId).hide();
                return;
            }

            // Clear existing table
            $(tableBodyId).html('');

            // Group processes by department
            var processGroups = {};
            var uniqueDepartments = new Set();

            $.each(selectedProcesses, function (index, processId) {
                var processOption = $(processSelectId + ' option[value="' + processId + '"]');
                var processName = processOption.text();
                var departmentName = processOption.data('department');

                uniqueDepartments.add(departmentName);

                if (!processGroups[departmentName]) {
                    processGroups[departmentName] = [];
                }
                processGroups[departmentName].push({
                    id: processId,
                    name: processName
                });
            });

            // Create table rows
            $.each(processGroups, function (departmentName, processes) {
                $.each(processes, function (index, process) {
                    var row = CreateDependencyTableRow(departmentName, process, type);
                    $(tableBodyId).append(row);
                });
            });

            // Update counts
            $(deptCountId).text(uniqueDepartments.size);
            $(processCountId).text(selectedProcesses.length);

            // Show table
            $(tableContainerId).show();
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

        // Handle dependency level slider changes
        $(document).on('input', '.dependency-slider', function () {
            var level = $(this).val();
            var row = $(this).closest('tr');
            var badges = row.find('.slider-labels .badge');

            badges.removeClass('active');
            badges.filter('[data-level="' + level + '"]').addClass('active');
        });

        // Handle badge clicks
        $(document).on('click', '.slider-labels .badge', function () {
            var level = $(this).data('level');
            var slider = $(this).closest('tr').find('.dependency-slider');

            slider.val(level).trigger('input');
        });

        // Save Dependencies
        $(document).on('click', '#saveDependencies', function () {
            SaveProcessDependencies();
        });

        function SaveProcessDependencies() {
            var processId = $('#currentProcessId').val();
            var upstreamDeps = CollectDependencyData('upstream');
            var downstreamDeps = CollectDependencyData('downstream');

            abp.ui.setBusy($('#dependencyModal'));

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BusinessImpacts/SaveProcessDependencies',
                data: {
                    processId: processId,
                    upstreamDependencies: JSON.stringify(upstreamDeps),
                    downstreamDependencies: JSON.stringify(downstreamDeps)
                },
                success: function (data) {
                    abp.ui.clearBusy($('#dependencyModal'));
                    if (data.success) {
                        abp.notify.success('Dependencies saved successfully');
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
            var dependencies = [];
            var tableBodyId = '#' + type + 'TableBody';

            $(tableBodyId + ' tr').each(function () {
                var processId = $(this).data('process-id');
                var level = $(this).find('.dependency-slider').val();
                var departmentName = $(this).find('td:first').text();
                var processName = $(this).find('td:nth-child(2)').text();

                dependencies.push({
                    processId: processId,
                    level: parseInt(level),
                    departmentName: departmentName,
                    processName: processName
                });
            });

            return dependencies;
        }

        function ViewProcessDependencies(processId, processName) {
            // Implementation for viewing existing dependencies
            abp.notify.info('View Dependencies functionality will be implemented');
        }

        // Functions for _DependencyModal.cshtml
        window.LoadUpstreamDependenciesInModal = function(jsonData) {
            if (!jsonData) return;
            
            try {
                var dependencies = JSON.parse(jsonData);
                console.log('Loading upstream dependencies in modal:', dependencies);
                
                PopulateUpstreamTableFromJSON(dependencies);
                
            } catch (e) {
                console.error('Error loading upstream dependencies in modal:', e);
            }
        };

        window.LoadDownstreamDependenciesInModal = function(jsonData) {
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
            
            // Group dependencies by department for rowspan
            var groupedDependencies = {};
            var upstreamDeps = [];
            
            $.each(dependencies, function(index, dep) {
                // Check both lowercase and uppercase property names (same as ProcessVC)
                var depType = dep.type || dep.Type;
                
                if (depType === 'Upstream') {
                    var processId = dep.processId || dep.ProcessId;
                    var departmentId = dep.departmentId || dep.DepartmentId;
                    var departmentName = dep.departmentName || dep.DepartmentName;
                    var processTitle = dep.processTitle || dep.ProcessTitle;
                    var dependencyLevel = dep.dependencyLevel || dep.DependencyLevel;
                    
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
            $.each(groupedDependencies, function(deptKey, deptData) {
                $.each(deptData.processes, function(processIndex, process) {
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
                    rowIndex++;
                    rowsAdded++;
                });
            });
            
            if (rowsAdded > 0) {
                // Update table header counts
                var uniqueDepartments = Object.keys(groupedDependencies).length;
                $('#upstreamDeptCount').text(uniqueDepartments);
                $('#upstreamProcessCount').text(rowsAdded);
                
                // Extract unique department and process IDs for reverse population
                var uniqueDepartmentIds = [];
                var uniqueProcessIds = [];
                
                $.each(upstreamDeps, function(index, dep) {
                    console.log('Processing upstream dep:', dep);
                    console.log('Department ID:', dep.departmentId, 'Type:', typeof dep.departmentId);
                    console.log('Process ID:', dep.processId, 'Type:', typeof dep.processId);
                    
                    if (dep.departmentId && uniqueDepartmentIds.indexOf(dep.departmentId) === -1) {
                        uniqueDepartmentIds.push(dep.departmentId);
                    }
                    if (dep.processId && uniqueProcessIds.indexOf(dep.processId) === -1) {
                        uniqueProcessIds.push(dep.processId);
                    }
                });
                
                console.log('Reverse populating upstream dropdowns - Departments:', uniqueDepartmentIds, 'Processes:', uniqueProcessIds);
                console.log('Department IDs type:', typeof uniqueDepartmentIds[0], 'Sample:', uniqueDepartmentIds[0]);
                
                // Convert department IDs to numbers if they're strings, filter out invalid values
                var departmentIdsAsNumbers = uniqueDepartmentIds
                    .filter(function(id) { return id != null && id !== ''; })
                    .map(function(id) {
                        var num = parseInt(id, 10);
                        console.log('Converting department ID:', id, 'â†’', num);
                        return num;
                    })
                    .filter(function(num) { return !isNaN(num); });
                
                console.log('Converted department IDs:', departmentIdsAsNumbers);
                
                // Select departments in UpDepartments dropdown (this will trigger LoadProcessesForDepartments)
                $('#UpDepartments').val(departmentIdsAsNumbers);
                console.log('Selected departments in dropdown:', $('#UpDepartments').val());
                
                // Load processes for selected departments, then select the specific processes
                LoadProcessesForDepartments(departmentIdsAsNumbers, '#upstreamProcesses', 'upstream', function(success, processData) {
                    console.log('LoadProcessesForDepartments callback - success:', success);
                    if (success) {
                        console.log('Processes loaded successfully, now selecting:', uniqueProcessIds);
                        // Small delay to ensure DOM is updated
                        setTimeout(function() {
                            $('#upstreamProcesses').val(uniqueProcessIds).trigger('change');
                            console.log('Selected processes in dropdown:', $('#upstreamProcesses').val());
                        }, 50);
                    } else {
                        console.error('Failed to load processes for reverse population');
                    }
                });
                
                // Show table and initialize sliders
                $('#upstreamTableContainer').show();
                
                // Update tab badge with highest level after loading data
                setTimeout(function() {
                    if (window.updateTabHighestLevel) {
                        window.updateTabHighestLevel('upstream');
                    }
                }, 100);
            }
        }

        function PopulateDownstreamTableFromJSON(dependencies) {
            var tableBody = $('#downstreamTableBody');
            tableBody.empty();
            
            // Group dependencies by department for rowspan  
            var groupedDependencies = {};
            var downstreamDeps = [];
            
            $.each(dependencies, function(index, dep) {
                // Check both lowercase and uppercase property names
                var depType = dep.type || dep.Type;
                
                if (depType === 'Downstream') {
                    var processId = dep.processId || dep.ProcessId;
                    var departmentId = dep.departmentId || dep.DepartmentId;
                    var departmentName = dep.departmentName || dep.DepartmentName;
                    var processTitle = dep.processTitle || dep.ProcessTitle;
                    var dependencyLevel = dep.dependencyLevel || dep.DependencyLevel;
                    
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
            $.each(groupedDependencies, function(deptKey, deptData) {
                $.each(deptData.processes, function(processIndex, process) {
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
                
                // Extract unique department and process IDs for reverse population
                var uniqueDepartmentIds = [];
                var uniqueProcessIds = [];
                
                $.each(downstreamDeps, function(index, dep) {
                    console.log('Processing downstream dep:', dep);
                    console.log('Department ID:', dep.departmentId, 'Type:', typeof dep.departmentId);
                    console.log('Process ID:', dep.processId, 'Type:', typeof dep.processId);
                    
                    if (dep.departmentId && uniqueDepartmentIds.indexOf(dep.departmentId) === -1) {
                        uniqueDepartmentIds.push(dep.departmentId);
                    }
                    if (dep.processId && uniqueProcessIds.indexOf(dep.processId) === -1) {
                        uniqueProcessIds.push(dep.processId);
                    }
                });
                
                console.log('Reverse populating downstream dropdowns - Departments:', uniqueDepartmentIds, 'Processes:', uniqueProcessIds);
                console.log('Department IDs type:', typeof uniqueDepartmentIds[0], 'Sample:', uniqueDepartmentIds[0]);
                
                // Convert department IDs to numbers if they're strings, filter out invalid values
                var departmentIdsAsNumbers = uniqueDepartmentIds
                    .filter(function(id) { return id != null && id !== ''; })
                    .map(function(id) {
                        var num = parseInt(id, 10);
                        console.log('Converting department ID:', id, 'â†’', num);
                        return num;
                    })
                    .filter(function(num) { return !isNaN(num); });
                
                console.log('Converted department IDs:', departmentIdsAsNumbers);
                
                // Select departments in DnDepartments dropdown (this will trigger LoadProcessesForDepartments)
                $('#DnDepartments').val(departmentIdsAsNumbers);
                console.log('Selected departments in dropdown:', $('#DnDepartments').val());
                
                // Load processes for selected departments, then select the specific processes
                LoadProcessesForDepartments(departmentIdsAsNumbers, '#downstreamProcesses', 'downstream', function(success, processData) {
                    console.log('LoadProcessesForDepartments callback - success:', success);
                    if (success) {
                        console.log('Processes loaded successfully, now selecting:', uniqueProcessIds);
                        // Small delay to ensure DOM is updated
                        setTimeout(function() {
                            $('#downstreamProcesses').val(uniqueProcessIds).trigger('change');
                            console.log('Selected processes in dropdown:', $('#downstreamProcesses').val());
                        }, 50);
                    } else {
                        console.error('Failed to load processes for reverse population');
                    }
                });
                
                // Show table and initialize sliders
                $('#downstreamTableContainer').show();
                
                // Update tab badge with highest level after loading data
                setTimeout(function() {
                    if (window.updateTabHighestLevel) {
                        window.updateTabHighestLevel('downstream');
                    }
                }, 100);
            }
        }

        // Initialize empty state
        ClearDepartmentContent();
    });
})();