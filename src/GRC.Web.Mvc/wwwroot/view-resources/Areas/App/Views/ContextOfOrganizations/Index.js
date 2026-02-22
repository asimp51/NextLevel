(function () {
    $(function () {

        GetDepartments($('#organizationUnitId').val())
        GetCompanyInfo($('#organizationUnitId').val())
        LoadOrganizationalChart($('#organizationUnitId').val())

        var _$contextOfOrganizationsTable = $('#ContextOfOrganizationsTable');
        var _contextOfOrganizationsService = abp.services.app.contextOfOrganizations;

    //    var _$biProcessInformationForm = null;
    //    var _$organizationUnitForm = null;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ContextOfOrganizations.Create'),
            edit: abp.auth.hasPermission('Pages.ContextOfOrganizations.Edit'),
            'delete': abp.auth.hasPermission('Pages.ContextOfOrganizations.Delete')
        };



        var _viewContextOfOrganizationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ContextOfOrganizations/ViewcontextOfOrganizationModal',
            modalClass: 'ViewContextOfOrganizationModal'
        });

        var _createOrEditHModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/BIProcesses/AddOrEdit',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIProcesses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBIProcessModal'
        });
        $(document).on("click", ".addhazard", function () {
            var id = $(this).data("id");
            var activity = $(this).data("title");

            _createOrEditHModal.open({ id: id, Activityname: activity });

        });

        $('#organizationUnitId').on('change', function (e) {
                       var id = this.value;

            GetDepartments(id);
            GetCompanyInfo(id);
            LoadOrganizationalChart(id);

        });
        function GetDepartments(id) {
         

            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/ContextOfOrganizations/GetDepartments',
                dataType: "html",
                data: { Id: id },
                async: false,
                success: function (data) {
                    debugger
                    abp.ui.clearBusy();
                    $("#Departments").html("");
                    $("#Departments").html(data);

                    GetContext($('div#myTab  a.active').attr('id'), $('div#myTab  a.active').data('title'))


                },
                error: function (data) {

                },
            });
        }

        function GetCompanyInfo(id) {
            debugger;
            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/ContextOfOrganizations/GetCompanyInfo',
                dataType: "html",
                data: { Id: id },
                async: false,
                success: function (data) {
                    debugger
                    abp.ui.clearBusy();
                    $("#CompanyInfo").html("");
                    $("#CompanyInfo").html(data);
                    var text = $("#organizationUnitId option:selected").text();
                    $("#OUName").val(text);
                    
                    // Load organizational chart after company info is loaded
                    LoadOrganizationalChart(id);

                 

                    $('#kt_repeater_12').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                         
                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            $(this).slideUp(deleteElement);

                          
                        }
                    });

                    $('#kt_repeater_13').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {

                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            $(this).slideUp(deleteElement);


                        }
                    });
                },
                error: function (data) {

                },
            });
        }
        $(document).on("click", "#report", function (e) {
            const company = $("#organizationUnitId").val();
            window.open("ContextOfOrganizations/Report/" + company, "_blank");
        });

        // ContextOfOrganizations AI Overlay Helper
        if (typeof CoaAI === 'undefined') {
            var CoaAI = (function () {
                var _tipInterval = null;
                var _progressInterval = null;
                var _chunkCount = 0;
                var _currentStep = 1;
                var _overlayCreated = false;

                function _ensureOverlay() {
                    if (_overlayCreated) return;
                    var overlayHtml = '<div id="CoaAIOverlay" style="display:none;position:fixed;top:0;left:0;right:0;bottom:0;background:rgba(255,255,255,0.95);z-index:10500;align-items:center;justify-content:center;">' +
                        '<div style="text-align:center;padding:40px;max-width:420px;">' +
                        '<div style="position:relative;width:120px;height:120px;margin:0 auto 30px;">' +
                        '<div style="position:absolute;top:50%;left:50%;transform:translate(-50%,-50%);width:80px;height:80px;background:linear-gradient(135deg,#667eea 0%,#764ba2 100%);border-radius:50%;display:flex;align-items:center;justify-content:center;z-index:2;box-shadow:0 10px 40px rgba(102,126,234,0.4);">' +
                        '<i class="fas fa-brain" style="font-size:36px;color:white;"></i>' +
                        '</div></div>' +
                        '<h5 id="CoaAITitle" style="color:#333;font-weight:600;">' + app.localize('ZakiIsThinking') + '</h5>' +
                        '<p id="CoaAIStatus" class="text-muted mb-3" style="font-size:14px;">' + app.localize('AIGeneratingAnalysis') + '</p>' +
                        '<div style="margin-top:20px;"><div style="height:4px;background:#e9ecef;border-radius:4px;overflow:hidden;margin-bottom:20px;">' +
                        '<div id="CoaAIProgressFill" style="height:100%;background:linear-gradient(90deg,#667eea 0%,#764ba2 100%);border-radius:4px;width:0%;transition:width 0.5s ease;"></div>' +
                        '</div></div>' +
                        '<div style="padding:15px;background:#f8f9fa;border-radius:8px;margin-top:15px;">' +
                        '<small class="text-muted"><i class="fas fa-lightbulb text-warning mr-1"></i> <span id="CoaAITipText">' + app.localize('AITipContextAnalysis') + '</span></small>' +
                        '</div></div></div>';
                    $('body').append(overlayHtml);
                    _overlayCreated = true;
                }

                var _tips = [app.localize('AITipContextAnalysis'), app.localize('AITipAnalyzing'), app.localize('AIStreamingResponse')];

                function _cycleTips() {
                    var idx = 0;
                    _tipInterval = setInterval(function () {
                        idx = (idx + 1) % _tips.length;
                        $('#CoaAITipText').text(_tips[idx]);
                    }, 3500);
                }

                function _autoProgress() {
                    _progressInterval = setInterval(function () {
                        if (_currentStep < 3) {
                            _currentStep++;
                            var pct = Math.min(((_currentStep - 1) / 4) * 100 + 10, 95);
                            $('#CoaAIProgressFill').css('width', pct + '%');
                        } else {
                            clearInterval(_progressInterval);
                        }
                    }, 3000);
                }

                return {
                    show: function (title, statusText) {
                        _ensureOverlay();
                        _chunkCount = 0;
                        _currentStep = 1;
                        $('#CoaAITitle').text(title || app.localize('ZakiIsThinking'));
                        $('#CoaAIStatus').text(statusText || app.localize('AIGeneratingAnalysis'));
                        $('#CoaAIProgressFill').css('width', '10%');
                        $('#CoaAIOverlay').css('display', 'flex').hide().fadeIn(300);
                        _cycleTips();
                        _autoProgress();
                    },
                    hide: function () {
                        _currentStep = 4;
                        $('#CoaAIProgressFill').css('width', '100%');
                        clearInterval(_tipInterval);
                        clearInterval(_progressInterval);
                        setTimeout(function () {
                            $('#CoaAIOverlay').fadeOut(300);
                        }, 500);
                    },
                    onChunk: function (text) {
                        _chunkCount++;
                        if (_chunkCount === 1) {
                            _currentStep = 2;
                            $('#CoaAIStatus').text(app.localize('AIStreamingResponse'));
                        }
                        if (_chunkCount === 5) _currentStep = 3;
                        var pct = Math.min(20 + (_chunkCount * 2), 90);
                        $('#CoaAIProgressFill').css('width', pct + '%');
                    }
                };
            })();
        }

        $(document).on("click", ".AIbutton10", function (e) {
            e.preventDefault();

            const company = $("#organizationUnitId option:selected").text();
            const country = $("#CountryId option:selected").text();
            const scope = $("#Scope").val();
            if (scope != "") {
                if (typeof CoaAI !== 'undefined') { CoaAI.show(app.localize('ZakiIsThinking'), app.localize('AIGeneratingAnalysis')); } else { abp.ui.setBusy(); }
                const source = new EventSource(abp.appPath + `App/ContextOfOrganizations/GetResult?Company=${company}&Scope=${scope}&Country=${country}`);

                source.onmessage = function (event) {
                    if (event.data === "stop") {
                        if (typeof CoaAI !== 'undefined') { CoaAI.hide(); } else { abp.ui.clearBusy(); }
                        source.close();
                        return;
                    }

                    if (typeof CoaAI !== 'undefined') { CoaAI.onChunk(event.data); }

                    // Update DOM incrementally
                    $("#tableContainerHidden").text($("#tableContainerHidden").text() + event.data);

                    if (event.data.includes("</table>")) {
                        processCompleteTable();
                    }
                };

                source.onerror = function (error) {
                    console.error("Stream error occurred: ", error);
                    if (typeof CoaAI !== 'undefined') { CoaAI.hide(); } else { abp.ui.clearBusy(); }
                    source.close();
                };
            }
        });

        function processCompleteTable() {
            debugger;
            // Get the encoded HTML from hidden container
            var encodedHtml = $('#tableContainerHidden').html();

            // Decode HTML entities
            var decodedHtml = $('<div>').html(encodedHtml).text();

            // Clean up the content - remove markdown code blocks and text
            var tableContent = decodedHtml.replace(/```html/g, '')
                .replace(/```/g, '')
                .replace(/^[^<]*/, ''); // Remove any text before first <

            // Create a temporary container for parsing
            var $tempContainer = $('<div>').html(tableContent);

            // Find the first (outer) table - this has your custom header with images
            var $firstTable = $tempContainer.find('table').first();
            var $firstTableRows = $firstTable.find('tbody tr');

            // Remove the first <tr> element
            $firstTable.find('tbody tr').first().remove();

            // Append the remaining rows to the #tableContainer
            $('#tableContainer tbody').append($firstTableRows);

            // Extract the second table from the first table's tbody content
         //   var secondTableHtml = $tempContainer.find('table').eq(1);
         //   var $secondTable = $tempContainer.find('table').eq(1);

            //if ($secondTable.length) {
            //    // Get all rows from second table's tbody
            //    var $secondTableRows = $secondTable.find('tbody tr');

            //    // Clear the first table's tbody (removing the nested table)
            //    $firstTable.find('tbody').empty();

            //    // Append rows to first table's tbody
            //    $firstTable.find('tbody').append($secondTableRows);

            //    // Update the target container with the merged table
            //    $('#tableContainer').empty().append($firstTable.clone());
            //} else {
            //    console.error("No valid second table found in the content");
            //    // Fallback to original behavior if no nested table found
            //    var tables = $(tableContent).filter('table');
            //    if (tables.length > 0) {
            //        $('#tableContainer').empty().append(tables.first().clone());
            //    }
            //}
            $('#tableContainer table tbody')
                .attr('contenteditable', 'true')
                .css('min-height', '100px');

            // Optional: Add cell styling
            $('#tableContainer table td').css({
                'padding': '8px',
                'border': '1px solid #eee',
                'background-color': '#fff'
            });
            $('#tableContainer').on('click', '.fal.fa-trash', function (event) {
                event.preventDefault(); // Prevent default link behavior

                // Remove the row containing the clicked delete icon
                $(this).closest('tr').remove();
            });


            // Clean up
            $tempContainer.remove();
        }

        // Add click event to "Add New Row" button
        $('#addRowButton').on('click', function (event) {
            event.preventDefault(); // Prevent default link behavior
            // Find the number of existing rows to generate the next row number
            var rowCount = $('#tableContainer tbody tr').length + 1;

            // Create a new row with editable content
            var newRow = `
        <tr>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);">${rowCount}</td>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);">New Name</td>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);">New Description</td>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);">New Impact</td>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);">New Opportunities</td>
            <td style="padding: 8px; border: 1px solid rgb(238, 238, 238); background-color: rgb(255, 255, 255);"><a class="fal fa-trash" href="#"></a></td>
        </tr>
    `;

            // Append the new row to the table body
            $('#tableContainer tbody').append(newRow);
            //}
            $('#tableContainer table tbody')
                .attr('contenteditable', 'true')
                .css('min-height', '100px');
        });

        // Add click event to delete icons
        $('#tableContainer').on('click', '.fal.fa-trash', function (event) {
            event.preventDefault(); // Prevent default link behavior

            // Remove the row containing the clicked delete icon
            $(this).closest('tr').remove();
        });

        // Organizational Chart Functions
        var currentOrgChart = null;
        var currentChartData = [];
        var selectedUserIds = [];

        function LoadOrganizationalChart(organizationUnitId) {
            if (!organizationUnitId) return;

            // Show loading
            $('#orgChartLoading').show();
            $('#orgChartEmpty').hide();
            $('#orgTreeChart').empty();
            $('#orgChartControls').hide();

            // Check if organizational chart data exists in database
            $.ajax({
                type: "GET",
                url: abp.appPath + 'App/ContextOfOrganizations/LoadOrgChartData',
                data: { organizationUnitId: organizationUnitId },
                success: function (response) {
                    $('#orgChartLoading').hide();
                    
                    if (response.success && response.hasData && response.data) {
                        try {
                            // Parse existing chart data
                            currentChartData = JSON.parse(response.data);
                            selectedUserIds = extractUserIdsFromChart(currentChartData);
                            
                            // Show controls and render chart
                            $('#orgChartControls').show();
                            $('#orgChartEmpty').hide();
                            RenderOrgChart(currentChartData);
                        } catch (e) {
                            console.error('Error parsing chart data:', e);
                            showEmptyChart();
                        }
                    } else {
                        showEmptyChart();
                    }
                },
                error: function (xhr, status, error) {
                    $('#orgChartLoading').hide();
                    showEmptyChart();
                    console.error('Error loading organizational chart:', error);
                }
            });
        }

        function showEmptyChart() {
            $('#orgChartEmpty').show();
            $('#orgChartControls').hide();
            currentChartData = [];
            selectedUserIds = [];
        }

        function extractUserIdsFromChart(chartData) {
            var userIds = [];
            if (Array.isArray(chartData)) {
                chartData.forEach(function(node) {
                    if (node.userId) userIds.push(node.userId);
                    if (node.children) {
                        userIds = userIds.concat(extractUserIdsFromChart(node.children));
                    }
                });
            } else if (chartData && chartData.userId) {
                userIds.push(chartData.userId);
                if (chartData.children) {
                    userIds = userIds.concat(extractUserIdsFromChart(chartData.children));
                }
            }
            return userIds;
        }

        function RenderOrgChart(chartData) {
            try {
                // Clear previous chart
                $('#orgTreeChart').empty();

                if (!chartData || chartData.length === 0) {
                    $('#orgTreeChart').html('<div class="text-center p-4"><p class="text-muted">No organizational chart data available</p></div>');
                    return;
                }

                // Initialize Highcharts Organization Chart
                if (typeof Highcharts !== 'undefined') {
                    // Flatten hierarchical data to Highcharts org chart format
                    var flatNodes = [];
                    var connections = [];

                    function flattenOrgTree(nodes, parentId) {
                        var nodeList = Array.isArray(nodes) ? nodes : [nodes];
                        nodeList.forEach(function(node) {
                            var nodeId = 'org_' + (node.userId || node.id || Math.random().toString(36).substr(2, 9));
                            flatNodes.push({
                                id: nodeId,
                                name: node.name || node.title || 'Unnamed',
                                title: node.jobTitle || node.department || '',
                                color: '#3498db'
                            });
                            if (parentId) {
                                connections.push([parentId, nodeId]);
                            }
                            if (node.children && node.children.length > 0) {
                                flattenOrgTree(node.children, nodeId);
                            }
                        });
                    }

                    flattenOrgTree(chartData, null);

                    currentOrgChart = Highcharts.chart('orgTreeChart', {
                        chart: { type: 'organization', inverted: true, height: Math.max(300, flatNodes.length * 60) },
                        title: { text: '' },
                        credits: { enabled: false },
                        series: [{
                            type: 'organization',
                            name: 'Organization',
                            keys: ['from', 'to'],
                            data: connections,
                            nodes: flatNodes.map(function(n) {
                                return {
                                    id: n.id,
                                    name: n.name,
                                    title: n.title,
                                    color: n.color
                                };
                            }),
                            colorByPoint: false,
                            nodeWidth: 150,
                            borderColor: '#ddd',
                            borderRadius: 8
                        }],
                        tooltip: {
                            outside: true,
                            formatter: function() {
                                return '<b>' + this.point.name + '</b>' + (this.point.title ? '<br>' + this.point.title : '');
                            }
                        }
                    });
                } else {
                    console.error('Highcharts library not loaded');
                    $('#orgTreeChart').html('<div class="alert alert-warning">Highcharts library not loaded. Please refresh the page.</div>');
                }
            } catch (error) {
                console.error('Error rendering organizational chart:', error);
                $('#orgTreeChart').html('<div class="alert alert-danger">Error rendering chart: ' + error.message + '</div>');
            }
        }

        // Chart control handlers
        $(document).on('click', '#createOrgChart', function() {
            var organizationUnitId = $('#organizationUnitId').val();
            if (!organizationUnitId) {
                abp.notify.warn('Please select a company first');
                return;
            }
            
            openAddNodeModal(null, true); // null parent means root node, true indicates first node
        });

        $(document).on('click', '#addRootNode', function() {
            var organizationUnitId = $('#organizationUnitId').val();
            if (!organizationUnitId) {
                abp.notify.warn('Please select a company first');
                return;
            }
            
            openAddNodeModal(null, false); // Add another root node
        });

        $(document).on('click', '#saveOrgChart', function() {
            saveOrganizationalChart();
        });

        $(document).on('click', '#resetChart', function() {
            var organizationUnitId = $('#organizationUnitId').val();
            if (organizationUnitId) {
                LoadOrganizationalChart(organizationUnitId);
            }
        });

        // Modal functions
        function openAddNodeModal(parentNodeId = null, isFirstNode = false) {
            var organizationUnitId = $('#organizationUnitId').val();
            
            // Create modal HTML
            var modalHtml = `
                <div class="modal fade" id="addNodeModal" tabindex="-1" role="dialog">
                    <div class="modal-dialog" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h4 class="modal-title">
                                    ${isFirstNode ? 'Create Organizational Chart' : 'Add Node to Chart'}
                                </h4>
                                <button type="button" class="close" data-dismiss="modal">
                                    <span>&times;</span>
                                </button>
                            </div>
                            <div class="modal-body">
                                <div class="form-group">
                                    <label class="form-label required">Select User</label>
                                    <select class="form-control" id="nodeUserId" name="nodeUserId" required>
                                        <option value="">Loading users...</option>
                                    </select>
                                </div>
                                <div class="form-group">
                                    <label class="form-label">Position Title</label>
                                    <input type="text" class="form-control" id="nodeTitle" name="nodeTitle" placeholder="e.g., CEO, Manager, etc." />
                                </div>
                                <div class="form-group">
                                    <label class="form-label">Description</label>
                                    <textarea class="form-control" id="nodeDescription" name="nodeDescription" rows="2"></textarea>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-secondary" data-dismiss="modal">Cancel</button>
                                <button type="button" class="btn btn-primary" id="saveNodeBtn">Add Node</button>
                            </div>
                        </div>
                    </div>
                </div>
            `;
            
            // Remove existing modal if any
            $('#addNodeModal').remove();
            
            // Add modal to body
            $('body').append(modalHtml);
            
            // Load available users
            loadAvailableUsers(organizationUnitId);
            
            // Show modal
            $('#addNodeModal').modal('show');
            
            // Handle save button click
            $('#saveNodeBtn').off('click').on('click', function() {
                addNodeToChart(parentNodeId, isFirstNode);
            });
            
            // Auto-fill title when user is selected
            $('#nodeUserId').off('change').on('change', function() {
                var selectedOption = $(this).find('option:selected');
                var designation = selectedOption.data('designation');
                if (designation && designation !== 'No Designation') {
                    $('#nodeTitle').val(designation);
                }
            });
        }

        function loadAvailableUsers(organizationUnitId) {
            var excludeIds = selectedUserIds.join(',');
            
            console.log('Loading users for organizationUnitId:', organizationUnitId);
            console.log('Excluded user IDs:', excludeIds);
            
            $.ajax({
                type: "GET",
                url: abp.appPath + 'App/ContextOfOrganizations/GetAvailableUsersForOrgChart',
                data: { 
                    organizationUnitId: organizationUnitId,
                    excludeUserIds: excludeIds
                },
                success: function (users) {
                    console.log('Users received:', users);
                    
                    var dropdown = $('#nodeUserId');
                    dropdown.empty();
                    dropdown.append('<option value="">Select a user...</option>');
                    
                    if (users && users.length > 0) {
                        users.forEach(function(user) {
                            dropdown.append(`<option value="${user.Id}" data-designation="${user.DesignationName}" data-fullname="${user.FullName}" data-email="${user.EmailAddress}">${user.DisplayName}</option>`);
                        });
                        console.log('Added', users.length, 'users to dropdown');
                    } else {
                        dropdown.append('<option value="">No available users</option>');
                        console.log('No users available');
                    }
                },
                error: function(xhr, status, error) {
                    console.error('Error loading users:', error);
                    console.error('Response:', xhr.responseText);
                    $('#nodeUserId').html('<option value="">Error loading users</option>');
                }
            });
        }

        function addNodeToChart(parentNodeId, isFirstNode) {
            var userId = $('#nodeUserId').val();
            var title = $('#nodeTitle').val();
            var description = $('#nodeDescription').val();
            
            if (!userId) {
                abp.notify.warn('Please select a user');
                return;
            }
            
            // Get user data
            var selectedOption = $('#nodeUserId option:selected');
            var userData = {
                userId: parseInt(userId),
                name: selectedOption.data('fullname'),
                title: title || selectedOption.data('designation'),
                email: selectedOption.data('email'),
                description: description,
                children: []
            };
            
            // Add to chart data
            if (isFirstNode || currentChartData.length === 0) {
                // First node or root node
                currentChartData.push(userData);
            } else if (parentNodeId) {
                // Add as child to specific parent
                addToParent(currentChartData, parentNodeId, userData);
            } else {
                // Add as another root node
                currentChartData.push(userData);
            }
            
            // Update selected users list
            selectedUserIds.push(parseInt(userId));
            
            // Close modal
            $('#addNodeModal').modal('hide');
            
            // Re-render chart
            RenderOrgChart(currentChartData);
            
            // Show controls
            $('#orgChartControls').show();
            $('#orgChartEmpty').hide();
            
            abp.notify.success('Node added successfully');
        }

        function addToParent(nodes, parentNodeId, newNode) {
            for (var i = 0; i < nodes.length; i++) {
                if (nodes[i].userId === parentNodeId) {
                    if (!nodes[i].children) {
                        nodes[i].children = [];
                    }
                    nodes[i].children.push(newNode);
                    return true;
                } else if (nodes[i].children) {
                    if (addToParent(nodes[i].children, parentNodeId, newNode)) {
                        return true;
                    }
                }
            }
            return false;
        }

        function saveOrganizationalChart() {
            var organizationUnitId = $('#organizationUnitId').val();
            if (!organizationUnitId) {
                abp.notify.warn('Please select a company first');
                return;
            }
            
            if (!currentChartData || currentChartData.length === 0) {
                abp.notify.warn('No chart data to save');
                return;
            }
            
            abp.ui.setBusy($('#orgChartContainer'));
            
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/ContextOfOrganizations/SaveOrgChartData',
                data: {
                    organizationUnitId: organizationUnitId,
                    chartData: JSON.stringify(currentChartData)
                },
                success: function (response) {
                    abp.ui.clearBusy($('#orgChartContainer'));
                    if (response.success) {
                        abp.notify.success('Organizational chart saved successfully');
                    } else {
                        abp.notify.error(response.message || 'Error saving chart');
                    }
                },
                error: function () {
                    abp.ui.clearBusy($('#orgChartContainer'));
                    abp.notify.error('Error saving organizational chart');
                }
            });
        }

        // Load initial chart when page loads
        $(document).ready(function() {
            var initialOrgUnitId = $('#organizationUnitId').val();
            if (initialOrgUnitId) {
                LoadOrganizationalChart(initialOrgUnitId);
            }
        });
        function GetContext(target, title) {
            debugger;
         //   var previousTabId = $(e.relatedTarget).attr('id');
            $('#saveDiv1').data('id', target); //setter
            $('#saveDiv1').data('title', title); //setter
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/ContextOfOrganizations/ContextBook',
                dataType: "html",
                data: { id: target },
                async: false,
                success: function (data) {
                    //debugger
                    abp.ui.clearBusy();
                //    $("#v-pills-home" + previousTabId).html("");

                    $("#v-pills-home" + target).html("");
                    $("#v-pills-home" + target).html(data);

                    // _$biProcessInformationForm = $('form[name=BIProcessInformationsForm]');
                    //_$biProcessInformationForm.validate();

                    $('#kt_repeater_2').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                            debugger;
                            $(this).find("div[id='ion'").hide();

                            var repeaterItems = $('span[id="incrementH"]').length;
                            $(this).find("span[id='incrementH'").text(repeaterItems);
                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            var params = [this];
                            debugger
                            var id = "";
                            if ($(this).find("input").length != 0) {
                                id = $(this).find("input").val();
                            }
                            if (id != "") {
                                abp.message.confirm(
                                    '',
                                    app.localize('AreYouSure'),
                                    function (isConfirmed) {
                                        if (isConfirmed) {
                                            _biProcessesService.delete({
                                                id: id
                                            }).done(function () {
                                                $(this).slideUp(deleteElement);
                                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });

                                                var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                                for (let i = 0; i < repeaterItems; i++) {
                                                    if ((parseInt(this.innerText) - 1) == i) {
                                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else if ((parseInt(this.innerText) - 1) < i) {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                                    }
                                                    else {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                                    }
                                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                }
                                            });
                                        }
                                    }
                                );
                            }
                            else {
                                $(this).slideUp(deleteElement);
                                var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                for (let i = 0; i < repeaterItems; i++) {
                                    if ((parseInt(this.innerText) - 1) == i) {
                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else if ((parseInt(this.innerText) - 1) < i) {
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                    }
                                    else {
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                    }
                                }
                            }
                        }
                    });

                  
                    // record= data;
                    //$("#flipbook").turn({
                    //    width: 400,
                    //    height: 300,
                    //    autoCenter: true
                    //});

                },
                error: function (data) {

                },
            });
        }



        $(document).on('shown.bs.tab', 'a[data-toggle="pill"]', function (e) {
            var previousTabId = $(e.relatedTarget).attr('id');
            var target = $(e.target).attr("id");// activated tab
            var title = $(e.target).data("title"); // activated tab
            $('#saveDiv1').data('id', target); //setter
            $('#saveDiv1').data('title', title); //setter

            debugger;

            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/ContextOfOrganizations/ContextBook',
                dataType: "html",
                data: { id: target },
                async: false,
                success: function (data) {
                    //debugger
                    abp.ui.clearBusy();

                    $("#v-pills-home" + previousTabId).html("");

                    $("#v-pills-home" + target).html("");
                    $("#v-pills-home" + target).html(data);


                    $('#kt_repeater_2').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                            debugger;
                            $(this).find("div[id='ion'").hide();

                            var repeaterItems = $('span[id="incrementH"]').length;
                            $(this).find("span[id='incrementH'").text(repeaterItems);
                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            var params = [this];
                            debugger
                            var id = "";
                            if ($(this).find("input").length != 0) {
                                id = $(this).find("input").val();
                            }
                            if (id != "") {
                                abp.message.confirm(
                                    '',
                                    app.localize('AreYouSure'),
                                    function (isConfirmed) {
                                        if (isConfirmed) {
                                            _biProcessesService.delete({
                                                id: id
                                            }).done(function () {
                                                $(this).slideUp(deleteElement);
                                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                abp.event.trigger('app.UpdateActivity', { id: $("#id").val() });

                                                var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                                for (let i = 0; i < repeaterItems; i++) {
                                                    if ((parseInt(this.innerText) - 1) == i) {
                                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else if ((parseInt(this.innerText) - 1) < i) {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                                    }
                                                    else {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                                    }
                                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                }
                                            });
                                        }
                                    }
                                );
                            }
                            else {
                                $(this).slideUp(deleteElement);
                                var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                for (let i = 0; i < repeaterItems; i++) {
                                    if ((parseInt(this.innerText) - 1) == i) {
                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else if ((parseInt(this.innerText) - 1) < i) {
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                    }
                                    else {
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                    }
                                }
                            }
                        }
                    });

                    // record= data;
                    //$("#flipbook").turn({
                    //    width: 400,
                    //    height: 300,
                    //    autoCenter: true
                    //});

                },
                error: function (data) {

                },
            });




        });



        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$contextOfOrganizationsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _contextOfOrganizationsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ContextOfOrganizationsTableFilter').val(),
                        questionFilter: $('#QuestionFilterId').val(),
                        answerFilter: $('#AnswerFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 0,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                action: function (data) {
                                    window.location = "/App/ContextOfOrganizations/ViewContextOfOrganization/" + data.record.contextOfOrganization.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/ContextOfOrganizations/CreateOrEdit/" + data.record.contextOfOrganization.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteContextOfOrganization(data.record.contextOfOrganization);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "contextOfOrganization.question",
                    name: "question"
                },
                {
                    targets: 2,
                    data: "contextOfOrganization.answer",
                    name: "answer"
                }
            ]
        });

        function getContextOfOrganizations() {
            dataTable.ajax.reload();
        }

        function deleteContextOfOrganization(contextOfOrganization) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _contextOfOrganizationsService.delete({
                            id: contextOfOrganization.id
                        }).done(function () {
                            getContextOfOrganizations(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });



        $('#ExportToExcelButton').click(function () {
            _contextOfOrganizationsService
                .getContextOfOrganizationsToExcel({
                    filter: $('#ContextOfOrganizationsTableFilter').val(),
                    questionFilter: $('#QuestionFilterId').val(),
                    answerFilter: $('#AnswerFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditContextOfOrganizationModalSaved', function () {
            getContextOfOrganizations();
        });

        $('#GetContextOfOrganizationsButton').click(function (e) {
            e.preventDefault();
            getContextOfOrganizations();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getContextOfOrganizations();
            }
        });
    });

})();


