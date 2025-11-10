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

        function renderD3Diagram(data) {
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
                .attr("height", d => d.height);

            svg.selectAll(".layer-label")
                .data(layers)
                .enter().append("text")
                .attr("class", "layer-label")
                .attr("x", d => d.x + d.width / 2)
                .attr("y", d => d.y - 10)
                .attr("text-anchor", "middle")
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

            // Add circles for internal processes, squares for external
            node.filter(d => d.type === "internal")
                .append("circle")
                .attr("class", "node node-internal")
                .attr("r", 20);

            // Make external nodes larger to accommodate text
            node.filter(d => d.type === "external")
                .append("rect")
                .attr("class", "node node-external")
                .attr("width", 60)  // Increased width for text
                .attr("height", 40) // Increased height for text
                .attr("x", -30)     // Adjusted x position
                .attr("y", -20)     // Adjusted y position
                .attr("rx", 3);

            // Function to wrap text
            function wrapText(text, width, lineHeight) {
                text.each(function () {
                    var text = d3.select(this);
                    var words = text.text().split(/\s+/).reverse();
                    var word;
                    var line = [];
                    var lineNumber = 0;
                    var y = text.attr("y");
                    var dy = parseFloat(text.attr("dy"));
                    var tspan = text.text(null).append("tspan")
                        .attr("x", 0)
                        .attr("y", y)
                        .attr("dy", dy + "em");

                    while (word = words.pop()) {
                        line.push(word);
                        tspan.text(line.join(" "));
                        if (tspan.node().getComputedTextLength() > width) {
                            line.pop();
                            tspan.text(line.join(" "));
                            line = [word];
                            tspan = text.append("tspan")
                                .attr("x", 0)
                                .attr("y", y)
                                .attr("dy", ++lineNumber * lineHeight + dy + "em")
                                .text(word);
                        }
                    }
                });
            }

            // Add labels to nodes - internal (circles)
            node.filter(d => d.type === "internal")
                .append("text")
                .attr("class", "node-label")
                .text(d => d.name)
                .attr("text-anchor", "middle")
                .attr("dy", -25)
                .call(wrapText, 80, 1.2); // Wrap text for internal nodes

            node.filter(d => d.type === "internal")
                .append("text")
                .attr("class", "node-subtitle")
                .text(d => d.subtitle)
                .attr("text-anchor", "middle")
                .attr("dy", -10)
                .call(wrapText, 80, 1.2); // Wrap text for internal nodes

            // Add labels to nodes - external (rectangles)
            node.filter(d => d.type === "external")
                .append("text")
                .attr("class", "node-label")
                .text(d => d.name)
                .attr("text-anchor", "middle")
                .attr("dy", -10)
                .call(wrapText, 50, 1.2); // Wrap text for external nodes

            node.filter(d => d.type === "external")
                .append("text")
                .attr("class", "node-subtitle")
                .text(d => d.subtitle)
                .attr("text-anchor", "middle")
                .attr("dy", 5)
                .call(wrapText, 50, 1.2); // Wrap text for external nodes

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
                dependencyData.externalDependencies.forEach(function(ext, index) {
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
                dependencyData.upstreamDependencies.forEach(function(upstream, index) {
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
                dependencyData.downstreamDependencies.forEach(function(downstream, index) {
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
                .attr("height", d => d.height);

            svg.selectAll(".layer-label")
                .data(layers)
                .enter().append("text")
                .attr("class", "layer-label")
                .attr("x", d => d.x + d.width/2)
                .attr("y", d => d.y - 10)
                .attr("text-anchor", "middle")
                .text(d => d.label);

            // Create markers for arrowheads
            var markerTypes = [
                {id: "arrow-upstream", color: "#1f77b4"},
                {id: "arrow-downstream", color: "#d62728"},
                {id: "arrow-external", color: "#9467bd"}
            ];

            var defs = svg.append("defs");

            markerTypes.forEach(function(marker) {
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
                .attr("marker-end", function(d) {
                    switch(d.type) {
                        case "upstream": return "url(#arrow-upstream)";
                        case "downstream": return "url(#arrow-downstream)";
                        case "external": return "url(#arrow-external)";
                        default: return "url(#arrow-upstream)";
                    }
                })
                .attr("d", function(d) {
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

            // Add circles for internal processes, squares for external
            node.filter(d => d.type === "internal")
                .append("circle")
                .attr("class", "node node-internal")
                .attr("r", 20);

            node.filter(d => d.type === "external")
                .append("rect")
                .attr("class", "node node-external")
                .attr("width", 24)
                .attr("height", 24)
                .attr("x", -12)
                .attr("y", -12)
                .attr("rx", 3);

            // Add labels to nodes
            node.append("text")
                .attr("class", "node-label")
                .text(d => d.name)
                .attr("text-anchor", "middle")
                .attr("dy", d => d.type === "internal" ? -25 : -30);

            node.append("text")
                .attr("class", "node-subtitle")
                .text(d => d.subtitle)
                .attr("text-anchor", "middle")
                .attr("dy", d => d.type === "internal" ? -10 : -15);

            // Add interactivity to nodes
            node.call(d3.drag()
                .on("start", function(event) {
                    d3.select(this).raise();
                    event.subject.fx = event.subject.x;
                    event.subject.fy = event.subject.y;
                })
                .on("drag", function(event) {
                    event.subject.fx = event.x;
                    event.subject.fy = event.y;

                    // Update node position
                    d3.select(this).attr("transform", `translate(${event.x}, ${event.y})`);

                    // Update connected links
                    updateLinks();
                })
                .on("end", function(event) {
                    event.subject.fx = null;
                    event.subject.fy = null;
                }));

            function updateLinks() {
                link.attr("d", function(d) {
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