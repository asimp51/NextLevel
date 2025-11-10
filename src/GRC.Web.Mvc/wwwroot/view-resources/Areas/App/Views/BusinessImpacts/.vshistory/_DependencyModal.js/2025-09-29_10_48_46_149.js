ï»¿(function ($) {
    app.modals.BusinessImpactsDependencyModal = function () {

        var _businessImpactsService = abp.services.app.businessImpacts;

        var _modalManager;
        var _$dependencyForm = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modalId = _modalManager.getModalId();

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            // Initialize Select2 dropdowns with proper modal parent
            $('#UpDepartments, #DnDepartments').select2({
                dropdownParent: $('#' + modalId),
                placeholder: 'Select departments...'
            });

            $('#upstreamProcesses, #downstreamProcesses').select2({
                dropdownParent: $('#' + modalId),
                placeholder: 'Select processes...'
            });

            $('#Vendors').select2({
                dropdownParent: $('#' + modalId),
                placeholder: 'Select vendors...',
                allowClear: true
            });

            $('#Services').select2({
                dropdownParent: $('#' + modalId),
                placeholder: 'Select services...',
                allowClear: true
            });

            _$dependencyForm = _modalManager.getModal().find('form[name=DependencyForm]');
            _$dependencyForm.validate();

            // Initialize edit mode with existing JSON data
            setTimeout(function() {
                this.initializeEditMode();
            }.bind(this), 500);
        };

        // Department tab click handler - FIXED FOR BUSINESSIMPACTS
        $(document).on('click', '.department-tab', function (e) {
            e.preventDefault();
            var target = $(e.target).data("val");
            var target1 = $(e.target).data("val");
            $("#CId").val(target);
            $("#Htitle").text(target1);

            abp.ui.setBusy('#HazardTabContent');
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BusinessImpacts/GetDepartmentContent', // FIXED: Use BusinessImpacts controller
                dataType: "html",
                cache: true,
                data: { Id: target },
                success: function (data) {
                    $("#HazardTabContent").html("");
                    $("#HazardTabContent").html(data);
                    abp.ui.clearBusy('#HazardTabContent');
                },
                error: function () {
                    abp.ui.clearBusy('#HazardTabContent');
                    abp.notify.error('Error loading department content');
                }
            });
        });

        // Handle department selection for upstream dependencies
        $(document).on('change', '#UpDepartments', function () {
            var selectedDepartments = $(this).val();
            LoadProcessesForDepartments(selectedDepartments, '#upstreamProcesses', 'upstream');
        });

        // Handle department selection for downstream dependencies
        $(document).on('change', '#DnDepartments', function () {
            var selectedDepartments = $(this).val();
            LoadProcessesForDepartments(selectedDepartments, '#downstreamProcesses', 'downstream');
        });

        // ============= PROCESS DROPDOWN EVENT HANDLERS - FOLLOWING EXACT _CreateOrEditModal.js PATTERN =============

        // upstreamProcesses change event handler
        $('#upstreamProcesses').on('change', function () {
            console.log('=== upstreamProcesses change event triggered ===');
            var selectedProcesses = $(this).val();
            console.log('Selected upstream processes:', selectedProcesses);

            if (selectedProcesses && selectedProcesses.length > 0) {
                UpdateUpstreamDownstreamDependencyTable('upstream');
            } else {
                $('#upstreamTableContainer').hide();
            }
        });

        // downstreamProcesses change event handler
        $('#downstreamProcesses').on('change', function () {
            console.log('=== downstreamProcesses change event triggered ===');
            var selectedProcesses = $(this).val();
            console.log('Selected downstream processes:', selectedProcesses);

            if (selectedProcesses && selectedProcesses.length > 0) {
                UpdateUpstreamDownstreamDependencyTable('downstream');
            } else {
                $('#downstreamTableContainer').hide();
            }
        });

        // ============= VENDOR DROPDOWN EVENT HANDLERS =============

        // Vendors change event handler
        $('#Vendors').on('change', function () {
            console.log('=== Vendors change event triggered ===');
            var selectedVendors = $(this).val();
            console.log('Selected vendors:', selectedVendors);

            if (selectedVendors && selectedVendors.length > 0) {
                LoadServicesForVendors(selectedVendors);
            } else {
                $('#Services').prop('disabled', true);
                $('#Services').empty().append('<option value="">Select vendors first</option>');
                $('#externalTableContainer').hide();
            }
        });

        // ============= SERVICES DROPDOWN EVENT HANDLERS =============

        // Services change event handler
        $('#Services').on('change', function () {
            console.log('=== Services change event triggered ===');
            var selectedServices = $(this).val();
            var selectedVendors = $('#Vendors').val();

            if (selectedServices && selectedServices.length > 0 && selectedVendors && selectedVendors.length > 0) {
                UpdateExternalDependencyTable();
            } else {
                $('#externalTableContainer').hide();
            }
        });

        // Load processes for selected departments with callback support
        function LoadProcessesForDepartments(departmentIds, targetSelect, type, callback) {
            if (!departmentIds || departmentIds.length === 0) {
                $(targetSelect).empty().append('<option value="">Select departments first</option>');
                if (callback) callback(false);
                return;
            }

            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BusinessImpacts/GetProcessesForDepartments', // FIXED: Use BusinessImpacts controller
                data: { departmentIds: departmentIds },
                success: function (data) {
                    var $select = $(targetSelect);
                    $select.empty().append('<option value="">Select processes</option>');

                    if (data.result && data.result.length > 0) {
                        $.each(data.result, function (index, item) {
                            $select.append($('<option></option>').val(item.id).text(item.title));
                        });
                    }
                    abp.ui.clearBusy();
                    if (callback) callback(true);
                },
                error: function () {
                    abp.ui.clearBusy();
                    abp.notify.error('Error loading processes');
                    if (callback) callback(false);
                }
            });
        }

        // Handle vendor selection for external dependencies
        $(document).on('change', '#Vendors', function () {
            var selectedVendors = $(this).val();
            LoadServicesForVendors(selectedVendors);
        });

        // Load services for selected vendors
        function LoadServicesForVendors(vendorIds) {
            if (!vendorIds || vendorIds.length === 0) {
                $('#Services').prop('disabled', true);
                $('#Services').empty().append('<option value="">Select vendors first</option>');
                return;
            }

            $('#Services').prop('disabled', true);
            $('#Services').empty().append('<option value="">Loading...</option>');

            $.ajax({
                url: abp.appPath + 'App/Vendors/GetServicesForVendors',
                type: 'POST',
                data: { vendorIds: vendorIds },
                success: function (data) {
                    $('#Services').prop('disabled', false);
                    $('#Services').empty().append('<option value="">Select Services</option>');

                    if (data.result && data.result.result) {
                        $.each(data.result.result, function (index, service) {
                            $('#Services').append('<option value="' + service + '">' + service + '</option>');
                        });
                    }
                },
                error: function (error) {
                    console.error('Error loading services:', error);
                    $('#Services').prop('disabled', false);
                    $('#Services').empty().append('<option value="">Error loading services</option>');
                }
            });
        }

        // Save dependencies
        this.save = function () {
            if (!_$dependencyForm.valid()) {
                return;
            }

            var formData = _$dependencyForm.serializeFormToObject();

            // Collect dependency data
            var dependencyData = {
                processId: formData.processId,
                processName: formData.processName,
                departmentId: formData.departmentId,
                departmentName: formData.departmentName,
                upstreamDependencies: CollectUpstreamDependencies(),
                downstreamDependencies: CollectDownstreamDependencies(),
                externalDependencies: CollectExternalDependencies()
            };

            abp.ui.setBusy(_modalManager.getModal());

            _businessImpactsService.saveProcessDependencies(dependencyData)
                .done(function () {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    _modalManager.close();
                    // Trigger refresh of dependency content
                    if (window.LoadDependencyContent) {
                        var activeTab = $('.nav-link.active');
                        var departmentId = activeTab.attr('id');
                        var departmentName = activeTab.data('title');
                        window.LoadDependencyContent(departmentId, departmentName);
                    }
                }).always(function () {
                    abp.ui.clearBusy(_modalManager.getModal());
                });
        };

        // Collect upstream dependencies
        function CollectUpstreamDependencies() {
            var dependencies = [];
            $('#upstreamTableBody tr').each(function () {
                var $row = $(this);
                var processId = $row.data('process-id');
                var departmentId = $row.data('department-id');
                var level = $row.find('.upstream-slider').val();

                if (processId && level) {
                    dependencies.push({
                        ProcessId: processId,
                        DepartmentId: departmentId,
                        DependencyLevel: parseInt(level),
                        Type: 'Upstream'
                    });
                }
            });
            return dependencies;
        }

        // Collect downstream dependencies
        function CollectDownstreamDependencies() {
            var dependencies = [];
            $('#downstreamTableBody tr').each(function () {
                var $row = $(this);
                var processId = $row.data('process-id');
                var departmentId = $row.data('department-id');
                var level = $row.find('.downstream-slider').val();

                if (processId && level) {
                    dependencies.push({
                        ProcessId: processId,
                        DepartmentId: departmentId,
                        DependencyLevel: parseInt(level),
                        Type: 'Downstream'
                    });
                }
            });
            return dependencies;
        }

        // Collect external dependencies
        function CollectExternalDependencies() {
            var dependencies = [];
            $('#externalTableBody tr').each(function () {
                var $row = $(this);
                var vendorId = $row.find('.external-dependency-slider').data('vendor-id');
                var serviceName = $row.find('.external-dependency-slider').data('service-name');
                var level = $row.find('.external-dependency-slider').val();

                if (vendorId && serviceName && level) {
                    dependencies.push({
                        VendorId: vendorId,
                        ServiceName: serviceName,
                        DependencyLevel: parseInt(level),
                        Type: 'External'
                    });
                }
            });
            return dependencies;
        }

        // ===== TABLE CREATION FUNCTIONS - EXACT COPY FROM _CreateOrEditModal.js =====

        function UpdateUpstreamDownstreamDependencyTable(type) {
            console.log('=== UpdateUpstreamDownstreamDependencyTable called for:', type, '===');
            console.log('Stack trace:', new Error().stack);
            var processSelectId = '#' + type + 'Processes';
            var tableContainerId = '#' + type + 'TableContainer';
            var tableBodyId = '#' + type + 'TableBody';
            var deptCountId = '#' + type + 'DeptCount';
            var processCountId = '#' + type + 'ProcessCount';

            console.log('Process select ID:', processSelectId);
            console.log('Process dropdown exists?', $(processSelectId).length);
            console.log('Table container exists?', $(tableContainerId).length);
            console.log('Table body exists?', $(tableBodyId).length);

            var selectedProcesses = $(processSelectId).val();
            console.log('Selected processes raw:', selectedProcesses);
            console.log('Selected processes type:', typeof selectedProcesses);

            if (!selectedProcesses || selectedProcesses.length === 0) {
                console.log('No processes selected, hiding table:', tableContainerId);
                $(tableContainerId).hide();
                return;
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
            $(tableContainerId).show();
            InitializeUpstreamDownstreamSliders();

            console.log('Table container shown and sliders initialized');
        }

        // Initialize upstream/downstream sliders
        function InitializeUpstreamDownstreamSliders() {
            console.log('Initializing upstream/downstream dependency sliders...');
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
            });
        }

        function UpdateExternalDependencyTable() {
            console.log('=== UpdateExternalDependencyTable called ===');
            var selectedVendors = $('#Vendors').val();
            var selectedServices = $('#Services').val();

            console.log('Selected vendors:', selectedVendors);
            console.log('Selected services:', selectedServices);

            if (!selectedVendors || selectedVendors.length === 0 || !selectedServices || selectedServices.length === 0) {
                $('#externalTableContainer').hide();
                return;
            }

            // Preserve existing dependency levels
            var existingLevels = {};
            $('#externalTableBody tr').each(function () {
                var vendorId = $(this).find('.external-dependency-slider').data('vendor-id');
                var serviceName = $(this).find('.external-dependency-slider').data('service-name');
                var level = $(this).find('.external-dependency-slider').val();
                if (vendorId && serviceName && level) {
                    existingLevels[vendorId + '_' + serviceName] = parseInt(level);
                }
            });

            // Clear table
            $('#externalTableBody').html('');

            // Create vendor-service matrix
            var rowIndex = 0;
            $.each(selectedVendors, function (vendorIndex, vendorId) {
                var vendorOption = $('#Vendors option[value="' + vendorId + '"]');
                var vendorName = vendorOption.text();

                $.each(selectedServices, function (serviceIndex, serviceName) {
                    var isFirstService = serviceIndex === 0;
                    var dependencyLevel = existingLevels[vendorId + '_' + serviceName] || 2;

                    var row = '<tr>';

                    // Vendor column (with rowspan for first service)
                    if (isFirstService) {
                        row += '<td class="align-middle" rowspan="' + selectedServices.length + '"><strong>' + vendorName + '</strong></td>';
                    }

                    row += '<td class="align-middle">' + serviceName + '</td>';
                    row += '<td class="text-center">';
                    row += '  <div class="dependency-level-container">';
                    row += '    <input type="range" class="form-control-range external-dependency-slider" id="external_slider_' + rowIndex + '" min="1" max="3" value="' + dependencyLevel + '" data-vendor-id="' + vendorId + '" data-service-name="' + serviceName + '">';
                    row += '    <div class="slider-labels mt-1">';
                    row += '      <span class="badge1 badge-success level-low' + (dependencyLevel == 1 ? ' active' : '') + '">Low</span>';
                    row += '      <span class="badge1 badge-warning level-medium' + (dependencyLevel == 2 ? ' active' : '') + '">Medium</span>';
                    row += '      <span class="badge1 badge-danger level-high' + (dependencyLevel == 3 ? ' active' : '') + '">High</span>';
                    row += '    </div>';
                    row += '  </div>';
                    row += '</td>';
                    row += '</tr>';

                    $('#externalTableBody').append(row);
                    rowIndex++;
                });
            });

            // Show table and initialize sliders
            $('#externalTableContainer').show();
            InitializeExternalSliders();
        }

        function InitializeExternalSliders() {
            console.log('Initializing external dependency sliders...');
            var externalSliders = $('.external-dependency-slider');
            console.log('Found', externalSliders.length, 'external sliders');

            externalSliders.off('input').on('input', function () {
                var slider = $(this);
                var value = parseInt(slider.val());
                var container = slider.closest('.dependency-level-container');
                var vendorId = slider.data('vendor-id');
                var serviceName = slider.data('service-name');

                console.log('External slider changed - Vendor ID:', vendorId, 'Service:', serviceName, 'New Level:', value);

                // Update badge states
                container.find('.badge1').removeClass('active');
                if (value === 1) {
                    container.find('.level-low').addClass('active');
                } else if (value === 2) {
                    container.find('.level-medium').addClass('active');
                } else if (value === 3) {
                    container.find('.level-high').addClass('active');
                }
            });
        }

        // ===== JSON TO TABLE POPULATION FUNCTIONS =====

        // Load Upstream Dependencies from JSON
        function LoadUpstreamDependenciesFromJSON(jsonData) {
            console.log('=== LoadUpstreamDependenciesFromJSON called ===');
            if (!jsonData) return;

            try {
                var dependencies = JSON.parse(jsonData);
                console.log('Loading upstream dependencies in edit mode:', dependencies);

                if (dependencies && dependencies.length > 0) {
                    // Check if upstream elements exist
                    if ($('#UpDepartments').length === 0) {
                        console.warn('UpDepartments element not found, retrying...');
                        setTimeout(function() {
                            LoadUpstreamDependenciesFromJSON(jsonData);
                        }, 500);
                        return;
                    }

                    // Extract unique department IDs and process IDs for dropdown population
                    var departmentIds = [];
                    var processIds = [];

                    $.each(dependencies, function (index, dep) {
                        var departmentId = dep.DepartmentId || dep.departmentId;
                        var processId = dep.ProcessId || dep.processId;

                        if (departmentId && departmentIds.indexOf(departmentId) === -1) {
                            departmentIds.push(departmentId);
                        }

                        if (processId && processIds.indexOf(processId) === -1) {
                            processIds.push(processId);
                        }
                    });

                    console.log('Upstream edit mode - Department IDs:', departmentIds);
                    console.log('Upstream edit mode - Process IDs:', processIds);

                    // Select departments and wait for processes to load using callback
                    $('#UpDepartments').val(departmentIds).trigger('change');

                    // Use LoadProcessesForDepartments with callback to ensure completion
                    LoadProcessesForDepartments(departmentIds, '#upstreamProcesses', 'upstream', function(success) {
                        if (success) {
                            console.log('Upstream processes loaded, now selecting processes:', processIds);
                            $('#upstreamProcesses').val(processIds).trigger('change');

                            // Wait for table to be created with polling
                            var checkUpstreamTable = function(attempts) {
                                attempts = attempts || 0;
                                if (attempts > 20) {
                                    console.warn('Timeout waiting for upstream table');
                                    return;
                                }

                                if ($('#upstreamTableBody tr').length > 0) {
                                    console.log('Upstream table ready, setting dependency levels');
                                    SetUpstreamDependencyLevels(dependencies);
                                } else {
                                    setTimeout(function() {
                                        checkUpstreamTable(attempts + 1);
                                    }, 100);
                                }
                            };

                            checkUpstreamTable();
                        } else {
                            console.error('Failed to load upstream processes');
                        }
                    });
                }

            } catch (e) {
                console.error('Error loading upstream dependencies:', e);
            }
        }

        // Load Downstream Dependencies from JSON
        function LoadDownstreamDependenciesFromJSON(jsonData) {
            console.log('=== LoadDownstreamDependenciesFromJSON called ===');
            if (!jsonData) return;

            try {
                var dependencies = JSON.parse(jsonData);
                console.log('Loading downstream dependencies in edit mode:', dependencies);

                if (dependencies && dependencies.length > 0) {
                    // Check if downstream elements exist
                    if ($('#DnDepartments').length === 0) {
                        console.warn('DnDepartments element not found, retrying...');
                        setTimeout(function() {
                            LoadDownstreamDependenciesFromJSON(jsonData);
                        }, 500);
                        return;
                    }

                    // Extract unique department IDs and process IDs for dropdown population
                    var departmentIds = [];
                    var processIds = [];

                    $.each(dependencies, function (index, dep) {
                        var departmentId = dep.DepartmentId || dep.departmentId;
                        var processId = dep.ProcessId || dep.processId;

                        if (departmentId && departmentIds.indexOf(departmentId) === -1) {
                            departmentIds.push(departmentId);
                        }

                        if (processId && processIds.indexOf(processId) === -1) {
                            processIds.push(processId);
                        }
                    });

                    console.log('Downstream edit mode - Department IDs:', departmentIds);
                    console.log('Downstream edit mode - Process IDs:', processIds);

                    // Select departments and wait for processes to load using callback
                    $('#DnDepartments').val(departmentIds).trigger('change');

                    // Use LoadProcessesForDepartments with callback to ensure completion
                    LoadProcessesForDepartments(departmentIds, '#downstreamProcesses', 'downstream', function(success) {
                        if (success) {
                            console.log('Downstream processes loaded, now selecting processes:', processIds);
                            $('#downstreamProcesses').val(processIds).trigger('change');

                            // Wait for table to be created with polling
                            var checkDownstreamTable = function(attempts) {
                                attempts = attempts || 0;
                                if (attempts > 20) {
                                    console.warn('Timeout waiting for downstream table');
                                    return;
                                }

                                if ($('#downstreamTableBody tr').length > 0) {
                                    console.log('Downstream table ready, setting dependency levels');
                                    SetDownstreamDependencyLevels(dependencies);
                                } else {
                                    setTimeout(function() {
                                        checkDownstreamTable(attempts + 1);
                                    }, 100);
                                }
                            };

                            checkDownstreamTable();
                        } else {
                            console.error('Failed to load downstream processes');
                        }
                    });
                }

            } catch (e) {
                console.error('Error loading downstream dependencies:', e);
            }
        }

        // Load External Dependencies from JSON
        function LoadExternalDependenciesFromJSON(jsonData) {
            console.log('=== LoadExternalDependenciesFromJSON called ===');
            if (!jsonData) return;

            try {
                var dependencies = JSON.parse(jsonData);
                console.log('Loading external dependencies in edit mode:', dependencies);

                if (dependencies && dependencies.length > 0) {
                    // Check if external elements exist
                    if ($('#Vendors').length === 0) {
                        console.warn('Vendors element not found, retrying...');
                        setTimeout(function() {
                            LoadExternalDependenciesFromJSON(jsonData);
                        }, 500);
                        return;
                    }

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

                    console.log('External edit mode - Vendor IDs:', vendorIds);
                    console.log('External edit mode - Service names:', serviceNames);

                    // Select vendors in dropdown
                    $('#Vendors').val(vendorIds).trigger('change');

                    // Use a more robust waiting mechanism for services to load
                    var checkServicesLoaded = function(attempts) {
                        attempts = attempts || 0;
                        if (attempts > 50) {
                            console.warn('Timeout waiting for external services to load');
                            return;
                        }

                        // Check if services dropdown is populated and not disabled
                        if ($('#Services option').length > 1 && !$('#Services').prop('disabled')) {
                            console.log('External services loaded, now selecting services:', serviceNames);
                            $('#Services').val(serviceNames).trigger('change');

                            // Wait for external table to be created with polling
                            var checkExternalTable = function(tableAttempts) {
                                tableAttempts = tableAttempts || 0;
                                if (tableAttempts > 20) {
                                    console.warn('Timeout waiting for external table');
                                    return;
                                }

                                if ($('#externalTableBody tr').length > 0) {
                                    console.log('External table ready, setting dependency levels');
                                    setTimeout(function() {
                                        SetExternalDependencyLevels(dependencies);
                                    }, 200);
                                } else {
                                    setTimeout(function() {
                                        checkExternalTable(tableAttempts + 1);
                                    }, 100);
                                }
                            };

                            checkExternalTable();
                        } else {
                            console.log('Waiting for external services to load, attempt:', attempts + 1);
                            setTimeout(function() {
                                checkServicesLoaded(attempts + 1);
                            }, 100);
                        }
                    };

                    checkServicesLoaded();
                }

            } catch (e) {
                console.error('Error loading external dependencies:', e);
            }
        }

        // Set dependency levels for sliders
        function SetUpstreamDependencyLevels(dependencies) {
            console.log('Setting upstream dependency levels:', dependencies);

            $.each(dependencies, function(index, dep) {
                var processId = dep.ProcessId || dep.processId;
                var level = dep.DependencyLevel || dep.dependencyLevel || 2;

                // Find the slider for this process
                var slider = $('#upstreamTableBody').find('[data-process-id="' + processId + '"]');
                if (slider.length > 0) {
                    slider.val(level).trigger('input');
                }
            });
        }

        function SetDownstreamDependencyLevels(dependencies) {
            console.log('Setting downstream dependency levels:', dependencies);

            $.each(dependencies, function(index, dep) {
                var processId = dep.ProcessId || dep.processId;
                var level = dep.DependencyLevel || dep.dependencyLevel || 2;

                // Find the slider for this process
                var slider = $('#downstreamTableBody').find('[data-process-id="' + processId + '"]');
                if (slider.length > 0) {
                    slider.val(level).trigger('input');
                }
            });
        }

        function SetExternalDependencyLevels(dependencies) {
            console.log('Setting external dependency levels:', dependencies);

            $.each(dependencies, function(index, dep) {
                var vendorId = dep.VendorId || dep.vendorId;
                var serviceName = dep.ServiceName || dep.serviceName;
                var level = dep.DependencyLevel || dep.dependencyLevel || 2;

                // Find the slider for this vendor-service combination
                var slider = $('#externalTableBody').find('[data-vendor-id="' + vendorId + '"][data-service-name="' + serviceName + '"]');
                if (slider.length > 0) {
                    slider.val(level).trigger('input');
                }
            });
        }

        // Global window functions for external access
        window.LoadBusinessImpactsUpstreamDependenciesFromJSON = LoadUpstreamDependenciesFromJSON;
        window.LoadBusinessImpactsDownstreamDependenciesFromJSON = LoadDownstreamDependenciesFromJSON;
        window.LoadBusinessImpactsExternalDependenciesFromJSON = LoadExternalDependenciesFromJSON;

        // Initialize edit mode when modal opens
        this.initializeEditMode = function() {
            console.log('Initializing BusinessImpacts dependency modal edit mode');

            // Check for upstream dependencies JSON data
            var upstreamJson = $('#hiddenUpstreamDependenciesJson').val();
            if (upstreamJson && upstreamJson !== '' && upstreamJson !== 'null') {
                console.log('Loading upstream dependencies from JSON:', upstreamJson);
                LoadUpstreamDependenciesFromJSON(upstreamJson);
            }

            // Check for downstream dependencies JSON data
            var downstreamJson = $('#hiddenDownstreamDependenciesJson').val();
            if (downstreamJson && downstreamJson !== '' && downstreamJson !== 'null') {
                console.log('Loading downstream dependencies from JSON:', downstreamJson);
                LoadDownstreamDependenciesFromJSON(downstreamJson);
            }

            // Check for external dependencies JSON data
            var externalJson = $('#hiddenExternalDependenciesJson').val();
            if (externalJson && externalJson !== '' && externalJson !== 'null') {
                console.log('Loading external dependencies from JSON:', externalJson);
                LoadExternalDependenciesFromJSON(externalJson);
            }
        };

    };
})(jQuery);