(function () {
    $(function () {
        var _contextOfOrganizationsService = abp.services.app.contextOfOrganizations;

        var _$contextOfOrganizationInformationForm = $('form[name=ContextOfOrganizationInformationsForm]');
        _$contextOfOrganizationInformationForm.validate();



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        //$('.repeater').repeater({
        //    initEmpty: false,



        //    show: function () {

        //        $(this).slideDown();
        //    },

        //    hide: function (deleteElement) {
        //        if (confirm('Are you sure you want to delete this element?')) {
        //            $(this).slideUp(deleteElement);
        //        }
        //    }
        //});

       
        function save(successCallback) {
            if (!_$contextOfOrganizationInformationForm.valid()) {
                return;
            }
            debugger;
            var contextOfOrganization = _$contextOfOrganizationInformationForm.serializeFormToObject();
            context = [];
            for (i in contextOfOrganization.Repeated) {
                var json = {};
                json["Id"] = contextOfOrganization.Repeated[i].Id || '';
                json["Question"] = contextOfOrganization.Repeated[i].question || '';
                json["Answer"] = contextOfOrganization.Repeated[i].answer || '';
                context.push(json);
            }

            abp.ui.setBusy();
            _contextOfOrganizationsService.createOrEdit(
                context
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditContextOfOrganizationModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$contextOfOrganizationInformationForm[0].reset();
        }

        //$('#saveBtn').click(function () {
        //    save(function () {
        //        window.location = "/App/ContextOfOrganizations";
        //    });
        //});

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });
    });
})();