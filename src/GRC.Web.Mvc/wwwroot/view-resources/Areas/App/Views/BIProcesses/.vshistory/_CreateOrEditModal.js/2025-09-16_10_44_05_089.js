ï»¿(function ($) {
    app.modals.CreateOrEditBIProcessModal = function () {

        var _biProcessesService = abp.services.app.bIProcesses;

        var _modalManager;
        var _$biProcessInformationForm = null;

		        var _BIProcessorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIProcesses/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIProcesses/_BIProcessOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });        var _BIProcessbusinessImpactLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIProcesses/BusinessImpactLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIProcesses/_BIProcessBusinessImpactLookupTableModal.js',
            modalClass: 'BusinessImpactLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();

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
           // InitializeDependencyModal();
            _$biProcessInformationForm = _modalManager.getModal().find('form[name=BIProcessInformationsForm]');
            _$biProcessInformationForm.validate();
        

        };

		          $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var biProcess = _$biProcessInformationForm.serializeFormToObject();

            _BIProcessorganizationUnitLookupTableModal.open({ id: biProcess.organizationUnitId, displayName: biProcess.organizationUnitDisplayName }, function (data) {
                _$biProcessInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$biProcessInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$biProcessInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$biProcessInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		
        $('#OpenBusinessImpactLookupTableButton').click(function () {

            var biProcess = _$biProcessInformationForm.serializeFormToObject();

            _BIProcessbusinessImpactLookupTableModal.open({ id: biProcess.businessImpactId, displayName: biProcess.businessImpactTitle }, function (data) {
                _$biProcessInformationForm.find('input[name=businessImpactTitle]').val(data.displayName); 
                _$biProcessInformationForm.find('input[name=businessImpactId]').val(data.id); 
            });
        });
		
		$('#ClearBusinessImpactTitleButton').click(function () {
                _$biProcessInformationForm.find('input[name=businessImpactTitle]').val(''); 
                _$biProcessInformationForm.find('input[name=businessImpactId]').val(''); 
        });
		


        this.save = function () {
            debugger

            if (!_$biProcessInformationForm.valid()) {
                return;
            }
            if ($('#BIProcess_BIDepartmentId').prop('required') && $('#BIProcess_BIDepartmentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BIDepartment')));
                return;
            }



            var biProcess = _$biProcessInformationForm.serializeFormToObject();
            debugger
            //Processes = [];
            //for (i in biProcess.Repeated) {
            //    debugger;
            //    var json = {};
            //    json["Id"] = biProcess.Repeated[i].BIProcessId || '0';
            //    json["Title"] = biProcess.Repeated[i].Title || '';

            //    Processes.push(json);
            //}

         //   biProcess.BIProcesses = Processes;
            var dependencyData = window.GetBIProcessDependencies();

            biProcess.UpstreamDependenciesJson = dependencyData.UpstreamDependenciesJson;
            biProcess.DownstreamDependenciesJson = dependencyData.DownstreamDependenciesJson;
            biProcess.ExternalDependenciesJson = dependencyData.ExternalDependenciesJson;            
            biProcess.DependenciesJson = dependencyData.DependenciesJson;

            _modalManager.setBusy(true);
            _biProcessesService.createOrEdit(
                biProcess
            ).done(function (result) {
                // After saving the process, update dependencies with bidirectional logic
                debugger;
                var proId = parseInt(biProcess.id);
                if (proId && (biProcess.UpstreamDependenciesJson || biProcess.DownstreamDependenciesJson || biProcess.ExternalDependenciesJson)) {
                    _biProcessesService.updateProcessDependencies({
                        processId: 1,
                        upstreamJson: biProcess.UpstreamDependenciesJson,
                        downstreamJson: biProcess.DownstreamDependenciesJson,
                        dependenciesJson: biProcess.DependenciesJson,
                        externalJson: biProcess.ExternalDependenciesJson
                    }).done(function () {
                        abp.notify.info(app.localize('SavedSuccessfully'));
                        _modalManager.close();
                    }).fail(function () {
                        abp.message.error('Error updating dependencies');
                        _modalManager.setBusy(false);
                    });
                } else {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    _modalManager.close();
                }
            }).fail(function () {
                _modalManager.setBusy(false);
            });
        };

        // ===== DEPENDENCY CONVERSION FUNCTIONS =====
        // Functions to convert HTML table data to JSON format for BiProcess dependencies
        
        function CollectDependencyData(type) {
            console.log('=== CollectDependencyData called for type:', type, '===');
            var dependencies = [];
            var tableBodyId = '#' + type + 'TableBody';
            var tableSelector = tableBodyId + ' tr';
            
            console.log('Looking for rows in:', tableSelector);
            var rows = $(tableSelector);
            console.log('Found', rows.length, 'rows to process');

            if (type === 'external') {
                // Get current process ID for external dependencies
                var processId = parseInt($('#currentProcessId').val()) || parseInt($('#ProcessId').val());
                
                // Handle external dependencies (vendor-service based)
                rows.each(function (index) {
                    var row = $(this);
                    var slider = row.find('.external-dependency-slider');
                    
                    if (slider.length > 0) {
                        var vendorId = parseInt(slider.data('vendor-id'));
                        var serviceName = slider.data('service-name');
                        var level = parseInt(slider.val());

                        // Handle external table structure properly
                        var allCells = row.find('td');
                        var vendorName = '';
                        var actualServiceName = '';
                        
                        console.log('External row cells count:', allCells.length);
                        console.log('External cell contents:', allCells.map(function(i, cell) { return $(cell).text().trim(); }).get());
                        
                        // External dependency table typically has 3 columns: Vendor, Service, Level
                        if (allCells.length >= 3) {
                            // First row in vendor group: [Vendor, Service, Level]
                            vendorName = $(allCells[0]).text().trim();
                            actualServiceName = $(allCells[1]).text().trim();
                        } else if (allCells.length === 2) {
                            // Subsequent rows in vendor group: [Service, Level]
                            // Get vendor name from the closest previous row with rowspan in the same table
                            var prevRowWithVendor = null;
                            var currentRow = row;
                            
                            // Look backwards row by row until we find one with rowspan
                            while (currentRow.length > 0) {
                                currentRow = currentRow.prev('tr');
                                if (currentRow.length > 0) {
                                    var rowspanCell = currentRow.find('td[rowspan]').first();
                                    if (rowspanCell.length > 0) {
                                        prevRowWithVendor = rowspanCell;
                                        break;
                                    }
                                }
                            }
                            
                            vendorName = prevRowWithVendor && prevRowWithVendor.length > 0 ? prevRowWithVendor.text().trim() : '';
                            actualServiceName = $(allCells[0]).text().trim();
                        } else {
                            vendorName = $(allCells[0]).text().trim();
                        }
                        
                        // Use the service name from the data attribute if available, otherwise use extracted text
                        var finalServiceName = serviceName || actualServiceName;

                        // Build the external dependency object
                        var dependency = {
                            VendorId: vendorId,
                            VendorName: vendorName,
                            ServiceName: finalServiceName,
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
                    
                    // Handle rowspan properly - check table structure more carefully
                    var allCells = row.find('td');
                    var departmentName = '';
                    var processTitle = '';
                    
                    console.log('Row cells count:', allCells.length);
                    console.log('Cell contents:', allCells.map(function(i, cell) { return $(cell).text().trim(); }).get());
                    
                    // Dependency tables typically have 3 columns: Department, Process, Level
                    // Rows with department cell: [Department, Process, Level]
                    // Rows under rowspan: [Process, Level] (department cell missing due to rowspan)
                    
                    if (allCells.length >= 3) {
                        // First row in department group: [Department, Process, Level]
                        departmentName = $(allCells[0]).text().trim();
                        processTitle = $(allCells[1]).text().trim();
                    } else if (allCells.length === 2) {
                        // Subsequent rows in department group: [Process, Level]
                        // Get department name from the closest previous row with rowspan
                        var prevRowWithDept = null;
                        var currentRow = row;
                        
                        // Look backwards row by row until we find one with rowspan
                        while (currentRow.length > 0) {
                            currentRow = currentRow.prev('tr');
                            if (currentRow.length > 0) {
                                var rowspanCell = currentRow.find('td[rowspan]').first();
                                if (rowspanCell.length > 0) {
                                    prevRowWithDept = rowspanCell;
                                    break;
                                }
                            }
                        }
                        
                        departmentName = prevRowWithDept && prevRowWithDept.length > 0 ? prevRowWithDept.text().trim() : '';
                        processTitle = $(allCells[0]).text().trim();
                    } else {
                        console.warn('Unexpected table structure - cells count:', allCells.length);
                        processTitle = $(allCells[0]).text().trim();
                    }
                    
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
                });
            }
            
            console.log('=== CollectDependencyData completed ===');
            console.log('Total dependencies collected:', dependencies.length);
            return dependencies;
        }

        // Function to convert table data to DependenciesJson format (nested structure)
        function GetDependenciesJsonFormat() {
            var processId = $('#currentProcessId').val() || $('#ProcessId').val();
            var processName = $('#currentProcessName').val() || $('#ProcessName').val();
            
            var upstreamData = CollectDependenciesGroupedByDepartment('upstream');
            var downstreamData = CollectDependenciesGroupedByDepartment('downstream');
            var externalData = CollectDependencyData('external'); // External uses simple format, not grouped
            
            var dependenciesJson = {
                ProcessId: processId,
                ProcessName: processName,
                Dependencies: {
                    Upstream: upstreamData,
                    Downstream: downstreamData,
                    External: externalData
                }
            };
            
            console.log('Generated DependenciesJson:', dependenciesJson);
            return JSON.stringify(dependenciesJson);
        }

        function CollectDependenciesGroupedByDepartment(type) {
            var tableBodyId = '#' + type + 'TableBody';
            var rows = $(tableBodyId + ' tr');
            var departmentGroups = {};
            
            rows.each(function() {
                var row = $(this);
                var processId = row.data('process-id');
                var departmentId = row.data('department-id');
                var sliderClass = type === 'upstream' ? '.upstream-slider' : '.downstream-slider';
                var level = parseInt(row.find(sliderClass).val());
                
                // Handle rowspan properly - check table structure more carefully
                var allCells = row.find('td');
                var departmentName = '';
                var processName = '';
                
                // Dependency tables typically have 3 columns: Department, Process, Level
                if (allCells.length >= 3) {
                    // First row in department group: [Department, Process, Level]
                    departmentName = $(allCells[0]).text().trim();
                    processName = $(allCells[1]).text().trim();
                } else if (allCells.length === 2) {
                    // Subsequent rows in department group: [Process, Level]
                    // Get department name from the closest previous row with rowspan
                    var prevRowWithDept = null;
                    var currentRow = row;
                    
                    // Look backwards row by row until we find one with rowspan
                    while (currentRow.length > 0) {
                        currentRow = currentRow.prev('tr');
                        if (currentRow.length > 0) {
                            var rowspanCell = currentRow.find('td[rowspan]').first();
                            if (rowspanCell.length > 0) {
                                prevRowWithDept = rowspanCell;
                                break;
                            }
                        }
                    }
                    
                    departmentName = prevRowWithDept && prevRowWithDept.length > 0 ? prevRowWithDept.text().trim() : '';
                    processName = $(allCells[0]).text().trim();
                } else {
                    processName = $(allCells[0]).text().trim();
                }
                
                // Get dependency level name
                var dependencyLevelName = '';
                if (level === 1) dependencyLevelName = 'Low';
                else if (level === 2) dependencyLevelName = 'Medium';
                else if (level === 3) dependencyLevelName = 'High';
                
                var deptKey = departmentId + '_' + departmentName;
                
                if (!departmentGroups[deptKey]) {
                    departmentGroups[deptKey] = {
                        DepartmentId: departmentId,
                        DepartmentName: departmentName,
                        Processes: []
                    };
                }
                
                departmentGroups[deptKey].Processes.push({
                    ProcessId: processId,
                    ProcessName: processName,
                    DependencyLevel: level,
                    DependencyLevelName: dependencyLevelName
                });
            });
            
            // Convert to array
            return Object.values(departmentGroups);
        }

        // Function to get both formats
        function GetAllDependencyFormats() {
            var upstreamDeps = CollectDependencyData('upstream');
            var downstreamDeps = CollectDependencyData('downstream');
            var externalDeps = CollectDependencyData('external');
            var dependenciesJson = GetDependenciesJsonFormat();
            
            return {
                UpstreamDependenciesJson: JSON.stringify(upstreamDeps),
                DownstreamDependenciesJson: JSON.stringify(downstreamDeps),
                ExternalDependenciesJson: JSON.stringify(externalDeps),
                DependenciesJson: dependenciesJson,
                UpstreamDependencies: upstreamDeps,
                DownstreamDependencies: downstreamDeps,
                ExternalDependencies: externalDeps
            };
        }

        // ===== EDIT MODE FUNCTIONS =====
        // Functions to populate matrix tables from JSON data in edit mode

        // MOVED TO Dependency.js: LoadUpstreamDependenciesFromJSON and LoadDownstreamDependenciesFromJSON functions moved to match external pattern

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

        function SetUpstreamDependencyLevels(dependencies) {
            console.log('Setting upstream dependency levels:', dependencies);
            
            $.each(dependencies, function (index, dep) {
                var processId = dep.ProcessId || dep.processId;
                var level = dep.DependencyLevel || dep.dependencyLevel || 2;
                
                console.log('Setting upstream level for processId:', processId, 'to level:', level);
                
                // Find the slider for this process and set its level
                var slider = $('#upstreamTableBody').find('.upstream-slider[data-process-id="' + processId + '"]');
                if (slider.length > 0) {
                    slider.val(level).trigger('input');
                    console.log('Upstream slider updated for process:', processId);
                } else {
                    console.warn('Upstream slider not found for process:', processId);
                }
            });
        }

        function SetDownstreamDependencyLevels(dependencies) {
            console.log('Setting downstream dependency levels:', dependencies);
            
            $.each(dependencies, function (index, dep) {
                var processId = dep.ProcessId || dep.processId;
                var level = dep.DependencyLevel || dep.dependencyLevel || 2;
                
                console.log('Setting downstream level for processId:', processId, 'to level:', level);
                
                // Find the slider for this process and set its level
                var slider = $('#downstreamTableBody').find('.downstream-slider[data-process-id="' + processId + '"]');
                if (slider.length > 0) {
                    slider.val(level).trigger('input');
                    console.log('Downstream slider updated for process:', processId);
                } else {
                    console.warn('Downstream slider not found for process:', processId);
                }
            });
        }

        function SetExternalDependencyLevels(dependencies) {
            console.log('Setting external dependency levels:', dependencies);
            console.log('Total external table rows:', $('#externalTableBody tr').length);
            console.log('Total external sliders found:', $('#externalTableBody .external-dependency-slider').length);
            
            $.each(dependencies, function (index, dep) {
                var vendorId = dep.VendorId || dep.vendorId;
                var serviceName = dep.ServiceName || dep.serviceName;
                var level = dep.DependencyLevel || dep.dependencyLevel || 2;
                
                console.log('Looking for slider with vendorId:', vendorId, 'serviceName:', serviceName, 'level:', level);
                
                // Try multiple selector approaches
                var slider = $('#externalTableBody').find('.external-dependency-slider[data-vendor-id="' + vendorId + '"][data-service-name="' + serviceName + '"]');
                
                if (slider.length === 0) {
                    // Try using jQuery data() method (converts kebab-case to camelCase)
                    slider = $('#externalTableBody').find('.external-dependency-slider').filter(function() {
                        return $(this).data('vendorId') == vendorId && $(this).data('serviceName') == serviceName;
                    });
                }
                
                if (slider.length === 0) {
                    // Try case-insensitive service name match with camelCase data attributes
                    slider = $('#externalTableBody').find('.external-dependency-slider').filter(function() {
                        var sliderVendorId = $(this).data('vendorId');
                        var sliderServiceName = $(this).data('serviceName');
                        return sliderVendorId == vendorId && 
                               sliderServiceName && serviceName && 
                               sliderServiceName.toLowerCase() === serviceName.toLowerCase();
                    });
                }
                
                console.log('Found sliders:', slider.length);
                
                if (slider.length > 0) {
                    console.log('Setting slider level to:', level);
                    slider.val(level).trigger('input');
                    console.log('External slider updated for vendor:', vendorId, 'service:', serviceName);
                    
                    // Also manually update the badge states to ensure they're visible
                    var container = slider.closest('.dependency-level-container');
                    var badgeContainer = container.find('.slider-labels');
                    badgeContainer.find('.badge1').removeClass('active');
                    
                    if (level === 1) {
                        badgeContainer.find('.level-low').addClass('active');
                    } else if (level === 2) {
                        badgeContainer.find('.level-medium').addClass('active');
                    } else if (level === 3) {
                        badgeContainer.find('.level-high').addClass('active');
                    }
                } else {
                    console.warn('Could not find slider for vendorId:', vendorId, 'serviceName:', serviceName);
                }
            });
        }

        // Handle badge clicks for all dependencies - supports upstream/downstream and external
        $(document).on('click', '.slider-labels .badge1', function () {
            var level;
            if ($(this).hasClass('level-low')) {
                level = 1;
            } else if ($(this).hasClass('level-medium')) {
                level = 2;
            } else if ($(this).hasClass('level-high')) {
                level = 3;
            }

            if (level) {
                // Find slider - could be upstream, downstream, or external
                var slider = $(this).closest('tr').find('.upstream-slider, .downstream-slider, .external-dependency-slider');
                var type = 'unknown';
                if (slider.hasClass('upstream-slider')) {
                    type = 'upstream';
                } else if (slider.hasClass('downstream-slider')) {
                    type = 'downstream';
                } else if (slider.hasClass('external-dependency-slider')) {
                    type = 'external';
                }
                
                slider.val(level).trigger('input');
                console.log('Badge clicked - Level:', level, 'Type:', type, 'Slider updated');

                // The tab update will be triggered by the slider input event above
                // No need to call updateTabHighestLevel here as it's already called in the slider handler
            }
        });

        // Expose edit mode functions globally for use in CSHTML
        //window.LoadBIProcessUpstreamDependenciesFromJSON = LoadUpstreamDependenciesFromJSON;
        //window.LoadBIProcessDownstreamDependenciesFromJSON = LoadDownstreamDependenciesFromJSON;
        //window.LoadBIProcessExternalDependenciesFromJSON = LoadExternalDependenciesFromJSON;

        // Initialize dependency modal when document is ready
        //function InitializeDependencyModal() {
        //    console.log('Initializing dependency modal from _CreateOrEditModal.js');
            
        //    // Initialize fullscreen toggle
        //    $("#toggle_fullscreen").off('click').on('click', function (e) {
        //        e.preventDefault();
        //        var $this = $(this);
        //        var parentElement = $this.closest('.modal-dialog');
        //        if (parentElement.hasClass('modal-xl1')) {
        //            parentElement.removeClass('modal-xl1');
        //            parentElement.addClass('modal-fullscreen');
        //        }
        //        else if (parentElement.hasClass('modal-fullscreen')) {
        //            parentElement.removeClass('modal-fullscreen');
        //            parentElement.addClass('modal-xl1');
        //        }
        //    });

        //    // Initialize tooltips
        //    $('[data-toggle="tooltip"]').tooltip();

        //    // Initialize tab events
        //    $('a[data-toggle="pill"]').off('shown.bs.tab').on('shown.bs.tab', function (e) {
        //        var target = $(e.target).attr("data-Id");
        //        var target1 = $(e.target).data("val");
        //        $("#CId").val(target);
        //        $("#Htitle").text(target1);
                
        //        abp.ui.setBusy('#HazardTabContent');
        //        $.ajax({
        //            type: "POST",
        //            url: abp.appPath + 'App/BIProcesses/UpdateProcessVC',
        //            dataType: "html",
        //            cache: true,
        //            data: { Id: target },
        //            success: function (data) {
        //                $("#HazardTabContent").html("");
        //                $("#HazardTabContent").html(data);
        //                abp.ui.clearBusy('#HazardTabContent');
        //            },
        //            error: function (data) {
        //                abp.ui.clearBusy('#HazardTabContent');
        //            },
        //        });
        //    });

        //    // Initialize form check input events
        //    $(document).off('change', ".form-check-input").on('change', ".form-check-input", function (e) {
        //        e.stopImmediatePropagation();
        //        var radioValue = $("input[name='clType']:checked").val();
                
        //        if (radioValue == "1") {
        //            $(this).closest('div').css('background-color', 'lightgrey');
        //        } else if (radioValue == "2") {
        //            $(this).closest('div').css('background-color', '#E1F0DE');
        //        } else if (radioValue == "3") {
        //            $(this).closest('div').css('background-color', '');
        //        } else if (radioValue == "4") {
        //            $(this).closest('div').css('background-color', '');
        //        }
        //    });

        //    // Initialize dependency save button
        //    InitializeDependencySaveButton();
            
        //    // Initialize upstream/downstream dependency event handlers with delay to ensure DOM is ready
        //    setTimeout(function() {
        //        InitializeUpstreamDownstreamEventHandlers();
        //        console.log('Upstream/downstream event handlers initialized');
        //    }, 100);
            
        //    // Initialize Select2 dropdowns for dependencies modal
         
            
        //    // Call the initialization function to load existing dependencies
        //    setTimeout(function() {
        //        if (typeof InitializeDependencyModalEditMode === 'function') {
        //            InitializeDependencyModalEditMode();
        //        } else {
        //            console.warn('InitializeDependencyModalEditMode function not found');
        //        }
        //    }, 200); // Delay a bit more to ensure event handlers are set up first
        //}

        // Initialize dependency save button
        function InitializeDependencySaveButton() {
            // Declare service if not already available
            if (typeof _biGeneralsService === 'undefined') {
                var _biGeneralsService = abp.services.app.biGenerals;
            }
            // Save button click handler for dependency modal
            $(document).off('click', '.save-dependency-btn').on('click', '.save-dependency-btn', function() {
                var processId = parseInt($('#ProcessId').val());
                if (!processId) {
                    abp.message.error('Process ID is required');
                    return;
                }

                // Collect upstream dependencies
                var upstreamDependencies = [];
                $('#upstreamDependencyTable tbody tr').each(function() {
                    var row = $(this);
                    var department = row.find('td:first').text().trim();
                    var process = row.find('td:eq(1)').text().trim();
                    var slider = row.find('.upstream-slider');
                    
                    if (department && process && slider.length > 0) {
                        upstreamDependencies.push({
                            DepartmentName: department,
                            ProcessTitle: process,
                            DependencyLevel: parseInt(slider.val()),
                            Type: 'Upstream'
                        });
                    }
                });

                // Collect downstream dependencies  
                var downstreamDependencies = [];
                $('#downstreamDependencyTable tbody tr').each(function() {
                    var row = $(this);
                    var department = row.find('td:first').text().trim();
                    var process = row.find('td:eq(1)').text().trim();
                    var slider = row.find('.downstream-slider');
                    
                    if (department && process && slider.length > 0) {
                        downstreamDependencies.push({
                            DepartmentName: department,
                            ProcessTitle: process,
                            DependencyLevel: parseInt(slider.val()),
                            Type: 'Downstream'
                        });
                    }
                });

                // Collect external dependencies from matrix table
                var externalDependencies = [];
                $('#externalDependencyTable tbody tr').each(function() {
                    var row = $(this);
                    var vendorCell = row.find('td:first');
                    var serviceCell = row.find('td:eq(1)');
                    var slider = row.find('.external-dependency-slider');
                    
                    // Skip rows without vendor cell (rowspan rows)
                    if (vendorCell.length === 0) {
                        vendorCell = row.prevAll('tr').find('td:first').last();
                    }
                    
                    if (vendorCell.length > 0 && serviceCell.length > 0 && slider.length > 0) {
                        var vendorName = vendorCell.text().trim();
                        var serviceName = serviceCell.text().trim();
                        var level = parseInt(slider.val());
                        var vendorId = slider.data('vendor-id');
                        
                        if (vendorName && serviceName && vendorId) {
                            externalDependencies.push({
                                VendorId: vendorId,
                                VendorName: vendorName,
                                ServiceName: serviceName,
                                DependencyLevel: level,
                                Type: 'External'
                            });
                        }
                    }
                });

                // Prepare JSON data
                var upstreamJson = JSON.stringify(upstreamDependencies);
                var downstreamJson = JSON.stringify(downstreamDependencies);
                var externalJson = JSON.stringify(externalDependencies);
                
                // Combine all dependencies for dependenciesJson
                var allDependencies = [...upstreamDependencies, ...downstreamDependencies, ...externalDependencies];
                var dependenciesJson = JSON.stringify(allDependencies);

                console.log('Saving dependencies:', {
                    processId: processId,
                    upstreamJson: upstreamJson,
                    downstreamJson: downstreamJson,
                    externalJson: externalJson,
                    dependenciesJson: dependenciesJson
                });

                // Show loading
                abp.ui.setBusy($('#DependencyModal'));

                // Call UpdateProcessDependencies using BIGenerals AppService
                _biGeneralsService.updateProcessDependencies({
                    processId: processId,
                    upstreamJson: upstreamJson,
                    downstreamJson: downstreamJson,
                    externalJson: externalJson,
                    dependenciesJson: dependenciesJson
                }).done(function(response) {
                    abp.ui.clearBusy($('#DependencyModal'));
                    abp.message.success('Dependencies saved successfully');
                    $('#DependencyModal').modal('hide');
                    
                    // Refresh the main page if needed
                    if (typeof refreshDependencyTables === 'function') {
                        refreshDependencyTables();
                    }
                }).fail(function(error) {
                    abp.ui.clearBusy($('#DependencyModal'));
                    console.error('Error saving dependencies:', error);
                    abp.message.error('Error saving dependencies');
                });
            });
        }

        // ============= DEPARTMENT DROPDOWN EVENT HANDLERS (Step 1) =============
        
        // UpDepartments change event handler
        $('#UpDepartments').on('change', function () {
            console.log('=== UpDepartments change event triggered ===');
            var selectedDepartments = $(this).val();
            console.log('Selected upstream departments:', selectedDepartments);
            
            if (selectedDepartments && selectedDepartments.length > 0) {
                LoadProcessesForDepartments(selectedDepartments, '#upstreamProcesses', 'upstream');
            } else {
                $('#upstreamProcesses').empty().append('<option value="">Select departments first</option>');
                $('#upstreamTableContainer').hide();
            }
        });

        // DnDepartments change event handler  
        $('#DnDepartments').on('change', function () {
            console.log('=== DnDepartments change event triggered ===');
            var selectedDepartments = $(this).val();
            console.log('Selected downstream departments:', selectedDepartments);
            
            if (selectedDepartments && selectedDepartments.length > 0) {
                LoadProcessesForDepartments(selectedDepartments, '#downstreamProcesses', 'downstream');
            } else {
                $('#downstreamProcesses').empty().append('<option value="">Select departments first</option>');
                $('#downstreamTableContainer').hide();
            }
        });

        // ============= PROCESS DROPDOWN EVENT HANDLERS (Step 2) =============
        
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

        // ============= VENDOR DROPDOWN EVENT HANDLERS (Step 3) =============
        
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

        // ============= SERVICES DROPDOWN EVENT HANDLERS (Step 4) =============
        
        // Services change event handler
        $('#Services').on('change', function () {
            console.log('=== Services change event triggered ===');
            var selectedServices = $(this).val();
            var selectedVendors = $('#Vendors').val();
            console.log('Selected services:', selectedServices);
            console.log('Selected vendors:', selectedVendors);
            
            if (selectedServices && selectedServices.length > 0 && selectedVendors && selectedVendors.length > 0) {
                PopulateExternalDependencyTable(selectedVendors, selectedServices);
            } else {
                $('#externalTableContainer').hide();
            }
        });

        //// Function to get highest dependency level in table
        //function getHighestLevelInTable(type) {
        //    var tableSelector = type === 'upstream' ? '#upstreamTableBody' : 
        //                       type === 'downstream' ? '#downstreamTableBody' : 
        //                       '#externalTableBody';
        //    var sliderClass = type === 'upstream' ? '.upstream-slider' : 
        //                     type === 'downstream' ? '.downstream-slider' : 
        //                     '.external-dependency-slider';
            
        //    console.log('Getting highest level for type:', type);
        //    var sliders = $(tableSelector).find(sliderClass);
        //    console.log('Found sliders:', sliders.length);
            
        //    var highestLevel = 0;
        //    sliders.each(function() {
        //        var level = parseInt($(this).val());
        //        if (level > highestLevel) {
        //            highestLevel = level;
        //        }
        //    });
            
        //    console.log('Highest level found:', highestLevel);
        //    return highestLevel;
        //}
        
        //// Function to update tab with badge showing highest level
        function updateTabBadge(type, level) {
            var tabId = type === 'upstream' ? '#v-pills-upstream-tab' : 
                       type === 'downstream' ? '#v-pills-downstream-tab' : 
                       '#v-pills-external-tab';
                       
            var existingBadge = $(tabId).find('.badge-level');
            existingBadge.remove();
            
            if (level > 0) {
                var badgeClass = level === 1 ? 'badge-success' : 
                                level === 2 ? 'badge-warning' : 'badge-danger';
                var badgeText = level === 1 ? 'Low' : 
                               level === 2 ? 'Medium' : 'High';
                               
                var badge = $('<span>')
                    .addClass('badge1 badge-level ml-1 ' + badgeClass)
                    .text(badgeText);
                    
                $(tabId).append(badge);
            }
        }
        
        //// Function to find highest dependency level and update tab badge
        function updateTabHighestLevel(specificType) {
            console.log('Updating tab highest level for:', specificType);
            
            if (!specificType || specificType === 'upstream') {
                var upstreamHighest = getHighestLevelInTable('upstream');
                updateTabBadge('upstream', upstreamHighest);
            }
            
            if (!specificType || specificType === 'downstream') {
                var downstreamHighest = getHighestLevelInTable('downstream');
                updateTabBadge('downstream', downstreamHighest);
            }
            
            if (!specificType || specificType === 'external') {
                var externalHighest = getHighestLevelInTable('external');
                updateTabBadge('external', externalHighest);
            }
        }

        // ============= EXTERNAL DEPENDENCY FUNCTIONS (moved from Dependency.js) =============
        
        //// External dependency edit mode variables
        //var editModeExternalDependencies = null;
        //var isExternalDependencyEditMode = false;
        
        // Initialize all dependency loading functions when modal opens
        function InitializeDependencyModalEditMode() {
            console.log('=== InitializeDependencyModalEditMode called ===');
            
            // Wait for DOM elements to be ready and dropdowns to be initialized
            setTimeout(function() {
                console.log('Starting dependency initialization after DOM ready delay...');
                
                // Check for upstream dependencies JSON data (from hidden field)
                var upstreamJson = $('#hiddenUpstreamDependenciesJson').val();
                console.log('Upstream JSON from hidden field:', upstreamJson);
                if (upstreamJson && upstreamJson !== '' && upstreamJson !== 'null') {
                    console.log('Loading upstream dependencies from JSON:', upstreamJson);
                    setTimeout(function() {
                        LoadUpstreamDependenciesFromJSON(upstreamJson);
                    }, 100);
                }
                
                // Check for downstream dependencies JSON data (from hidden field)
                var downstreamJson = $('#hiddenDownstreamDependenciesJson').val();
                console.log('Downstream JSON from hidden field:', downstreamJson);
                if (downstreamJson && downstreamJson !== '' && downstreamJson !== 'null') {
                    console.log('Loading downstream dependencies from JSON:', downstreamJson);
                    setTimeout(function() {
                        LoadDownstreamDependenciesFromJSON(downstreamJson);
                    }, 200);
                }
                
                // Check for external dependencies JSON data (from hidden field)
                var externalJson = $('#hiddenExternalDependenciesJson').val();
                console.log('External JSON from hidden field:', externalJson);
                if (externalJson && externalJson !== '' && externalJson !== 'null') {
                    console.log('Loading external dependencies from JSON:', externalJson);
                    setTimeout(function() {
                        LoadExternalDependenciesFromJSON(externalJson);
                    }, 300);
                }
                
            }, 500); // Wait 500ms for modal and dropdowns to be fully initialized
            
            console.log('=== InitializeDependencyModalEditMode setup completed ===');
        }

        //// Global wrapper functions to call dependency loading functions
        //function LoadUpstreamDependenciesInModal(jsonData) {
        //    if (window.LoadBIProcessUpstreamDependenciesFromJSON) {
        //        window.LoadBIProcessUpstreamDependenciesFromJSON(jsonData);
        //    } else {
        //        console.error('LoadBIProcessUpstreamDependenciesFromJSON function not available');
        //    }
        //}

        //function LoadDownstreamDependenciesInModal(jsonData) {
        //    if (window.LoadBIProcessDownstreamDependenciesFromJSON) {
        //        window.LoadBIProcessDownstreamDependenciesFromJSON(jsonData);
        //    } else {
        //        console.error('LoadBIProcessDownstreamDependenciesFromJSON function not available');
        //    }
        //}

        // REMOVED: LoadExternalDependenciesInModal function - was duplicate of LoadExternalDependenciesFromJSON causing double trigger

        // COMMENTED OUT: External dependency event handlers moved back to Dependency.js to match upstream/downstream pattern
        // function InitializeExternalDependencyEventHandlers() {
        //     // This functionality has been moved to Dependency.js
        // }

        // Populate external dependency table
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

        // Load services for selected vendors
        function LoadServicesForVendors(vendorIds) {
            console.log('ðŸ”¥ LoadServicesForVendors called with:', vendorIds);
            
            if (!vendorIds || vendorIds.length === 0) {
                console.log('No vendors selected - disabling services dropdown');
                $('#Services').prop('disabled', true);
                $('#Services').empty().append('<option value="">Select vendors first</option>');
                $('#externalTableContainer').hide();
                return;
            }

            // Save current service selections before loading new services
            var currentServices = $('#Services').val() || [];
            console.log('Saved current services before vendor change:', currentServices);

            $('#Services').prop('disabled', true);
            $('#Services').empty().append('<option value="">Loading...</option>');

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

                            // Restore service selections that are still available
                            if (currentServices.length > 0) {
                                setTimeout(function () {
                                    var availableServices = $('#Services option').map(function () { return this.value; }).get();
                                    var restoreServices = currentServices.filter(function (service) {
                                        return availableServices.includes(service);
                                    });

                                    if (restoreServices.length > 0) {
                                        $('#Services').val(restoreServices).trigger('change');
                                    } else {
                                        $('#externalTableContainer').hide();
                                    }
                                }, 100);
                            } else {
                                $('#externalTableContainer').hide();
                            }
                        }
                    },
                    error: function (error) {
                        console.error('Error loading services for vendor', vendorId, ':', error);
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

        // Load processes for selected departments (moved from Dependency.js to match LoadServicesForVendors pattern)
        function LoadProcessesForDepartments(departmentIds, processSelectId, type, callback) {
            console.log('=== LoadProcessesForDepartments called ===');
            console.log('Department IDs:', departmentIds);
            console.log('Target selector:', processSelectId);
            console.log('Type:', type);
            console.log('Has callback:', !!callback);
            console.log('Target element exists?', $(processSelectId).length > 0);
            console.log('Stack trace:', new Error().stack);

            if (!departmentIds || departmentIds.length === 0) {
                console.log('No departments provided, disabling dropdown');
                $(processSelectId).prop('disabled', true);
                $(processSelectId).empty().append('<option value="">Select departments first</option>');
                $(processSelectId).trigger('change');
                if (callback) callback(false);
                return;
            }

            // Save current process selections before loading new processes
            var currentProcesses = $(processSelectId).val() || [];
            console.log('Saved current processes before department change:', currentProcesses);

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
                    console.log('Response.result length:', response.result ? response.result.result.length : 'N/A');

                    if (response.success && response.result) {
                        console.log('Calling PopulateProcessDropdown with', response.result.result.length, 'processes');
                        PopulateProcessDropdown(response.result.result, processSelectId);
                        console.log('Process dropdown populated, now restoring previous selections');
                        
                        // Restore previously selected processes that are still available
                        setTimeout(function () {
                            if (currentProcesses.length > 0) {
                                var availableProcesses = $(processSelectId + ' option').map(function () { return this.value; }).get();
                                var restoreProcesses = currentProcesses.filter(function (process) {
                                    return availableProcesses.includes(process);
                                });

                                if (restoreProcesses.length > 0) {
                                    $(processSelectId).val(restoreProcesses).trigger('change');
                                    console.log('Restored processes:', restoreProcesses);
                                } else {
                                    console.log('No previous processes could be restored');
                                }
                            }
                        }, 100);
                        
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

        //// Populate table from edit mode data
        //function populateTableFromEditModeData(vendorIds, serviceNames, editModeData, vendorData, tableBody) {
        //    // Group edit mode data by vendor
        //    var vendorServiceMap = {};
        //    var totalServiceRows = 0;

        //    // Build vendor-service map from edit mode data
        //    $.each(editModeData, function (index, dependency) {
        //        var vendorId = dependency.VendorId || dependency.vendorId;
        //        var serviceName = dependency.ServiceName || dependency.serviceName;
        //        var dependencyLevel = dependency.DependencyLevel || dependency.dependencyLevel || 2;

        //        if (vendorId && serviceName) {
        //            if (!vendorServiceMap[vendorId]) {
        //                vendorServiceMap[vendorId] = {
        //                    name: vendorData[vendorId] || 'Unknown Vendor',
        //                    services: []
        //                };
        //            }
        //            vendorServiceMap[vendorId].services.push({
        //                name: serviceName,
        //                level: dependencyLevel
        //            });
        //        }
        //    });

        //    console.log('Edit mode vendor-service map:', vendorServiceMap);

        //    // Create table rows from edit mode data
        //    $.each(vendorIds, function (vendorIndex, vendorId) {
        //        if (vendorServiceMap[vendorId]) {
        //            var vendorInfo = vendorServiceMap[vendorId];
        //            var isFirstService = true;

        //            $.each(vendorInfo.services, function (serviceIndex, serviceInfo) {
        //                var row = $('<tr>');

        //                // Vendor column (with rowspan for first service)
        //                if (isFirstService) {
        //                    var vendorCell = $('<td>').attr('rowspan', vendorInfo.services.length).text(vendorInfo.name);
        //                    row.append(vendorCell);
        //                    isFirstService = false;
        //                }

        //                // Service column
        //                row.append($('<td>').text(serviceInfo.name));

        //                // Dependency Level column
        //                var levelCell = $('<td>').addClass('text-center');
        //                var sliderContainer = $('<div>').addClass('dependency-level-container');

        //                var slider = $('<input>')
        //                    .attr('type', 'range')
        //                    .attr('min', '1')
        //                    .attr('max', '3')
        //                    .attr('value', serviceInfo.level)
        //                    .addClass('form-control-range external-dependency-slider')
        //                    .attr('data-vendor-id', vendorId)
        //                    .attr('data-service-name', serviceInfo.name);

        //                var badgeContainer = $('<div>').addClass('slider-labels mt-2 d-flex justify-content-between');
        //                badgeContainer.append('<span class="badge1 badge-success level-low' + (serviceInfo.level == 1 ? ' active' : '') + '">Low</span>');
        //                badgeContainer.append('<span class="badge1 badge-warning level-medium' + (serviceInfo.level == 2 ? ' active' : '') + '">Medium</span>');
        //                badgeContainer.append('<span class="badge1 badge-danger level-high' + (serviceInfo.level == 3 ? ' active' : '') + '">High</span>');

        //                sliderContainer.append(slider);
        //                sliderContainer.append(badgeContainer);
        //                levelCell.append(sliderContainer);
        //                row.append(levelCell);

        //                tableBody.append(row);
        //                totalServiceRows++;
        //            });
        //        }
        //    });

        //    // Update counts and finalize
        //    $('#externalVendorCount').text(vendorIds.length);
        //    $('#externalServiceCount').text(totalServiceRows);
        //    $('#externalTableContainer').show();
        //    InitializeExternalDependencySliders();

        //    setTimeout(function () {
        //        if (window.updateTabHighestLevel) {
        //            window.updateTabHighestLevel('external');
        //        }
        //    }, 100);
        //}

        function populateTableFromLiveData(vendorIds, serviceNames, vendorData, tableBody) {
            console.log('Populating from live data');
            
            // Load services for each vendor to create the table
            var vendorServicesMap = {};
            var processedVendors = 0;
            var totalVendors = vendorIds.length;
            var totalServiceRows = 0;
            
            $.each(vendorIds, function (vendorIndex, vendorId) {
                $.ajax({
                    url: abp.appPath + 'App/Vendors/GetServicesForVendors',
                    type: 'POST',
                    data: { vendorIds: [vendorId] },
                    success: function (data) {
                        vendorServicesMap[vendorId] = data.result.result || [];
                        processedVendors++;
                        
                        if (processedVendors === totalVendors) {
                            // All vendor services loaded, now populate table
                            $.each(vendorIds, function (vendorIndex, vendorId) {
                                var vendorName = vendorData[vendorId] || 'Unknown Vendor';
                                var vendorServices = vendorServicesMap[vendorId] || [];

                                // Filter to only show selected services that this vendor actually provides
                                var vendorSelectedServices = vendorServices.filter(function (service) {
                                    return serviceNames.includes(service);
                                });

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
                                            .attr('value', '2')  // Default to Medium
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

                            // Update counts and finalize
                            $('#externalVendorCount').text(vendorIds.length);
                            $('#externalServiceCount').text(totalServiceRows);
                            $('#externalTableContainer').show();
                            InitializeExternalDependencySliders();

                            setTimeout(function () {
                                if (window.updateTabHighestLevel) {
                                    window.updateTabHighestLevel('external');
                                }
                            }, 100);
                        }
                    },
                    error: function (error) {
                        console.error('Error loading services for vendor', vendorId, ':', error);
                        vendorServicesMap[vendorId] = [];
                        processedVendors++;
                        
                        if (processedVendors === totalVendors) {
                            // Even with errors, finalize the table
                            $('#externalTableContainer').show();
                            InitializeExternalDependencySliders();
                        }
                    }
                });
            });
        }

        function InitializeExternalDependencySliders() {
            $('.external-dependency-slider').off('input').on('input', function () {
                var slider = $(this);
                var value = parseInt(slider.val());
                var container = slider.closest('.dependency-level-container');
                var badgeContainer = container.find('.slider-labels');
                
                // Update badge states
                badgeContainer.find('.badge1').removeClass('active');
                if (value === 1) {
                    badgeContainer.find('.level-low').addClass('active');
                } else if (value === 2) {
                    badgeContainer.find('.level-medium').addClass('active');
                } else if (value === 3) {
                    badgeContainer.find('.level-high').addClass('active');
                }
                
                // Update external tab badge with highest level
                if (window.updateTabHighestLevel) {
                    window.updateTabHighestLevel('external');
                }
            });
        }

        // Expose dependency modal functions globally
    ////    window.InitializeDependencyModal = InitializeDependencyModal;
    //    window.InitializeDependencyModalEditMode = InitializeDependencyModalEditMode;
    //    // REMOVED: InitializeExternalDependencyEventHandlers - moved to Dependency.js
    //    window.LoadExternalDependenciesInModal = LoadExternalDependenciesInModal;
    //    window.LoadUpstreamDependenciesInModal = LoadUpstreamDependenciesInModal;
    //    window.LoadDownstreamDependenciesInModal = LoadDownstreamDependenciesInModal;
    //    window.LoadServicesForVendors = LoadServicesForVendors;
    //    window.LoadProcessesForDepartments = LoadProcessesForDepartments;
    //    window.PopulateExternalDependencyTable = PopulateExternalDependencyTable;

    //     Update upstream/downstream dependency table (moved from Dependency.js to match external pattern)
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

        // Initialize upstream/downstream sliders (moved from Dependency.js to match external pattern)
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

            console.log('Upstream/downstream dependency sliders initialized successfully');
        }

        //// Expose upstream/downstream table function globally
        //window.UpdateUpstreamDownstreamDependencyTable = UpdateUpstreamDownstreamDependencyTable;

        //// Expose flag setters for JSON loading state management
        //window.setUpstreamJSONLoading = function(state) {
        //    isUpstreamJSONLoading = state;
        //    console.log('Upstream JSON loading flag set to:', state);
        //};
        
        //window.setDownstreamJSONLoading = function(state) {
        //    isDownstreamJSONLoading = state;
        //    console.log('Downstream JSON loading flag set to:', state);
        //};

        //// Initialize dependency modal edit mode (moved from Dependency.js to match external pattern)
        //function InitializeDependencyModalEditMode() {
        //    console.log('=== InitializeDependencyModalEditMode called ===');
            
        //    // Check for upstream dependencies JSON data (from hidden field)
        //    var upstreamJson = $('#hiddenUpstreamDependenciesJson').val();
        //    console.log('Upstream JSON from hidden field:', upstreamJson);
        //    if (upstreamJson && upstreamJson !== '' && upstreamJson !== 'null') {
        //        console.log('Loading upstream dependencies from JSON:', upstreamJson);
        //        LoadUpstreamDependenciesFromJSON(upstreamJson);
        //    }

        //    // Check for downstream dependencies JSON data (from hidden field)
        //    var downstreamJson = $('#hiddenDownstreamDependenciesJson').val();
        //    console.log('Downstream JSON from hidden field:', downstreamJson);
        //    if (downstreamJson && downstreamJson !== '' && downstreamJson !== 'null') {
        //        console.log('Loading downstream dependencies from JSON:', downstreamJson);
        //        LoadDownstreamDependenciesFromJSON(downstreamJson);
        //    }

        //    // Check for external dependencies JSON data (from hidden field)
        //    var externalJson = $('#hiddenExternalDependenciesJson').val();
        //    console.log('External JSON from hidden field:', externalJson);
        //    if (externalJson && externalJson !== '' && externalJson !== 'null') {
        //        console.log('Loading external dependencies from JSON:', externalJson);
        //        LoadExternalDependenciesFromJSON(externalJson);
        //    }

        //    console.log('=== InitializeDependencyModalEditMode completed ===');
        //}

        //// Initialize upstream/downstream event handlers (ensure they're set up)
        //function InitializeUpstreamDownstreamEventHandlers() {
        //    console.log('=== Initializing upstream/downstream event handlers ===');
            
        //    // Check if elements exist before setting up handlers
        //    if ($('#UpDepartments').length === 0) {
        //        console.warn('#UpDepartments element not found');
        //        return false;
        //    }
        //    if ($('#DnDepartments').length === 0) {
        //        console.warn('#DnDepartments element not found'); 
        //        return false;
        //    }
        //    if ($('#upstreamProcesses').length === 0) {
        //        console.warn('#upstreamProcesses element not found');
        //        return false;
        //    }
        //    if ($('#downstreamProcesses').length === 0) {
        //        console.warn('#downstreamProcesses element not found');
        //        return false;
        //    }
            
        //    console.log('All required DOM elements found, event handlers should already be set up in Dependency.js');
        //    return true;
        //}

        // Expose the initialization function globally
        //window.InitializeDependencyModalEditMode = InitializeDependencyModalEditMode;
        //window.updateTabHighestLevel = updateTabHighestLevel;
        //window.getHighestLevelInTable = getHighestLevelInTable;
        
        //// Expose functions globally
        //window.GetBIProcessDependencies = GetAllDependencyFormats;
        //window.GetBIProcessDependenciesJson = GetDependenciesJsonFormat;
        //window.CollectBIProcessDependencyData = CollectDependencyData;
        
    };
})(jQuery);