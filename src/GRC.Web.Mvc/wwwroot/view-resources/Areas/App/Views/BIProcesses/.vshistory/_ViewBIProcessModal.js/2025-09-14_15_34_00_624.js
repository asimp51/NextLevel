ï»¿(function ($) {
    app.modals.ViewBIProcessModal = function () {

        var _biProcessesService = abp.services.app.bIProcesses;
        var _modalManager;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modalId = _modalManager.getModalId();
            var modal = _modalManager.getModal();

            // Get process ID from modal data
            var processId = modal.find('#processId').val();
            var processName = modal.find('#processName').val();
            debugger;
            // Load dependency diagram
            loadDependencyDiagram(processId, processName);

            $("#toggle_fullscreen").off('click').on('click', function (e) {
                e.preventDefault();
                var $this = $(this);
                var parentElement = $this.closest('.modal-dialog');
                if (parentElement.hasClass('modal-xl')) {
                    parentElement.removeClass('modal-xl');
                    parentElement.addClass('modal-fullscreen');
                }
                else if (parentElement.hasClass('modal-fullscreen')) {
                    parentElement.removeClass('modal-fullscreen');
                    parentElement.addClass('modal-xl1');
                }
            });

        };

        function loadDependencyDiagram(processId, processName) {
            // Call the GetProcessDependencies endpoint
            debugger;
            _biProcessesService.getProcessDependencies(processId).done(function (result) {
                if (result) {
                    renderDependencyDiagram(result, processName);
                } else {
                    abp.message.error(result.message || 'Failed to load dependency data');
                }
            }).fail(function (error) {
                abp.message.error('Error loading dependency data');
            });
        }

        function renderDependencyDiagram(dependencyData, processName) {
            // Clear any existing diagram
            $('#dependency-diagram-container').empty();

            // Create the diagram container with styles
            var diagramHtml = `
                <style>
                    .dependency-container {
                        font-family: Arial, sans-serif;
                        background-color: #f8f9fa;
                        padding: 20px;
                    }
                    .dependency-title {
                        color: #333;
                        text-align: center;
                        margin-bottom: 15px;
                    }
                    .info-panel {
                        margin: 15px auto;
                        padding: 10px;
                        background: #e8f4f8;
                        border-radius: 5px;
                        max-width: 600px;
                        text-align: center;
                        margin-bottom: 20px;
                    }
                    .node {
                        stroke: #fff;
                        stroke-width: 2px;
                    }
                    .node-internal {
                        fill: #69b3a2;
                    }
                    .node-external {
                        fill: #ff7f0e;
                    }
                    .link {
                        fill: none;
                        stroke-width: 2px;
                    }
                    .link-upstream {
                        stroke: #1f77b4;
                    }
                    .link-downstream {
                        stroke: #d62728;
                    }
                    .link-external {
                        stroke: #9467bd;
                        stroke-dasharray: 5, 5;
                    }
                    .node-label {
                        font: 12px sans-serif;
                        fill: #000;
                        pointer-events: none;
                        font-weight: bold;
                    }
                    .node-subtitle {
                        font: 10px sans-serif;
                        fill: #666;
                        pointer-events: none;
                    }
                    .legend {
                        margin-top: 20px;
                        padding: 15px;
                        border: 1px solid #ccc;
                        border-radius: 5px;
                        background-color: #fff;
                        max-width: 400px;
                        margin-left: auto;
                        margin-right: auto;
                    }
                    .legend-item {
                        display: flex;
                        align-items: center;
                        margin-bottom: 8px;
                    }
                    .legend-color {
                        width: 20px;
                        height: 20px;
                        margin-right: 10px;
                        border-radius: 50%;
                    }
                    .legend-square {
                        width: 18px;
                        height: 18px;
                        margin-right: 10px;
                        background-color: #ff7f0e;
                    }
                    .legend-line {
                        width: 30px;
                        height: 2px;
                        margin-right: 10px;
                        position: relative;
                    }
                    .line-upstream {
                        background-color: #1f77b4;
                    }
                    .line-downstream {
                        background-color: #d62728;
                    }
                    .line-external {
                        background-color: #9467bd;
                    }
                    .legend-line::after {
                        content: "â†’";
                        position: absolute;
                        right: -12px;
                        top: -8px;
                    }
                    .line-upstream::after { color: #1f77b4; }
                    .line-downstream::after { color: #d62728; }
                    .line-external::after { color: #9467bd; }
                    .dashed-line {
                        background: repeating-linear-gradient(
                            to right,
                            #9467bd,
                            #9467bd 3px,
                            transparent 3px,
                            transparent 6px
                        );
                    }
                    .layer {
                        stroke: #ddd;
                        stroke-width: 1;
                        fill: none;
                    }
                    .layer-label {
                        font: 16px sans-serif;
                        fill: #666;
                        font-weight: bold;
                    }
                </style>

                <div class="dependency-container">
                    <h3 class="dependency-title">Process Dependency Diagram - ${processName || dependencyData.MainProcessName}</h3>

                    <div class="info-panel">
                        <strong>How to read:</strong>
                        <span style="color: #1f77b4">Blue arrows (â†’)</span> show UPSTREAM dependencies.
                        <span style="color: #d62728">Red arrows (â†’)</span> show DOWNSTREAM dependencies.
                        <span style="color: #9467bd">Purple dashed arrows</span> show external supplier relationships.
                    </div>

                    <div id="graph-container"></div>

                    <div class="legend">
                        <h4>Legend:</h4>
                        <div class="legend-item">
                            <div class="legend-color" style="background-color: #69b3a2;"></div>
                            <div>Internal Process</div>
                        </div>
                        <div class="legend-item">
                            <div class="legend-square"></div>
                            <div>External Supplier</div>
                        </div>
                        <div class="legend-item">
                            <div class="legend-line line-upstream"></div>
                            <div>Upstream Dependency</div>
                        </div>
                        <div class="legend-item">
                            <div class="legend-line line-downstream"></div>
                            <div>Downstream Dependency</div>
                        </div>
                        <div class="legend-item">
                            <div class="legend-line line-external dashed-line"></div>
                            <div>External Supplier Dependency</div>
                        </div>
                    </div>
                </div>
            `;

            $('#dependency-diagram-container').html(diagramHtml);

            // Convert dependency data to D3 format
            var data = convertToD3Format(dependencyData);

            // Render the D3 diagram
            renderD3Diagram(data);
        }

        function convertToD3Format(dependencyData) {
            var nodes = [];
            var links = [];
            var nodeCounter = 0;

            // Helper function to create unique node ID
            function createNodeId(type, id, name) {
                return `${type}_${id}_${name.replace(/[^a-zA-Z0-9]/g, '')}`;
            }

            // Add main process node
            var mainNodeId = `main_${dependencyData.mainProcessId}`;
            nodes.push({
                id: mainNodeId,
                name: dependencyData.mainProcessName,
                subtitle: dependencyData.mainProcessDepartment,
                type: "internal",
                layer: 4,
                x: 450,
                y: 210
            });

            var yOffset = 80;

            // Add external dependencies
            if (dependencyData.externalDependencies && dependencyData.externalDependencies.length > 0) {
                dependencyData.externalDependencies.forEach(function (ext, index) {
                    // Use serviceName for both ID and node name
                    var nodeId = createNodeId('external', ext.vendorId, ext.serviceName);
                    nodes.push({
                        id: nodeId,
                        name: ext.serviceName,
                        subtitle: ext.vendorName,
                        type: "external",
                        layer: 1,
                        x: 100,
                        y: yOffset + (index * 80)
                    });

                    links.push({
                        source: nodeId,
                        target: mainNodeId,
                        type: "external"
                    });
                });
            }

            // Add upstream dependencies
            if (dependencyData.upstreamDependencies && dependencyData.upstreamDependencies.length > 0) {
                dependencyData.upstreamDependencies.forEach(function (upstream, index) {
                    var nodeId = createNodeId('upstream', upstream.processId, upstream.processTitle);
                    nodes.push({
                        id: nodeId,
                        name: upstream.processTitle,
                        subtitle: upstream.departmentName,
                        type: "internal",
                        layer: 2,
                        x: 300,
                        y: yOffset + (index * 80)
                    });

                    links.push({
                        source: nodeId,
                        target: mainNodeId,
                        type: "upstream"
                    });
                });
            }

            // Add downstream dependencies
            if (dependencyData.downstreamDependencies && dependencyData.downstreamDependencies.length > 0) {
                dependencyData.downstreamDependencies.forEach(function (downstream, index) {
                    var nodeId = createNodeId('downstream', downstream.processId, downstream.processTitle);
                    nodes.push({
                        id: nodeId,
                        name: downstream.processTitle,
                        subtitle: downstream.departmentName,
                        type: "internal",
                        layer: 3,
                        x: 600,
                        y: yOffset + (index * 80)
                    });

                    links.push({
                        source: mainNodeId,
                        target: nodeId,
                        type: "downstream"
                    });
                });
            }

            return { nodes: nodes, links: links };
        }

        function renderD3Diagram(data) {
            // Clear previous content
            d3.select("#graph-container").html("");

            // Set up the SVG container
            var width = 900;
            var height = 500;

            var svg = d3.select("#graph-container")
                .append("svg")
                .attr("width", width)
                .attr("height", height);

            // Draw background layers
            var layers = [
                { x: 50, y: 50, width: 120, height: 320, label: "External Suppliers" },
                { x: 250, y: 50, width: 120, height: 320, label: "Upstream Processes" },
                { x: 550, y: 50, width: 120, height: 320, label: "Downstream Processes" },
                { x: 400, y: 180, width: 100, height: 60, label: "Main Process" }
            ];

            svg.selectAll(".layer")
                .data(layers)
                .enter().append("rect")
                .attr("class", "layer")
                .attr("x", d => d.x)
                .attr("y", d => d.y)
                .attr("width", d => d.width)
                .attr("height", d => d.height)
                .style("fill", "none")
                .style("stroke", "#ccc")
                .style("stroke-dasharray", "5,5");

            svg.selectAll(".layer-label")
                .data(layers)
                .enter().append("text")
                .attr("class", "layer-label")
                .attr("x", d => d.x + d.width / 2)
                .attr("y", d => d.y - 10)
                .attr("text-anchor", "middle")
                .style("font-size", "12px")
                .style("fill", "#666")
                .text(d => d.label);

            // Create markers for arrowheads
            var markerTypes = [
                { id: "arrow-upstream", color: "#1f77b4" },
                { id: "arrow-downstream", color: "#d62728" },
                { id: "arrow-external", color: "#9467bd" }
            ];

            var defs = svg.append("defs");

            markerTypes.forEach(function (marker) {
                defs.append("marker")
                    .attr("id", marker.id)
                    .attr("viewBox", "0 -5 10 10")
                    .attr("refX", 22)
                    .attr("refY", 0)
                    .attr("markerWidth", 8)
                    .attr("markerHeight", 8)
                    .attr("orient", "auto")
                    .append("path")
                    .attr("d", "M0,-5L10,0L0,5")
                    .attr("fill", marker.color);
            });

            // Create the links with curved paths
            var link = svg.append("g")
                .selectAll("path")
                .data(data.links)
                .enter().append("path")
                .attr("class", d => `link link-${d.type}`)
                .style("fill", "none")
                .style("stroke", d => {
                    switch (d.type) {
                        case "upstream": return "#1f77b4";
                        case "downstream": return "#d62728";
                        case "external": return "#9467bd";
                        default: return "#1f77b4";
                    }
                })
                .style("stroke-width", 2)
                .attr("marker-end", function (d) {
                    switch (d.type) {
                        case "upstream": return "url(#arrow-upstream)";
                        case "downstream": return "url(#arrow-downstream)";
                        case "external": return "url(#arrow-external)";
                        default: return "url(#arrow-upstream)";
                    }
                })
                .attr("d", function (d) {
                    var source = data.nodes.find(n => n.id === d.source);
                    var target = data.nodes.find(n => n.id === d.target);

                    var midX = (source.x + target.x) / 2;
                    var curveStrength = 0;

                    if (d.type === "upstream") {
                        curveStrength = 20;
                    } else if (d.type === "downstream") {
                        curveStrength = -20;
                    }

                    return `M ${source.x},${source.y}
                    C ${midX},${source.y + curveStrength}
                      ${midX},${target.y + curveStrength}
                      ${target.x},${target.y}`;
                });

            // Create the nodes
            var node = svg.append("g")
                .selectAll("g")
                .data(data.nodes)
                .enter().append("g")
                .attr("transform", d => `translate(${d.x}, ${d.y})`);

            // Add circles for internal processes
            node.filter(d => d.type === "internal")
                .append("circle")
                .attr("class", "node node-internal")
                .attr("r", 20)
                .style("fill", "white")
                .style("stroke", "#1f77b4")
                .style("stroke-width", 2);

            // Function to calculate text dimensions
            function getTextDimensions(text, fontSize = 10, fontWeight = "normal") {
                var tempText = svg.append("text")
                    .text(text)
                    .style("font-size", fontSize + "px")
                    .style("font-weight", fontWeight)
                    .style("visibility", "hidden");

                var dimensions = {
                    width: tempText.node().getComputedTextLength(),
                    height: parseInt(getComputedStyle(tempText.node()).fontSize)
                };

                tempText.remove();
                return dimensions;
            }

            // Function to calculate required rectangle size for external nodes
            function calculateRectSize(name, subtitle) {
                var nameDims = getTextDimensions(name, 10, "bold");
                var subtitleDims = getTextDimensions(subtitle, 9, "normal");

                var maxWidth = Math.max(nameDims.width, subtitleDims.width);
                var totalHeight = nameDims.height + subtitleDims.height + 8; // 8px padding

                return {
                    width: Math.max(40, maxWidth + 20), // Minimum 40px, add 20px padding
                    height: Math.max(30, totalHeight + 10) // Minimum 30px, add 10px padding
                };
            }

            // Add external nodes with dynamic sizing
            var externalNodes = node.filter(d => d.type === "external");

            externalNodes.each(function (d) {
                var nodeGroup = d3.select(this);
                var rectSize = calculateRectSize(d.name, d.subtitle);

                // Store the calculated size for later use
                d.rectWidth = rectSize.width;
                d.rectHeight = rectSize.height;

                nodeGroup.append("rect")
                    .attr("class", "node node-external")
                    .attr("width", rectSize.width)
                    .attr("height", rectSize.height)
                    .attr("x", -rectSize.width / 2)
                    .attr("y", -rectSize.height / 2)
                    .attr("rx", 3)
                    .style("fill", "white")
                    .style("stroke", "#9467bd")
                    .style("stroke-width", 2);
            });

            // Add labels to internal nodes (circles)
            node.filter(d => d.type === "internal")
                .append("text")
                .attr("class", "node-label")
                .text(d => d.name)
                .attr("text-anchor", "middle")
                .attr("dy", -25)
                .style("font-size", "10px")
                .style("font-weight", "bold")
                .style("fill", "#333");

            node.filter(d => d.type === "internal")
                .append("text")
                .attr("class", "node-subtitle")
                .text(d => d.subtitle)
                .attr("text-anchor", "middle")
                .attr("dy", -10)
                .style("font-size", "9px")
                .style("fill", "#666");

            // Add labels to external nodes (rectangles) - positioned inside
            externalNodes.each(function (d) {
                var nodeGroup = d3.select(this);

                // Calculate text positions based on rectangle size
                var nameY = -d.rectHeight / 2 + 12;
                var subtitleY = -d.rectHeight / 2 + 24;

                nodeGroup.append("text")
                    .attr("class", "node-label")
                    .text(d.name)
                    .attr("text-anchor", "middle")
                    .attr("dy", nameY + "px")
                    .style("font-size", "10px")
                    .style("font-weight", "bold")
                    .style("fill", "#333");

                nodeGroup.append("text")
                    .attr("class", "node-subtitle")
                    .text(d.subtitle)
                    .attr("text-anchor", "middle")
                    .attr("dy", subtitleY + "px")
                    .style("font-size", "9px")
                    .style("fill", "#666");
            });

            // Function to wrap text if needed
            function wrapTextIfNeeded(textElement, maxWidth) {
                textElement.each(function () {
                    var text = d3.select(this);
                    var words = text.text().split(/\s+/);

                    if (text.node().getComputedTextLength() > maxWidth) {
                        var originalText = text.text();
                        var truncated = originalText;

                        while (text.text(truncated + "...").node().getComputedTextLength() > maxWidth && truncated.length > 3) {
                            truncated = truncated.slice(0, -1);
                        }

                        text.text(truncated + "...");
                    }
                });
            }

            // Apply text wrapping to external node labels
            externalNodes.selectAll(".node-label, .node-subtitle")
                .each(function (d) {
                    var text = d3.select(this);
                    var maxWidth = d.rectWidth - 15;
                    wrapTextIfNeeded(text, maxWidth);
                });

            // Add interactivity to nodes
            node.call(d3.drag()
                .on("start", function (event) {
                    d3.select(this).raise();
                    event.subject.fx = event.subject.x;
                    event.subject.fy = event.subject.y;
                })
                .on("drag", function (event) {
                    event.subject.fx = event.x;
                    event.subject.fy = event.y;

                    // Update node position
                    d3.select(this).attr("transform", `translate(${event.x}, ${event.y})`);

                    // Update connected links
                    updateLinks();
                })
                .on("end", function (event) {
                    event.subject.fx = null;
                    event.subject.fy = null;
                }));

            function updateLinks() {
                link.attr("d", function (d) {
                    var source = data.nodes.find(n => n.id === d.source);
                    var target = data.nodes.find(n => n.id === d.target);

                    var midX = (source.x + target.x) / 2;
                    var curveStrength = 0;

                    if (d.type === "upstream") {
                        curveStrength = 20;
                    } else if (d.type === "downstream") {
                        curveStrength = -20;
                    }

                    return `M ${source.x},${source.y}
                    C ${midX},${source.y + curveStrength}
                      ${midX},${target.y + curveStrength}
                      ${target.x},${target.y}`;
                });
            }
        }
    };
})(jQuery);