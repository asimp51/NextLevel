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

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$biProcessInformationForm = _modalManager.getModal().find('form[name=BIProcessInformationsForm]');
            _$biProcessInformationForm.validate();
            //modal.find('#kt_repeater_2').repeater({
            //    initEmpty: false,

            //    defaultValues: {
            //        'text-input': 'foo'
            //    },

            //    show: function () {
            //        debugger;
            //        $(this).find("div[id='ion'").hide();

            //        var repeaterItems = $('span[id="incrementH"]').length;
            //        $(this).find("span[id='incrementH'").text(repeaterItems);
            //        $(this).slideDown();
            //    },

            //    hide: function (deleteElement) {
            //        var params = [this];
            //        debugger
            //        var id = "";
            //        if ($(this).find("input").length != 0) {
            //            id = $(this).find("input").val();
            //        }
            //        if (id != "") {
            //            abp.message.confirm(
            //                '',
            //                app.localize('AreYouSure'),
            //                function (isConfirmed) {
            //                    if (isConfirmed) {
            //                        _biProcessesService.delete({
            //                            id: id
            //                        }).done(function () {
            //                            $(this).slideUp(deleteElement);
            //                            abp.notify.success(app.localize('SuccessfullyDeleted'));
            //                            abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });

            //                            var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

            //                            for (let i = 0; i < repeaterItems; i++) {
            //                                if ((parseInt(this.innerText) - 1) == i) {
            //                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

            //                                }
            //                                else if ((parseInt(this.innerText) - 1) < i) {
            //                                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
            //                                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

            //                                }
            //                                else {
            //                                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
            //                                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

            //                                }
            //                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
            //                            }
            //                        });
            //                    }
            //                }
            //            );
            //        }
            //        else {
            //            $(this).slideUp(deleteElement);
            //            var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

            //            for (let i = 0; i < repeaterItems; i++) {
            //                if ((parseInt(this.innerText) - 1) == i) {
            //                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

            //                }
            //                else if ((parseInt(this.innerText) - 1) < i) {
            //                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
            //                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

            //                }
            //                else {
            //                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
            //                    $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

            //                }
            //            }
            //        }
            //    }
            //});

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
            Processes = [];
            for (i in biProcess.Repeated) {
                debugger;
                var json = {};
                json["Id"] = biProcess.Repeated[i].BIProcessId || '0';
                json["Title"] = biProcess.Repeated[i].Title || '';

                Processes.push(json);
            }

            biProcess.BIProcesses = Processes;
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
                var processId =  biProcess.id;
                if (processId && (biProcess.UpstreamDependenciesJson || biProcess.DownstreamDependenciesJson || biProcess.ExternalDependenciesJson)) {
                    _biProcessesService.updateProcessDependencies({
                        processId: processId,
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

        function LoadUpstreamDependenciesFromJSON(jsonData) {
            if (!jsonData) return;

            try {
                var dependencies = JSON.parse(jsonData);
                console.log('Loading upstream dependencies in edit mode:', dependencies);

                if (dependencies && dependencies.length > 0) {
                    // Extract unique department IDs and process IDs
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

                    // Select departments in dropdown
                    $('#UpstreamDepartments').val(departmentIds).trigger('change');

                    // Wait for processes to load, then select them and populate matrix
                    setTimeout(function () {
                        $('#UpstreamProcesses').val(processIds).trigger('change');

                        // Wait for matrix table to be populated, then set dependency levels
                        setTimeout(function () {
                            SetUpstreamDependencyLevels(dependencies);
                        }, 500);
                    }, 1000);
                }

            } catch (e) {
                console.error('Error loading upstream dependencies:', e);
            }
        }

        function LoadDownstreamDependenciesFromJSON(jsonData) {
            if (!jsonData) return;

            try {
                var dependencies = JSON.parse(jsonData);
                console.log('Loading downstream dependencies in edit mode:', dependencies);

                if (dependencies && dependencies.length > 0) {
                    // Extract unique department IDs and process IDs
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

                    // Select departments in dropdown
                    $('#DownstreamDepartments').val(departmentIds).trigger('change');

                    // Wait for processes to load, then select them and populate matrix
                    setTimeout(function () {
                        $('#DownstreamProcesses').val(processIds).trigger('change');

                        // Wait for matrix table to be populated, then set dependency levels
                        setTimeout(function () {
                            SetDownstreamDependencyLevels(dependencies);
                        }, 500);
                    }, 1000);
                }

            } catch (e) {
                console.error('Error loading downstream dependencies:', e);
            }
        }

        function LoadExternalDependenciesFromJSON(jsonData) {
            if (!jsonData) return;

            try {
                var dependencies = JSON.parse(jsonData);
                console.log('Loading external dependencies in edit mode:', dependencies);

                if (dependencies && dependencies.length > 0) {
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

                    // Select vendors in dropdown
                    $('#Vendors').val(vendorIds).trigger('change');

                    // Wait for services to load with optgroups, then select them and populate matrix
                    setTimeout(function () {
                        $('#Services').val(serviceNames).trigger('change');

                        // Wait for matrix table to be populated, then set dependency levels
                        setTimeout(function () {
                            SetExternalDependencyLevels(dependencies);
                        }, 500);
                    }, 1500);
                }

            } catch (e) {
                console.error('Error loading external dependencies:', e);
            }
        }

        function SetUpstreamDependencyLevels(dependencies) {
            console.log('Setting upstream dependency levels:', dependencies);
            
            $.each(dependencies, function (index, dep) {
                var processId = dep.ProcessId || dep.processId;
                var level = dep.DependencyLevel || dep.dependencyLevel || 2;
                
                // Find the slider for this process and set its level
                var slider = $('#upstreamTableBody').find('.upstream-slider[data-process-id="' + processId + '"]');
                if (slider.length > 0) {
                    slider.val(level).trigger('input');
                }
            });
        }

        function SetDownstreamDependencyLevels(dependencies) {
            console.log('Setting downstream dependency levels:', dependencies);
            
            $.each(dependencies, function (index, dep) {
                var processId = dep.ProcessId || dep.processId;
                var level = dep.DependencyLevel || dep.dependencyLevel || 2;
                
                // Find the slider for this process and set its level
                var slider = $('#downstreamTableBody').find('.downstream-slider[data-process-id="' + processId + '"]');
                if (slider.length > 0) {
                    slider.val(level).trigger('input');
                }
            });
        }

        function SetExternalDependencyLevels(dependencies) {
            console.log('Setting external dependency levels:', dependencies);
            console.log('Total external table rows:', $('#externalTableBody tr').length);
            console.log('Total external sliders found:', $('#externalTableBody .external-dependency-slider').length);
            debugger
            $.each(dependencies, function (index, dep) {
                debugger;
                var vendorId = dep.VendorId || dep.vendorId;
                var serviceName = dep.ServiceName || dep.serviceName;
                var level = dep.DependencyLevel || dep.dependencyLevel || 2;
                
                console.log('Looking for slider with vendorId:', vendorId, 'serviceName:', serviceName, 'level:', level);
                
                // Try multiple selector approaches
                var slider = $('#externalTableBody').find('.external-dependency-slider[data-vendor-id="' + vendorId + '"][data-service-name="' + serviceName + '"]');
                
                if (slider.length === 0) {
                    // Try without quotes on data attributes
                    slider = $('#externalTableBody').find('.external-dependency-slider').filter(function() {
                        return $(this).data('vendor-id') == vendorId && $(this).data('service-name') == serviceName;
                    });
                }
                
                if (slider.length === 0) {
                    // Try case-insensitive service name match
                    slider = $('#externalTableBody').find('.external-dependency-slider').filter(function() {
                        var sliderVendorId = $(this).data('vendor-id');
                        var sliderServiceName = $(this).data('service-name');
                        return sliderVendorId == vendorId && 
                               sliderServiceName && serviceName && 
                               sliderServiceName.toLowerCase() === serviceName.toLowerCase();
                    });
                }
                
                console.log('Found sliders:', slider.length);
                
                if (slider.length > 0) {
                    console.log('Setting slider level to:', level);
                    slider.val(level).trigger('input');
                    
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
                    // Log all available sliders for debugging
                    $('#externalTableBody .external-dependency-slider').each(function() {
                        console.log('Available slider - vendorId:', $(this).data('vendor-id'), 'serviceName:', $(this).data('service-name'));
                    });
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
        window.LoadBIProcessUpstreamDependenciesFromJSON = LoadUpstreamDependenciesFromJSON;
        window.LoadBIProcessDownstreamDependenciesFromJSON = LoadDownstreamDependenciesFromJSON;
        window.LoadBIProcessExternalDependenciesFromJSON = LoadExternalDependenciesFromJSON;

        // Expose functions globally
        window.GetBIProcessDependencies = GetAllDependencyFormats;
        window.GetBIProcessDependenciesJson = GetDependenciesJsonFormat;
        window.CollectBIProcessDependencyData = CollectDependencyData;
        
    };
})(jQuery);