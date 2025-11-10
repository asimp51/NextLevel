ï»¿(function () {
    $(function () {

        // Initialize page
        LoadCompanies();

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

        // Handle company selection change
        $('#organizationUnitId').on('change', function (e) {
            var id = this.value;
            if (id) {
                GetDepartmentDependencies(id);
            } else {
                ClearDepartmentContent();
            }
        });

        // Load first company and its departments on page load
        setTimeout(function() {
            var firstCompany = $('#organizationUnitId option:nth-child(2)').val(); // Skip the "Select Company" option
            if (firstCompany) {
                $('#organizationUnitId').val(firstCompany).trigger('change');
            }
        }, 500);

        // Export report button
        $('#exportReport').on('click', function() {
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
                    $select.empty().append('<option value="">Select Company</option>');
                    
                    if (data && data.result) {
                        $.each(data.result, function(index, item) {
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
                url: abp.appPath + 'App/BusinessImpacts/GetDepartmentDependencies',
                dataType: "html",
                data: { Id: companyId },
                success: function (data) {
                    abp.ui.clearBusy();
                    $("#departmentTabs").html("");
                    $("#departmentTabContent").html("");
                    
                    // Parse the returned HTML and populate the departments
                    var $data = $(data);
                    $("#departmentTabs").html($data.find('#departmentNavigation').html());
                    $("#departmentTabContent").html($data.find('#departmentContent').html());
                    
                    // Auto-load content for first department
                    var firstDeptId = $('#departmentTabs .nav-link:first').attr('id');
                    var firstDeptTitle = $('#departmentTabs .nav-link:first').data('title');
                    
                    if (firstDeptId) {
                        LoadDepartmentDependencyContent(firstDeptId, firstDeptTitle);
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

        function LoadDepartmentDependencyContent(departmentId, departmentName) {
            // Load specific department dependency content
            abp.ui.setBusy();
            
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BusinessImpacts/GetDepartmentDependencyContent',
                data: { departmentId: departmentId, departmentName: departmentName },
                success: function (data) {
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
            // Bootstrap tab event handler for proper tab switching
            $(document).off('shown.bs.tab', '#departmentTabs .nav-link');
            $(document).on('shown.bs.tab', '#departmentTabs .nav-link', function (e) {
                var departmentId = $(e.target).attr('id');
                var departmentName = $(e.target).data('title');
                
                if (departmentId && departmentName) {
                    LoadDepartmentDependencyContent(departmentId, departmentName);
                }
            });
        }

        // Handle Add Dependency button clicks
        $(document).on('click', '.add-dependency-btn', function(e) {
            e.preventDefault();
            
            var processId = $(this).data('process-id');
            var processName = $(this).data('process-name');
            var departmentId = $(this).data('department-id');
            var departmentName = $(this).data('department-name');
            
            OpenDependencyModal(processId, processName, departmentId, departmentName);
        });

        // Handle View Dependencies button clicks
        $(document).on('click', '.view-dependencies-btn', function(e) {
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
                        $.each(data.result, function(index, dept) {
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
        $(document).on('change', '#upstreamDepartments', function() {
            LoadProcessesForDepartments($(this).val(), '#upstreamProcesses', 'upstream');
        });

        $(document).on('change', '#downstreamDepartments', function() {
            LoadProcessesForDepartments($(this).val(), '#downstreamProcesses', 'downstream');
        });

        function LoadProcessesForDepartments(departmentIds, processSelectId, type) {
            if (!departmentIds || departmentIds.length === 0) {
                $(processSelectId).html('').trigger('change');
                return;
            }
            
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BusinessImpacts/GetProcessesByDepartments',
                data: { departmentIds: departmentIds },
                success: function (data) {
                    var options = '';
                    if (data.result) {
                        $.each(data.result, function(index, process) {
                            options += '<option value="' + process.id + '" data-department="' + process.departmentName + '">' + process.displayName + '</option>';
                        });
                    }
                    $(processSelectId).html(options).trigger('change');
                },
                error: function () {
                    abp.notify.error('Error loading processes');
                }
            });
        }

        // Handle process selection to show dependency table
        $(document).on('change', '#upstreamProcesses', function() {
            UpdateDependencyTable('upstream');
        });

        $(document).on('change', '#downstreamProcesses', function() {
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
            
            $.each(selectedProcesses, function(index, processId) {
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
            $.each(processGroups, function(departmentName, processes) {
                $.each(processes, function(index, process) {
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
        $(document).on('input', '.dependency-slider', function() {
            var level = $(this).val();
            var row = $(this).closest('tr');
            var badges = row.find('.slider-labels .badge');
            
            badges.removeClass('active');
            badges.filter('[data-level="' + level + '"]').addClass('active');
        });

        // Handle badge clicks
        $(document).on('click', '.slider-labels .badge', function() {
            var level = $(this).data('level');
            var slider = $(this).closest('tr').find('.dependency-slider');
            
            slider.val(level).trigger('input');
        });

        // Save Dependencies
        $(document).on('click', '#saveDependencies', function() {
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
            
            $(tableBodyId + ' tr').each(function() {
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

        // Initialize empty state
        ClearDepartmentContent();
    });
})();