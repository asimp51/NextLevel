ï»¿(function ($) {
    app.modals.BusinessImpactsDependencyModal = function () {

        var _biProcessesService = abp.services.app.bIProcesses;
        var _modalManager;
        var _$biProcessInformationForm = null;

        var _isInitialized = false;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modalId = _modalManager.getModalId();

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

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

            _$biProcessInformationForm = _modalManager.getModal().find('form[name=BIProcessInformationsForm]');
            _$biProcessInformationForm.validate();

            // Initialize event handlers after modal is fully ready
            setTimeout(function() {
                initializeEventHandlers();
                loadEditModeData();
                _isInitialized = true;
            }, 200);
        };

        // ============= EVENT HANDLER INITIALIZATION =============

        function initializeEventHandlers() {
            // Clear any existing handlers to prevent duplicates
            $('#UpDepartments, #DnDepartments, #upstreamProcesses, #downstreamProcesses, #Vendors, #Services').off('change.dependencyModal');

            // UpDepartments change event handler
            $('#UpDepartments').on('change.dependencyModal', function () {
                if (!_isInitialized) return;
                var selectedDepartments = $(this).val();

                if (selectedDepartments && selectedDepartments.length > 0) {
                    LoadProcessesForDepartments(selectedDepartments, '#upstreamProcesses', 'upstream');
                } else {
                    $('#upstreamProcesses').empty().append('<option value="">Select departments first</option>');
                    $('#upstreamTableContainer').hide();
                }
            });

            // DnDepartments change event handler
            $('#DnDepartments').on('change.dependencyModal', function () {
                if (!_isInitialized) return;
                var selectedDepartments = $(this).val();

                if (selectedDepartments && selectedDepartments.length > 0) {
                    LoadProcessesForDepartments(selectedDepartments, '#downstreamProcesses', 'downstream');
                } else {
                    $('#downstreamProcesses').empty().append('<option value="">Select departments first</option>');
                    $('#downstreamTableContainer').hide();
                }
            });

            // upstreamProcesses change event handler
            $('#upstreamProcesses').on('change.dependencyModal', function () {
                if (!_isInitialized) return;
                var selectedProcesses = $(this).val();

                if (selectedProcesses && selectedProcesses.length > 0) {
                    UpdateUpstreamDownstreamDependencyTable('upstream');
                } else {
                    $('#upstreamTableContainer').hide();
                }
            });

            // downstreamProcesses change event handler
            $('#downstreamProcesses').on('change.dependencyModal', function () {
                if (!_isInitialized) return;
                var selectedProcesses = $(this).val();

                if (selectedProcesses && selectedProcesses.length > 0) {
                    UpdateUpstreamDownstreamDependencyTable('downstream');
                } else {
                    $('#downstreamTableContainer').hide();
                }
            });

            // Vendors change event handler
            $('#Vendors').on('change.dependencyModal', function () {
                if (!_isInitialized) return;
                var selectedVendors = $(this).val();

                if (selectedVendors && selectedVendors.length > 0) {
                    LoadServicesForVendors(selectedVendors);
                } else {
                    $('#Services').prop('disabled', true);
                    $('#Services').empty().append('<option value="">Select vendors first</option>');
                    $('#externalTableContainer').hide();
                }
            });

            // Services change event handler
            $('#Services').on('change.dependencyModal', function () {
                if (!_isInitialized) return;
                var selectedServices = $(this).val();
                var selectedVendors = $('#Vendors').val();

                if (selectedServices && selectedServices.length > 0 && selectedVendors && selectedVendors.length > 0) {
                    UpdateExternalDependencyTable();
                } else {
                    $('#externalTableContainer').hide();
                }
            });
        }

        // Load processes for selected departments
        function LoadProcessesForDepartments(departmentIds, processSelectId, type, callback) {
            if (!departmentIds || departmentIds.length === 0) {
                $(processSelectId).prop('disabled', true);
                $(processSelectId).empty().append('<option value="">Select departments first</option>');
                if (callback) callback(false);
                return;
            }

            $(processSelectId).prop('disabled', true);
            $(processSelectId).empty().append('<option value="">Loading...</option>');

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BusinessImpacts/GetProcessesByDepartments',
                data: JSON.stringify({ departmentIds: departmentIds }),
                contentType: "application/json; charset=utf-8",
                timeout: 10000,
                success: function (response) {
                    try {
                        if (response.success && response.result && response.result.result) {
                            PopulateProcessDropdown(response.result.result, processSelectId);
                            if (callback) callback(true, response.result.result);
                        } else {
                            $(processSelectId).prop('disabled', true);
                            $(processSelectId).empty().append('<option value="">No processes found</option>');
                            if (callback) callback(false);
                        }
                    } catch (e) {
                        console.error('Error processing response:', e);
                        $(processSelectId).prop('disabled', true);
                        $(processSelectId).empty().append('<option value="">Error processing data</option>');
                        if (callback) callback(false);
                    }
                },
                error: function (xhr, status, error) {
                    console.error('AJAX error:', status, error);
                    $(processSelectId).prop('disabled', true);
                    $(processSelectId).empty().append('<option value="">Error loading processes</option>');
                    if (callback) callback(false);
                }
            });
        }

        function PopulateProcessDropdown(processes, targetSelector) {
            $(targetSelector).empty();
            $(targetSelector).prop('disabled', false);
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
                        .data('department-id', process.organizationUnitId || process.OrganizationUnitId);
                    optgroup.append(option);
                });

                $(targetSelector).append(optgroup);
            });

            if ($(targetSelector).hasClass('select2-hidden-accessible')) {
                $(targetSelector).trigger('change');
            }
        }

        function UpdateUpstreamDownstreamDependencyTable(type) {
            console.log('=== UpdateUpstreamDownstreamDependencyTable called for:', type, '===');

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

            // Preserve existing dependency levels
            var existingLevels = {};
            $(tableBodyId + ' tr').each(function () {
                var processId = $(this).data('process-id');
                var level = $(this).find('.dependency-slider').val();
                if (processId && level) {
                    existingLevels[processId] = parseInt(level);
                }
            });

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

            // Create table rows with rowspan for departments
            var rowIndex = 0;
            $.each(processGroups, function (departmentName, processes) {
                $.each(processes, function (processIndex, process) {
                    var isFirstProcessInDept = processIndex === 0;
                    var departmentRowspan = processes.length;
                    var dependencyLevel = existingLevels[process.id] || 2;

                    var row = '<tr data-process-id="' + process.id + '" data-type="' + type + '" data-department-id="' + process.departmentId + '">';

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
                });
            });

            $(deptCountId).text(uniqueDepartments.size);
            $(processCountId).text(selectedProcesses.length);

            $(tableContainerId).show();
            InitializeUpstreamDownstreamSliders();
        }

        function InitializeUpstreamDownstreamSliders() {
            $('.upstream-slider, .downstream-slider').off('input').on('input', function () {
                var slider = $(this);
                var value = parseInt(slider.val());
                var container = slider.closest('.dependency-level-container');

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

        function LoadServicesForVendors(vendorIds) {
            if (!vendorIds || vendorIds.length === 0) {
                $('#Services').prop('disabled', true);
                $('#Services').empty().append('<option value="">Select vendors first</option>');
                $('#externalTableContainer').hide();
                return;
            }

            $('#Services').prop('disabled', true);
            $('#Services').empty().append('<option value="">Loading...</option>');

            var vendorData = {};
            $('#Vendors option:selected').each(function () {
                vendorData[$(this).val()] = $(this).text();
            });

            var vendorServicesMap = {};
            var processedVendors = 0;
            var totalVendors = vendorIds.length;

            $.each(vendorIds, function (vendorIndex, vendorId) {
                $.ajax({
                    url: abp.appPath + 'App/Vendors/GetServicesForVendors',
                    type: 'POST',
                    data: { vendorIds: [vendorId] },
                    success: function (data) {
                        vendorServicesMap[vendorId] = data.result.result || [];
                        processedVendors++;

                        if (processedVendors === totalVendors) {
                            $('#Services').prop('disabled', false);
                            $('#Services').empty().append('<option value="">Select Services</option>');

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
                        }
                    },
                    error: function (error) {
                        vendorServicesMap[vendorId] = [];
                        processedVendors++;

                        if (processedVendors === totalVendors) {
                            $('#Services').prop('disabled', false);
                            $('#externalTableContainer').hide();
                        }
                    }
                });
            });
        }

        function UpdateExternalDependencyTable() {
            var selectedVendors = $('#Vendors').val();
            var selectedServices = $('#Services').val();

            if (!selectedVendors || selectedVendors.length === 0 || !selectedServices || selectedServices.length === 0) {
                $('#externalTableContainer').hide();
                return;
            }

            var existingLevels = {};
            $('#externalTableBody tr').each(function () {
                var vendorId = $(this).find('.external-dependency-slider').data('vendor-id');
                var serviceName = $(this).find('.external-dependency-slider').data('service-name');
                var level = $(this).find('.external-dependency-slider').val();
                if (vendorId && serviceName && level) {
                    existingLevels[vendorId + '_' + serviceName] = parseInt(level);
                }
            });

            $('#externalTableBody').html('');

            var vendorData = {};
            $('#Vendors option:selected').each(function () {
                vendorData[$(this).val()] = $(this).text();
            });

            var rowIndex = 0;
            $.each(selectedVendors, function (vendorIndex, vendorId) {
                var vendorName = vendorData[vendorId] || 'Unknown Vendor';

                $.each(selectedServices, function (serviceIndex, serviceName) {
                    var isFirstService = serviceIndex === 0;
                    var dependencyLevel = existingLevels[vendorId + '_' + serviceName] || 2;

                    var row = '<tr>';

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

            $('#externalTableContainer').show();
            InitializeExternalSliders();
        }

        function InitializeExternalSliders() {
            $('.external-dependency-slider').off('input').on('input', function () {
                var slider = $(this);
                var value = parseInt(slider.val());
                var container = slider.closest('.dependency-level-container');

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

        // ===== JSON LOADING FUNCTIONS =====

        function LoadUpstreamDependenciesFromJSON(jsonData) {
            if (!jsonData) return;

            try {
                var dependencies = JSON.parse(jsonData);

                if (dependencies && dependencies.length > 0) {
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

                    $('#UpDepartments').val(departmentIds).trigger('change');

                    LoadProcessesForDepartments(departmentIds, '#upstreamProcesses', 'upstream', function(success) {
                        if (success) {
                            $('#upstreamProcesses').val(processIds).trigger('change');

                            setTimeout(function() {
                                $.each(dependencies, function(index, dep) {
                                    var processId = dep.ProcessId || dep.processId;
                                    var level = dep.DependencyLevel || dep.dependencyLevel || 2;

                                    var slider = $('#upstreamTableBody').find('.upstream-slider[data-process-id="' + processId + '"]');
                                    if (slider.length > 0) {
                                        slider.val(level).trigger('input');
                                    }
                                });
                            }, 100);
                        }
                    });
                }
            } catch (e) {
                console.error('Error loading upstream dependencies:', e);
            }
        }

        function LoadDownstreamDependenciesFromJSON(jsonData) {
            if (!jsonData) return;

            try {
                var dependencies = JSON.parse(jsonData);

                if (dependencies && dependencies.length > 0) {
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

                    $('#DnDepartments').val(departmentIds).trigger('change');

                    LoadProcessesForDepartments(departmentIds, '#downstreamProcesses', 'downstream', function(success) {
                        if (success) {
                            $('#downstreamProcesses').val(processIds).trigger('change');

                            setTimeout(function() {
                                $.each(dependencies, function(index, dep) {
                                    var processId = dep.ProcessId || dep.processId;
                                    var level = dep.DependencyLevel || dep.dependencyLevel || 2;

                                    var slider = $('#downstreamTableBody').find('.downstream-slider[data-process-id="' + processId + '"]');
                                    if (slider.length > 0) {
                                        slider.val(level).trigger('input');
                                    }
                                });
                            }, 100);
                        }
                    });
                }
            } catch (e) {
                console.error('Error loading downstream dependencies:', e);
            }
        }

        function LoadExternalDependenciesFromJSON(jsonData) {
            if (!jsonData) return;

            try {
                var dependencies = JSON.parse(jsonData);

                if (dependencies && dependencies.length > 0) {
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

                    $('#Vendors').val(vendorIds).trigger('change');

                    var checkServicesLoaded = function(attempts) {
                        attempts = attempts || 0;
                        if (attempts > 30) {
                            console.warn('External services loading timeout after 30 attempts');
                            return;
                        }

                        if ($('#Services option').length > 1 && !$('#Services').prop('disabled')) {
                            $('#Services').val(serviceNames).trigger('change');

                            setTimeout(function() {
                                $.each(dependencies, function(index, dep) {
                                    var vendorId = dep.VendorId || dep.vendorId;
                                    var serviceName = dep.ServiceName || dep.serviceName;
                                    var level = dep.DependencyLevel || dep.dependencyLevel || 2;

                                    var slider = $('#externalTableBody').find('.external-dependency-slider[data-vendor-id="' + vendorId + '"][data-service-name="' + serviceName + '"]');
                                    if (slider.length > 0) {
                                        slider.val(level).trigger('input');
                                    }
                                });
                            }, 150);
                        } else {
                            setTimeout(function() {
                                checkServicesLoaded(attempts + 1);
                            }, 200);
                        }
                    };

                    checkServicesLoaded();
                }
            } catch (e) {
                console.error('Error loading external dependencies:', e);
            }
        }

        // ============= EDIT MODE DATA LOADING =============

        function loadEditModeData() {
            var upstreamJson = $('#hiddenUpstreamDependenciesJson').val();
            var downstreamJson = $('#hiddenDownstreamDependenciesJson').val();
            var externalJson = $('#hiddenExternalDependenciesJson').val();

            var hasData = (upstreamJson && upstreamJson !== '' && upstreamJson !== 'null') ||
                         (downstreamJson && downstreamJson !== '' && downstreamJson !== 'null') ||
                         (externalJson && externalJson !== '' && externalJson !== 'null');

            if (hasData) {
                setTimeout(function() {
                    if (upstreamJson && upstreamJson !== '' && upstreamJson !== 'null') {
                        LoadUpstreamDependenciesFromJSON(upstreamJson);
                    }

                    if (downstreamJson && downstreamJson !== '' && downstreamJson !== 'null') {
                        LoadDownstreamDependenciesFromJSON(downstreamJson);
                    }

                    if (externalJson && externalJson !== '' && externalJson !== 'null') {
                        LoadExternalDependenciesFromJSON(externalJson);
                    }
                }, 300);
            }
        }

        this.save = function () {
            if (!_$biProcessInformationForm.valid()) {
                return;
            }

            var biProcess = _$biProcessInformationForm.serializeFormToObject();

            // Collect dependencies
            var upstreamDeps = [];
            var downstreamDeps = [];
            var externalDeps = [];

            // Collect upstream
            $('#upstreamTableBody tr').each(function () {
                var row = $(this);
                var processId = row.data('process-id');
                var level = row.find('.upstream-slider').val();
                if (processId && level) {
                    upstreamDeps.push({
                        ProcessId: parseInt(processId),
                        DependencyLevel: parseInt(level),
                        Type: 'Upstream'
                    });
                }
            });

            // Collect downstream
            $('#downstreamTableBody tr').each(function () {
                var row = $(this);
                var processId = row.data('process-id');
                var level = row.find('.downstream-slider').val();
                if (processId && level) {
                    downstreamDeps.push({
                        ProcessId: parseInt(processId),
                        DependencyLevel: parseInt(level),
                        Type: 'Downstream'
                    });
                }
            });

            // Collect external
            $('#externalTableBody tr').each(function () {
                var row = $(this);
                var slider = row.find('.external-dependency-slider');
                if (slider.length > 0) {
                    var vendorId = parseInt(slider.data('vendor-id'));
                    var serviceName = slider.data('service-name');
                    var level = parseInt(slider.val());

                    externalDeps.push({
                        VendorId: vendorId,
                        ServiceName: serviceName,
                        DependencyLevel: level,
                        Type: 'External'
                    });
                }
            });

            biProcess.UpstreamDependenciesJson = JSON.stringify(upstreamDeps);
            biProcess.DownstreamDependenciesJson = JSON.stringify(downstreamDeps);
            biProcess.ExternalDependenciesJson = JSON.stringify(externalDeps);
            biProcess.DependenciesJson = JSON.stringify([...upstreamDeps, ...downstreamDeps, ...externalDeps]);

            _modalManager.setBusy(true);
            _biProcessesService.createOrEdit(biProcess)
                .done(function (result) {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    _modalManager.close();
                }).fail(function () {
                    _modalManager.setBusy(false);
                });
        };
    };
})(jQuery);