/**
 * KPI Dependency Visualization using D3.js
 * Interactive graph showing KPI relationships and dependencies
 */

(function ($) {
    app.modals.KPIDependencyVisualizationModal = function () {
        var _modalManager;
        var _kpIsService = abp.services.app.kPIs;
        var _svg;
        var _simulation;
        var _nodes = [];
        var _links = [];

        this.init = function (modalManager) {
            _modalManager = modalManager;
            loadDependencyData();
        };

        // Load KPI dependency data
        function loadDependencyData() {
            abp.ui.setBusy('#dependencyGraphContainer');

            _kpIsService.getKPIDependencyGraph().done(function (result) {
                _nodes = result.nodes;
                _links = result.links;
                renderGraph();
                abp.ui.clearBusy('#dependencyGraphContainer');
            }).fail(function (error) {
                abp.ui.clearBusy('#dependencyGraphContainer');
                abp.message.error('Failed to load dependency graph: ' + error.message);
            });
        }

        // Render D3.js force-directed graph
        function renderGraph() {
            var container = d3.select('#dependencyGraphContainer');
            container.selectAll('*').remove(); // Clear previous

            var width = $('#dependencyGraphContainer').width();
            var height = 600;

            _svg = container
                .append('svg')
                .attr('width', width)
                .attr('height', height)
                .call(d3.zoom().on('zoom', function (event) {
                    g.attr('transform', event.transform);
                }));

            var g = _svg.append('g');

            // Define arrow markers for links
            _svg.append('defs').append('marker')
                .attr('id', 'arrowhead')
                .attr('viewBox', '-0 -5 10 10')
                .attr('refX', 25)
                .attr('refY', 0)
                .attr('orient', 'auto')
                .attr('markerWidth', 8)
                .attr('markerHeight', 8)
                .attr('xoverflow', 'visible')
                .append('svg:path')
                .attr('d', 'M 0,-5 L 10 ,0 L 0,5')
                .attr('fill', '#999')
                .style('stroke', 'none');

            // Create force simulation
            _simulation = d3.forceSimulation(_nodes)
                .force('link', d3.forceLink(_links).id(d => d.id).distance(150))
                .force('charge', d3.forceManyBody().strength(-400))
                .force('center', d3.forceCenter(width / 2, height / 2))
                .force('collision', d3.forceCollide().radius(50));

            // Create links
            var link = g.append('g')
                .selectAll('line')
                .data(_links)
                .enter()
                .append('line')
                .attr('class', 'dependency-link')
                .attr('stroke', '#999')
                .attr('stroke-opacity', 0.6)
                .attr('stroke-width', 2)
                .attr('marker-end', 'url(#arrowhead)');

            // Create nodes
            var node = g.append('g')
                .selectAll('g')
                .data(_nodes)
                .enter()
                .append('g')
                .attr('class', 'dependency-node')
                .call(d3.drag()
                    .on('start', dragStarted)
                    .on('drag', dragged)
                    .on('end', dragEnded));

            // Add circles to nodes
            node.append('circle')
                .attr('r', 20)
                .attr('fill', d => getNodeColor(d))
                .attr('stroke', '#fff')
                .attr('stroke-width', 2)
                .style('cursor', 'pointer');

            // Add text labels
            node.append('text')
                .text(d => d.name)
                .attr('x', 0)
                .attr('y', 35)
                .attr('text-anchor', 'middle')
                .attr('font-size', '12px')
                .attr('font-weight', 'bold')
                .attr('fill', '#333');

            // Add tooltips
            node.append('title')
                .text(d => `${d.name}\n${d.description || ''}\nDependencies: ${d.dependencyCount || 0}`);

            // Add click event
            node.on('click', function (event, d) {
                showKPIDetails(d);
            });

            // Update positions on each tick
            _simulation.on('tick', () => {
                link
                    .attr('x1', d => d.source.x)
                    .attr('y1', d => d.source.y)
                    .attr('x2', d => d.target.x)
                    .attr('y2', d => d.target.y);

                node.attr('transform', d => `translate(${d.x},${d.y})`);
            });

            // Add legend
            addLegend(g, width, height);
        }

        // Get node color based on type
        function getNodeColor(node) {
            if (node.hasFormula) {
                return '#3498db'; // Blue for formula KPIs
            } else if (node.isCircular) {
                return '#e74c3c'; // Red for circular dependencies
            } else {
                return '#2ecc71'; // Green for regular KPIs
            }
        }

        // Drag event handlers
        function dragStarted(event, d) {
            if (!event.active) _simulation.alphaTarget(0.3).restart();
            d.fx = d.x;
            d.fy = d.y;
        }

        function dragged(event, d) {
            d.fx = event.x;
            d.fy = event.y;
        }

        function dragEnded(event, d) {
            if (!event.active) _simulation.alphaTarget(0);
            d.fx = null;
            d.fy = null;
        }

        // Add legend to graph
        function addLegend(g, width, height) {
            var legend = g.append('g')
                .attr('class', 'legend')
                .attr('transform', `translate(${width - 180}, 20)`);

            var legendData = [
                { color: '#2ecc71', text: 'Regular KPI' },
                { color: '#3498db', text: 'Formula KPI' },
                { color: '#e74c3c', text: 'Circular Dependency' }
            ];

            var legendItems = legend.selectAll('.legend-item')
                .data(legendData)
                .enter()
                .append('g')
                .attr('class', 'legend-item')
                .attr('transform', (d, i) => `translate(0, ${i * 25})`);

            legendItems.append('circle')
                .attr('r', 8)
                .attr('fill', d => d.color);

            legendItems.append('text')
                .attr('x', 15)
                .attr('y', 4)
                .text(d => d.text)
                .attr('font-size', '12px')
                .attr('fill', '#333');
        }

        // Show KPI details modal
        function showKPIDetails(node) {
            var html = `
                <div class="kpi-details">
                    <h5>${node.name}</h5>
                    <p><strong>Description:</strong> ${node.description || 'N/A'}</p>
                    <p><strong>Type:</strong> ${node.hasFormula ? 'Formula-based' : 'Manual Entry'}</p>
                    ${node.formula ? `<p><strong>Formula:</strong> <code>${node.formula}</code></p>` : ''}
                    <p><strong>Dependencies:</strong> ${node.dependencyCount || 0}</p>
                    <p><strong>Dependent KPIs:</strong> ${node.dependentCount || 0}</p>
                </div>
            `;

            abp.message.info(html, node.name, { isHtml: true });
        }

        // Export graph as PNG
        this.exportAsPNG = function () {
            var svgElement = document.querySelector('#dependencyGraphContainer svg');

            // Convert SVG to canvas
            var canvas = document.createElement('canvas');
            var ctx = canvas.getContext('2d');

            var svgString = new XMLSerializer().serializeToString(svgElement);
            var img = new Image();

            img.onload = function () {
                canvas.width = img.width;
                canvas.height = img.height;
                ctx.drawImage(img, 0, 0);

                // Download as PNG
                var link = document.createElement('a');
                link.download = 'kpi-dependency-graph.png';
                link.href = canvas.toDataURL('image/png');
                link.click();
            };

            img.src = 'data:image/svg+xml;base64,' + btoa(unescape(encodeURIComponent(svgString)));
        };

        // Highlight path between two KPIs
        this.highlightPath = function (sourceId, targetId) {
            // Reset all highlights
            d3.selectAll('.dependency-link').attr('stroke', '#999').attr('stroke-width', 2);
            d3.selectAll('.dependency-node circle').attr('stroke-width', 2);

            // Find path using BFS
            var path = findPath(sourceId, targetId);

            if (path.length > 0) {
                // Highlight nodes in path
                d3.selectAll('.dependency-node')
                    .filter(d => path.includes(d.id))
                    .select('circle')
                    .attr('stroke', '#f39c12')
                    .attr('stroke-width', 4);

                // Highlight links in path
                for (var i = 0; i < path.length - 1; i++) {
                    d3.selectAll('.dependency-link')
                        .filter(d => d.source.id === path[i] && d.target.id === path[i + 1])
                        .attr('stroke', '#f39c12')
                        .attr('stroke-width', 4);
                }

                abp.notify.success(`Path found: ${path.length} nodes`);
            } else {
                abp.notify.warn('No path found between selected KPIs');
            }
        };

        // Find path between two nodes using BFS
        function findPath(sourceId, targetId) {
            var queue = [[sourceId]];
            var visited = new Set([sourceId]);

            while (queue.length > 0) {
                var path = queue.shift();
                var node = path[path.length - 1];

                if (node === targetId) {
                    return path;
                }

                var neighbors = _links
                    .filter(l => l.source.id === node)
                    .map(l => l.target.id);

                for (var neighbor of neighbors) {
                    if (!visited.has(neighbor)) {
                        visited.add(neighbor);
                        queue.push([...path, neighbor]);
                    }
                }
            }

            return [];
        }

        // Detect circular dependencies
        this.detectCircularDependencies = function () {
            var circularNodes = _nodes.filter(n => n.isCircular);

            if (circularNodes.length > 0) {
                var html = '<ul>';
                circularNodes.forEach(node => {
                    html += `<li><strong>${node.name}</strong></li>`;
                });
                html += '</ul>';

                abp.message.warn(html, `Found ${circularNodes.length} Circular Dependencies`, {
                    isHtml: true
                });

                // Highlight circular nodes
                d3.selectAll('.dependency-node')
                    .filter(d => d.isCircular)
                    .select('circle')
                    .attr('stroke', '#e74c3c')
                    .attr('stroke-width', 4)
                    .style('animation', 'pulse 2s infinite');
            } else {
                abp.notify.success('No circular dependencies detected!');
            }
        };

        // Reset graph view
        this.resetView = function () {
            d3.selectAll('.dependency-link').attr('stroke', '#999').attr('stroke-width', 2);
            d3.selectAll('.dependency-node circle').attr('stroke-width', 2);

            _simulation.alpha(1).restart();
        };
    };
})(jQuery);
