(function () {
    'use strict';

    // Store original hierarchy data for filtering
    var originalHierarchyData = null;

    // Initialize when document is ready
    $(document).ready(function () {
        // Store original data
        originalHierarchyData = hierarchyData ? JSON.parse(JSON.stringify(hierarchyData)) : [];

        initObjectiveTypeFilter();
        initDepartmentChart();
        initLevelChart();
        initStatusChart();
        initHierarchyTree();
        initTableSearch();
        initEventHandlers();
    });

    // Initialize Objective Type Multi-Select Filter
    function initObjectiveTypeFilter() {
        $('#objectiveTypeFilter').multiselect({
            includeSelectAllOption: true,
            selectAllText: 'Select All',
            nonSelectedText: 'Select Objective Types',
            nSelectedText: ' types selected',
            allSelectedText: 'All Types',
            buttonClass: 'btn btn-sm btn-outline-secondary',
            buttonWidth: '220px',
            enableFiltering: false,
            enableCaseInsensitiveFiltering: false,
            onChange: function (option, checked, select) {
                filterHierarchyTree();
            },
            onSelectAll: function () {
                filterHierarchyTree();
            },
            onDeselectAll: function () {
                filterHierarchyTree();
            }
        });
    }

    // Filter hierarchy tree based on selected objective types
    function filterHierarchyTree() {
        var selectedTypes = $('#objectiveTypeFilter').val() || [];

        if (selectedTypes.length === 0) {
            // If nothing selected, show empty
            $('#hierarchyTree').html('<div class="text-center text-muted py-5"><i class="fas fa-filter fa-3x mb-3"></i><p>Please select at least one objective type</p></div>');
            return;
        }

        // Convert to integers for comparison
        selectedTypes = selectedTypes.map(function (t) { return parseInt(t); });

        // Filter the hierarchy data
        var filteredData = filterNodes(originalHierarchyData, selectedTypes);

        // Rebuild tree
        var $container = $('#hierarchyTree');
        if (filteredData.length === 0) {
            $container.html('<div class="text-center text-muted py-5"><i class="fas fa-search fa-3x mb-3"></i><p>No objectives match the selected filters</p></div>');
        } else {
            var html = buildTreeHtml(filteredData, 0, selectedTypes);
            $container.html('<div class="tree-wrapper">' + html + '</div>');
        }
    }

    // Recursive filter function for hierarchy nodes
    function filterNodes(nodes, selectedTypes) {
        if (!nodes || nodes.length === 0) return [];

        var result = [];
        for (var i = 0; i < nodes.length; i++) {
            var node = nodes[i];
            var nodeType = getNodeTypeNumber(node.type || node.levelName);

            // Check if this node type is selected
            var isNodeSelected = selectedTypes.indexOf(nodeType) >= 0;

            // Recursively filter children
            var filteredChildren = [];
            if (node.subStrategy && node.subStrategy.length > 0) {
                filteredChildren = filterNodes(node.subStrategy, selectedTypes);
            }

            // Include node if it's selected OR if it has filtered children (to maintain hierarchy)
            if (isNodeSelected || filteredChildren.length > 0) {
                var nodeCopy = Object.assign({}, node);
                nodeCopy.subStrategy = filteredChildren;
                nodeCopy._isFiltered = !isNodeSelected; // Mark if node is shown just for hierarchy
                result.push(nodeCopy);
            }
        }
        return result;
    }

    // Get numeric type from string
    function getNodeTypeNumber(type) {
        if (!type) return 3; // Default to objective
        type = (type + '').toLowerCase();
        if (type === '1' || type.indexOf('strategy') >= 0 || type.indexOf('vision') >= 0) return 1;
        if (type === '2' || type.indexOf('perspective') >= 0) return 2;
        if (type === '4' || type.indexOf('project') >= 0) return 4;
        if (type === '5' || type.indexOf('keyresult') >= 0 || type.indexOf('key result') >= 0 || type.indexOf('kr') >= 0) return 5;
        return 3; // Default: Strategic Objective
    }

    // Get metric symbol for Key Results
    function getMetricSymbol(resultType, customName) {
        if (!resultType) return '';
        switch (resultType) {
            case 1: return '%';
            case 2: return '$';
            case 3: return '€';
            case 4: return '£';
            case 5: return '¥';
            case 6: return 'USD';
            case 7: return 'EUR';
            case 8: return 'GBP';
            case 9: return 'dollars';
            case 10: return 'euros';
            case 11: return 'pounds';
            case 12: return 'answers';
            case 13: return 'articles';
            case 14: return 'clients';
            case 15: return 'items';
            case 16: return 'meetings';
            case 17: return 'NPS';
            case 18: return 'people';
            case 19: return 'persons';
            case 20: return 'posts';
            case 21: return 'projects';
            case 22: return 'signups';
            case 23: return 'trials';
            case 24: return 'visitors';
            case 25: return customName || '';
            default: return '';
        }
    }

    // Department Pie Chart
    function initDepartmentChart() {
        if (typeof departmentCounts === 'undefined' || !departmentCounts || departmentCounts.length === 0) {
            $('#chartDepartment').html('<div class="text-center text-muted py-5"><i class="fas fa-chart-pie fa-3x mb-3"></i><p>No department data available</p></div>');
            return;
        }

        var options = {
            series: departmentCounts,
            chart: {
                type: 'pie',
                height: 320,
                toolbar: {
                    show: true
                }
            },
            labels: departmentLabels,
            colors: ['#1e3c72', '#2a5298', '#28a745', '#17a2b8', '#ffc107', '#dc3545', '#6c757d', '#6610f2', '#e83e8c', '#20c997'],
            legend: {
                position: 'bottom',
                horizontalAlign: 'center'
            },
            responsive: [{
                breakpoint: 480,
                options: {
                    chart: {
                        width: 280
                    },
                    legend: {
                        position: 'bottom'
                    }
                }
            }],
            dataLabels: {
                enabled: true,
                formatter: function (val) {
                    return val.toFixed(1) + '%';
                }
            },
            tooltip: {
                y: {
                    formatter: function (val) {
                        return val + ' objectives';
                    }
                }
            }
        };

        var chart = new ApexCharts(document.querySelector("#chartDepartment"), options);
        chart.render();
    }

    // Level Donut Chart
    function initLevelChart() {
        if (typeof levelCounts === 'undefined' || !levelCounts || levelCounts.length === 0) {
            $('#chartLevel').html('<div class="text-center text-muted py-5"><i class="fas fa-chart-pie fa-3x mb-3"></i><p>No level data available</p></div>');
            return;
        }

        var options = {
            series: levelCounts,
            chart: {
                type: 'donut',
                height: 320,
                toolbar: {
                    show: true
                }
            },
            labels: levelLabels,
            colors: ['#1e3c72', '#28a745', '#17a2b8', '#ffc107', '#dc3545', '#6c757d'],
            legend: {
                position: 'bottom',
                horizontalAlign: 'center'
            },
            plotOptions: {
                pie: {
                    donut: {
                        size: '55%',
                        labels: {
                            show: true,
                            total: {
                                show: true,
                                label: 'Total',
                                formatter: function (w) {
                                    return w.globals.seriesTotals.reduce((a, b) => a + b, 0);
                                }
                            }
                        }
                    }
                }
            },
            responsive: [{
                breakpoint: 480,
                options: {
                    chart: {
                        width: 280
                    },
                    legend: {
                        position: 'bottom'
                    }
                }
            }],
            dataLabels: {
                enabled: true,
                formatter: function (val) {
                    return val.toFixed(1) + '%';
                }
            }
        };

        var chart = new ApexCharts(document.querySelector("#chartLevel"), options);
        chart.render();
    }

    // Status Horizontal Bar Chart
    function initStatusChart() {
        var completedCount = parseInt($('.text-success h3').text()) || 0;
        var onTrackCount = parseInt($('.text-info h3').text()) || 0;
        var atRiskCount = parseInt($('.text-warning h3').text()) || 0;
        var overdueCount = parseInt($('.text-danger h3').text()) || 0;
        var total = completedCount + onTrackCount + atRiskCount + overdueCount;

        if (total === 0) {
            $('#chartStatus').html('<div class="text-center text-muted py-3"><p>No status data available</p></div>');
            return;
        }

        var options = {
            series: [{
                data: [completedCount, onTrackCount, atRiskCount, overdueCount]
            }],
            chart: {
                type: 'bar',
                height: 180,
                toolbar: {
                    show: false
                }
            },
            plotOptions: {
                bar: {
                    horizontal: true,
                    borderRadius: 4,
                    distributed: true,
                    barHeight: '70%'
                }
            },
            colors: ['#28a745', '#17a2b8', '#ffc107', '#dc3545'],
            dataLabels: {
                enabled: true,
                formatter: function (val, opt) {
                    var percent = total > 0 ? ((val / total) * 100).toFixed(0) : 0;
                    return val + ' (' + percent + '%)';
                },
                style: {
                    fontSize: '12px',
                    colors: ['#fff']
                }
            },
            xaxis: {
                categories: ['Completed', 'On Track', 'At Risk', 'Overdue']
            },
            legend: {
                show: false
            },
            tooltip: {
                y: {
                    formatter: function (val) {
                        var percent = total > 0 ? ((val / total) * 100).toFixed(1) : 0;
                        return val + ' objectives (' + percent + '%)';
                    }
                }
            }
        };

        var chart = new ApexCharts(document.querySelector("#chartStatus"), options);
        chart.render();
    }

    // Hierarchy Tree
    function initHierarchyTree() {
        var $container = $('#hierarchyTree');

        if (typeof hierarchyData === 'undefined' || !hierarchyData || hierarchyData.length === 0) {
            $container.html('<div class="text-center text-muted py-5"><i class="fas fa-sitemap fa-3x mb-3"></i><p>No hierarchy data available</p></div>');
            return;
        }

        // Get selected types
        var selectedTypes = ($('#objectiveTypeFilter').val() || ['1', '2', '3', '4', '5']).map(function (t) { return parseInt(t); });

        // Build tree HTML
        var html = buildTreeHtml(hierarchyData, 0, selectedTypes);
        $container.html('<div class="tree-wrapper">' + html + '</div>');

        // Style tree with CSS
        addTreeStyles();
    }

    function buildTreeHtml(nodes, level, selectedTypes) {
        if (!nodes || nodes.length === 0) return '';

        selectedTypes = selectedTypes || [1, 2, 3, 4, 5];

        var html = '<ul class="tree-list level-' + level + '">';
        for (var i = 0; i < nodes.length; i++) {
            var node = nodes[i];
            var nodeType = getNodeTypeNumber(node.type || node.levelName);
            var nodeClass = getNodeClass(node.type || node.levelName);
            var progress = node.progress || 0;
            var progressColor = progress >= 100 ? '#28a745' : (progress > 50 ? '#17a2b8' : (progress > 0 ? '#ffc107' : '#6c757d'));

            // Apply opacity for nodes shown only for hierarchy context
            var opacityStyle = node._isFiltered ? 'opacity: 0.5;' : '';

            html += '<li class="tree-item" data-type="' + nodeType + '">';
            html += '<div class="tree-node ' + nodeClass + '" style="' + opacityStyle + '">';
            html += '<div class="tree-node-type"><span class="badge badge-' + getBadgeClass(nodeType) + ' badge-sm">' + getTypeName(nodeType) + '</span></div>';
            html += '<div class="tree-node-title">' + (node.description || node.title || 'Untitled') + '</div>';

            // Key Result specific display: Start → Target with metric
            if (nodeType === 5 && (node.startValue || node.targetValue)) {
                var startVal = node.startValue || '0';
                var targetVal = node.targetValue || '0';
                var metric = getMetricSymbol(node.resultType, node.resultTypeName);
                html += '<div class="tree-node-kr-values">';
                html += '<i class="fas fa-bullseye mr-1"></i>' + startVal + ' → ' + targetVal + ' ' + metric;
                html += '</div>';
            }

            html += '<div class="tree-node-progress">';
            html += '<div class="progress progress-mini mt-2">';
            html += '<div class="progress-bar" style="width: ' + progress + '%; background-color: ' + progressColor + ';"></div>';
            html += '</div>';
            html += '<small class="text-muted">' + progress + '%</small>';
            html += '</div>';
            if (node.responsibility) {
                html += '<div class="tree-node-owner mt-1"><small class="text-muted"><i class="fas fa-user mr-1"></i>' + node.responsibility + '</small></div>';
            }
            html += '</div>';

            // Recursive children
            if (node.subStrategy && node.subStrategy.length > 0) {
                html += buildTreeHtml(node.subStrategy, level + 1, selectedTypes);
            }
            html += '</li>';
        }
        html += '</ul>';
        return html;
    }

    function getNodeClass(type) {
        if (!type) return 'objective';
        type = (type + '').toLowerCase();
        if (type === '1' || type.indexOf('strategy') >= 0 || type.indexOf('vision') >= 0) return 'strategy';
        if (type === '2' || type.indexOf('perspective') >= 0) return 'perspective';
        if (type === '4' || type.indexOf('project') >= 0) return 'project';
        if (type === '5' || type.indexOf('keyresult') >= 0 || type.indexOf('key result') >= 0 || type.indexOf('kr') >= 0) return 'keyresult';
        return 'objective';
    }

    function getTypeName(typeNum) {
        switch (typeNum) {
            case 1: return 'Strategy';
            case 2: return 'Perspective';
            case 3: return 'Objective';
            case 4: return 'Project';
            case 5: return 'Key Result';
            default: return 'Objective';
        }
    }

    function getBadgeClass(typeNum) {
        switch (typeNum) {
            case 1: return 'primary';
            case 2: return 'success';
            case 3: return 'info';
            case 4: return 'warning';
            case 5: return 'purple';
            default: return 'secondary';
        }
    }

    function addTreeStyles() {
        if ($('#treeStyles').length > 0) return;

        var styles = `
            <style id="treeStyles">
                .tree-wrapper { padding: 20px; overflow-x: auto; }
                .tree-list { list-style: none; padding-left: 30px; margin: 0; }
                .tree-list.level-0 { padding-left: 0; display: flex; flex-wrap: wrap; justify-content: center; }
                .tree-item { position: relative; margin: 10px 5px; }
                .level-0 > .tree-item { margin: 10px 20px; }
                .tree-node {
                    background: white;
                    border: 2px solid #e9ecef;
                    border-radius: 8px;
                    padding: 15px 20px;
                    min-width: 200px;
                    max-width: 280px;
                    box-shadow: 0 2px 8px rgba(0,0,0,0.05);
                    transition: all 0.3s;
                }
                .tree-node:hover {
                    box-shadow: 0 4px 15px rgba(0,0,0,0.1);
                    transform: translateY(-2px);
                }
                .tree-node.strategy { border-left: 5px solid #1e3c72; background: linear-gradient(135deg, #fff 0%, #f8f9ff 100%); }
                .tree-node.perspective { border-left: 5px solid #28a745; background: linear-gradient(135deg, #fff 0%, #f8fff8 100%); }
                .tree-node.objective { border-left: 5px solid #17a2b8; background: linear-gradient(135deg, #fff 0%, #f8ffff 100%); }
                .tree-node.project { border-left: 5px solid #ffc107; background: linear-gradient(135deg, #fff 0%, #fffef8 100%); }
                .tree-node.keyresult { border-left: 5px solid #6f42c1; background: linear-gradient(135deg, #fff 0%, #f8f5ff 100%); }
                .badge-purple { background-color: #6f42c1; color: white; }
                .tree-node-kr-values { font-size: 0.8rem; color: #6c757d; margin-top: 5px; padding: 3px 8px; background: #f8f9fa; border-radius: 4px; }
                .tree-node-title { font-weight: 600; font-size: 0.9rem; color: #333; margin-bottom: 8px; }
                .tree-node-type { margin-bottom: 5px; }
                .tree-node-type .badge { font-size: 0.65rem; font-weight: 500; }
                .progress-mini { height: 6px; border-radius: 3px; background: #e9ecef; }

                /* Connecting lines */
                .tree-list:not(.level-0)::before {
                    content: '';
                    position: absolute;
                    left: 15px;
                    top: -10px;
                    height: calc(100% + 20px);
                    width: 2px;
                    background: #dee2e6;
                }
                .tree-item:not(:last-child)::after {
                    content: '';
                    position: absolute;
                    left: -15px;
                    top: 30px;
                    width: 15px;
                    height: 2px;
                    background: #dee2e6;
                }
            </style>
        `;
        $('head').append(styles);
    }

    // Table Search
    function initTableSearch() {
        $('#tableSearch').on('keyup', function () {
            var value = $(this).val().toLowerCase();
            $('#objectivesTable tbody tr').filter(function () {
                $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1);
            });
        });
    }

    // Event Handlers
    function initEventHandlers() {
        // Expand All
        $('#btnExpandAll').on('click', function () {
            $('.tree-list').show();
            $('.tree-item').removeClass('collapsed');
        });

        // Collapse All
        $('#btnCollapseAll').on('click', function () {
            $('.tree-list:not(.level-0)').hide();
            $('.tree-item').addClass('collapsed');
        });

        // Export button (simple print for now)
        $('#btnExport').on('click', function () {
            window.print();
        });

        // Tree node click to toggle children
        $(document).on('click', '.tree-node', function (e) {
            e.stopPropagation();
            var $item = $(this).closest('.tree-item');
            var $children = $item.children('.tree-list');
            if ($children.length > 0) {
                $children.slideToggle(200);
                $item.toggleClass('collapsed');
            }
        });
    }

})();
