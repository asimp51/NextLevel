// ============================================
// ByAudit ViewComponent - New Tabs Integration
// ============================================
// ADD THIS CODE TO: src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/InternalAuditSchedules/Index.js
// ADD BEFORE THE LAST }); closing brace

    // Global variables for ByAudit tabs
    window.byAuditCurrentPlan = null;
    window.byAuditCurrentChecklistType = null;

    // Initialize tabs when ByAudit ViewComponent loads
    // Call this from Default.cshtml: initByAuditTabs(@Model.AuditPlanId, @Model.ChecklistType)
    window.initByAuditTabs = function (auditPlanId, checklistType) {
        window.byAuditCurrentPlan = auditPlanId;
        window.byAuditCurrentChecklistType = checklistType;

        // Set up tab click events
        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href");

            if (target === '#tab_direction-3') {
                loadConversationTimeline();
            } else if (target === '#tab_direction-4') {
                loadComplianceMatrix();
            } else if (target === '#tab_direction-5') {
                loadKanbanData();
            } else if (target === '#tab_direction-6') {
                loadAuditAnalytics();
            }
        });
    };

    // ============================================
    // Tab 3: Conversation Timeline
    // ============================================
    function loadConversationTimeline(questionGuid) {
        if (!window.byAuditCurrentPlan || !window.byAuditCurrentChecklistType) {
            abp.message.warn('No audit plan selected');
            return;
        }

        abp.ui.setBusy($('#tab_direction-3'));

        _internalAuditPlansService.getConversationTimeline({
            auditPlanId: window.byAuditCurrentPlan,
            checklistType: window.byAuditCurrentChecklistType,
            activeQuestionGuid: questionGuid || null
        }).done(function (result) {
            renderConversationTimeline(result);
        }).fail(function (error) {
            abp.message.error('Failed to load conversation timeline');
        }).always(function () {
            abp.ui.clearBusy($('#tab_direction-3'));
        });
    }

    function renderConversationTimeline(data) {
        var $checklistPanel = $('#tab_direction-3 .checklist-panel');
        var $conversationPanel = $('#tab_direction-3 .conversation-panel');

        // Build checklist panel HTML
        var checklistHtml = '';
        $.each(data.departments, function (i, dept) {
            checklistHtml += '<div class="department-section">';
            checklistHtml += '  <div class="dept-header">';
            checklistHtml += '    <span>' + htmlEncode(dept.departmentName) + '</span>';
            checklistHtml += '    <span class="status-badge ' + dept.statusBadge + '">' + dept.pendingCount + ' pending</span>';
            checklistHtml += '  </div>';

            $.each(dept.processes, function (j, process) {
                checklistHtml += '<div class="process-item' + (process.isActive ? ' active' : '') + '">';
                checklistHtml += '  <i class="fas fa-folder"></i> ' + htmlEncode(process.processName);
                checklistHtml += '</div>';

                $.each(process.questions, function (k, question) {
                    checklistHtml += '<div class="question-item' + (question.isActive ? ' active' : '') + '" ';
                    checklistHtml += '     data-question-guid="' + question.questionGuid + '" ';
                    checklistHtml += '     onclick="loadConversationTimeline(\'' + question.questionGuid + '\')">';
                    checklistHtml += '  <div class="status-indicator ' + question.statusClass + '"></div>';
                    checklistHtml += '  ' + htmlEncode(question.questionText);
                    checklistHtml += '</div>';
                });
            });

            checklistHtml += '</div>';
        });

        $checklistPanel.html(checklistHtml);

        // Build conversation panel HTML
        if (data.activeQuestion) {
            var conversationHtml = '';
            conversationHtml += '<div class="conversation-header">';
            conversationHtml += '  <h3>' + htmlEncode(data.activeQuestion.questionText) + '</h3>';
            conversationHtml += '  <div style="display: flex; gap: 15px; margin-top: 10px;">';
            conversationHtml += '    <div class="status-badge ' + data.activeQuestion.statusBadge + '">' + data.activeQuestion.currentStatus + '</div>';
            if (data.activeQuestion.assignedTo) {
                conversationHtml += '<div><i class="fas fa-user-tie"></i> Assigned to: ' + htmlEncode(data.activeQuestion.assignedTo) + '</div>';
            }
            if (data.activeQuestion.lastUpdated) {
                conversationHtml += '<div><i class="fas fa-clock"></i> Last updated: ' + formatDate(data.activeQuestion.lastUpdated) + '</div>';
            }
            conversationHtml += '  </div>';
            conversationHtml += '</div>';

            conversationHtml += '<div class="thread">';
            $.each(data.activeQuestion.messages, function (i, msg) {
                conversationHtml += '<div class="message ' + msg.messageClass + '">';
                conversationHtml += '  <div class="message-header">';
                conversationHtml += '    <div class="message-sender ' + msg.senderClass + '">';
                conversationHtml += '      <i class="fas ' + (msg.senderRole === 'Auditor' ? 'fa-user-tie' : 'fa-user') + '"></i> ';
                conversationHtml += '      ' + msg.senderRole + ' (' + htmlEncode(msg.senderName) + ')';
                conversationHtml += '    </div>';
                conversationHtml += '    <div class="message-time">' + msg.timeAgo + '</div>';
                conversationHtml += '  </div>';
                conversationHtml += '  <div class="message-content">';
                conversationHtml += '    <p>' + htmlEncode(msg.message) + '</p>';

                $.each(msg.attachments, function (j, att) {
                    conversationHtml += '<div class="evidence-attachment">';
                    conversationHtml += '  <i class="fas ' + att.fileIcon + '"></i> ' + htmlEncode(att.fileName);
                    conversationHtml += '</div>';
                });

                conversationHtml += '  </div>';
                conversationHtml += '</div>';
            });
            conversationHtml += '</div>';

            $conversationPanel.html(conversationHtml);
        }
    }

    // ============================================
    // Tab 4: Compliance Matrix
    // ============================================
    function loadComplianceMatrix() {
        if (!window.byAuditCurrentPlan || !window.byAuditCurrentChecklistType) {
            abp.message.warn('No audit plan selected');
            return;
        }

        abp.ui.setBusy($('#tab_direction-4'));

        _internalAuditPlansService.getComplianceMatrix({
            auditPlanId: window.byAuditCurrentPlan,
            checklistType: window.byAuditCurrentChecklistType
        }).done(function (result) {
            renderComplianceMatrix(result);
        }).fail(function (error) {
            abp.message.error('Failed to load compliance matrix');
        }).always(function () {
            abp.ui.clearBusy($('#tab_direction-4'));
        });
    }

    function renderComplianceMatrix(data) {
        // Update summary tiles
        $('#tab_direction-4 .tile-questions .tile-number').text(data.summary.totalQuestions);
        $('#tab_direction-4 .tile-compliant .tile-number').text(data.summary.compliantCount);
        $('#tab_direction-4 .tile-compliant .tile-subtext').text(data.summary.compliantPercent + '% completion');
        $('#tab_direction-4 .tile-noncompliant .tile-number').text(data.summary.nonCompliantCount);
        $('#tab_direction-4 .tile-pending .tile-number').text(data.summary.pendingCount);

        // Build matrix table
        var tableHtml = '';
        $.each(data.rows, function (i, row) {
            tableHtml += '<tr onclick="loadConversationTimeline(\'' + row.questionGuid + '\'); $(\'a[href=&quot;#tab_direction-3&quot;]\').tab(\'show\');" style="cursor: pointer;">';
            tableHtml += '  <td>' + htmlEncode(row.department) + '</td>';
            tableHtml += '  <td>' + htmlEncode(row.process) + '</td>';
            tableHtml += '  <td>' + htmlEncode(row.questionText) + '</td>';
            tableHtml += '  <td class="status-cell"><div class="status-badge ' + row.statusBadge + '">' + row.status + '</div></td>';
            tableHtml += '  <td>' + (row.askedDate || '-') + '</td>';
            tableHtml += '  <td>' + (row.lastResponseDate || '-') + '</td>';
            tableHtml += '  <td>' + (row.evidenceProvided ? '<i class="fas fa-check" style="color: var(--success);"></i> Yes (' + row.evidenceCount + ' files)' : '<i class="fas fa-times" style="color: var(--gray);"></i> No') + '</td>';
            tableHtml += '  <td>' + (row.isResolved ? '<i class="fas fa-check" style="color: var(--success);"></i>' : '<i class="fas fa-times" style="color: var(--gray);"></i>') + '</td>';
            tableHtml += '</tr>';
        });

        $('#tab_direction-4 .matrix-table tbody').html(tableHtml);
    }

    // ============================================
    // Tab 5: Kanban Board
    // ============================================
    function loadKanbanData() {
        if (!window.byAuditCurrentPlan || !window.byAuditCurrentChecklistType) {
            abp.message.warn('No audit plan selected');
            return;
        }

        abp.ui.setBusy($('#tab_direction-5'));

        _internalAuditPlansService.getKanbanData({
            auditPlanId: window.byAuditCurrentPlan,
            checklistType: window.byAuditCurrentChecklistType
        }).done(function (result) {
            renderKanbanBoard(result);
        }).fail(function (error) {
            abp.message.error('Failed to load kanban data');
        }).always(function () {
            abp.ui.clearBusy($('#tab_direction-5'));
        });
    }

    function renderKanbanBoard(data) {
        var $kanbanBoard = $('#tab_direction-5 .kanban-board');
        $kanbanBoard.empty();

        $.each(data.columns, function (i, column) {
            var columnHtml = '';
            columnHtml += '<div class="kanban-column">';
            columnHtml += '  <div class="column-header">';
            columnHtml += '    <span class="column-title">' + column.columnTitle + '</span>';
            columnHtml += '    <span class="column-count">' + column.cardCount + '</span>';
            columnHtml += '  </div>';
            columnHtml += '  <div class="kanban-cards">';

            $.each(column.cards, function (j, card) {
                columnHtml += '<div class="kanban-card" onclick="loadConversationTimeline(\'' + card.questionGuid + '\'); $(\'a[href=&quot;#tab_direction-3&quot;]\').tab(\'show\');" style="cursor: pointer;">';
                columnHtml += '  <div class="card-id">' + card.questionId + ' - ' + htmlEncode(card.department) + '</div>';
                columnHtml += '  <div class="card-question">' + htmlEncode(card.questionText) + '</div>';
                columnHtml += '  <div class="card-footer">';
                columnHtml += '    <div>' + htmlEncode(card.process) + '</div>';
                columnHtml += '    <div class="card-avatars"></div>';
                columnHtml += '  </div>';
                columnHtml += '</div>';
            });

            columnHtml += '  </div>';
            columnHtml += '</div>';

            $kanbanBoard.append(columnHtml);
        });
    }

    // ============================================
    // Tab 6: Analytics & Charts
    // ============================================
    function loadAuditAnalytics() {
        if (!window.byAuditCurrentPlan || !window.byAuditCurrentChecklistType) {
            abp.message.warn('No audit plan selected');
            return;
        }

        abp.ui.setBusy($('#tab_direction-6'));

        _internalAuditPlansService.getAuditAnalytics({
            auditPlanId: window.byAuditCurrentPlan,
            checklistType: window.byAuditCurrentChecklistType
        }).done(function (result) {
            renderAuditAnalytics(result);
        }).fail(function (error) {
            abp.message.error('Failed to load analytics');
        }).always(function () {
            abp.ui.clearBusy($('#tab_direction-6'));
        });
    }

    function renderAuditAnalytics(data) {
        // Update metric cards
        if (data.metrics && data.metrics.length >= 4) {
            var $metrics = $('#tab_direction-6 .metrics-grid .metric-card');
            $metrics.eq(0).find('.metric-value').text(data.metrics[0].metricValue);
            $metrics.eq(0).find('.metric-trend').html('<span class="' + data.metrics[0].trendClass + '"><i class="fas fa-arrow-up"></i> ' + data.metrics[0].trendText + '</span>');

            $metrics.eq(1).find('.metric-value').text(data.metrics[1].metricValue);
            $metrics.eq(1).find('.metric-trend').html('<span class="' + data.metrics[1].trendClass + '">' + data.metrics[1].trendText + '</span>');

            $metrics.eq(2).find('.metric-value').text(data.metrics[2].metricValue);
            $metrics.eq(2).find('.metric-trend').html('<span class="' + data.metrics[2].trendClass + '"><i class="fas fa-arrow-down"></i> ' + data.metrics[2].trendText + '</span>');

            $metrics.eq(3).find('.metric-value').text(data.metrics[3].metricValue);
            $metrics.eq(3).find('.metric-trend').html('<span class="' + data.metrics[3].trendClass + '"><i class="fas fa-arrow-up"></i> ' + data.metrics[3].trendText + '</span>');
        }

        // Render charts using ApexCharts
        if (typeof ApexCharts !== 'undefined') {
            renderComplianceChart(data.complianceOverview);
            renderDepartmentChart(data.departmentComparison);
            renderTrendsChart(data.conversationTrends);
        } else {
            console.warn('ApexCharts not loaded. Charts will not be rendered.');
        }
    }

    function renderComplianceChart(data) {
        var chartElement = document.querySelector('#complianceChart');
        if (!chartElement) return;

        // Destroy existing chart instance
        if (window.complianceChartInstance) {
            window.complianceChartInstance.destroy();
        }

        var options = {
            series: [data.compliant, data.nonCompliant, data.inDiscussion, data.notStarted],
            chart: {
                type: 'donut',
                height: 300
            },
            labels: ['Compliant', 'Non-Compliant', 'In Discussion', 'Not Started'],
            colors: ['#27ae60', '#e74c3c', '#f39c12', '#95a5a6'],
            legend: {
                position: 'bottom'
            },
            responsive: [{
                breakpoint: 480,
                options: {
                    chart: {
                        width: 200
                    },
                    legend: {
                        position: 'bottom'
                    }
                }
            }]
        };

        window.complianceChartInstance = new ApexCharts(chartElement, options);
        window.complianceChartInstance.render();
    }

    function renderDepartmentChart(data) {
        var chartElement = document.querySelector('#departmentChart');
        if (!chartElement) return;

        // Destroy existing chart instance
        if (window.departmentChartInstance) {
            window.departmentChartInstance.destroy();
        }

        var categories = data.map(function (d) { return d.department; });
        var compliantData = data.map(function (d) { return d.compliantCount; });
        var nonCompliantData = data.map(function (d) { return d.nonCompliantCount; });
        var pendingData = data.map(function (d) { return d.pendingCount; });

        var options = {
            series: [
                { name: 'Compliant', data: compliantData },
                { name: 'Non-Compliant', data: nonCompliantData },
                { name: 'Pending', data: pendingData }
            ],
            chart: {
                type: 'bar',
                height: 300,
                stacked: true,
                toolbar: {
                    show: true
                }
            },
            colors: ['#27ae60', '#e74c3c', '#f39c12'],
            plotOptions: {
                bar: {
                    horizontal: false
                }
            },
            xaxis: {
                categories: categories
            },
            legend: {
                position: 'top'
            },
            fill: {
                opacity: 1
            }
        };

        window.departmentChartInstance = new ApexCharts(chartElement, options);
        window.departmentChartInstance.render();
    }

    function renderTrendsChart(data) {
        var chartElement = document.querySelector('#timelineChart');
        if (!chartElement) return;

        // Destroy existing chart instance
        if (window.trendsChartInstance) {
            window.trendsChartInstance.destroy();
        }

        var options = {
            series: [{
                name: 'Messages',
                data: data.messageCounts
            }],
            chart: {
                type: 'area',
                height: 300,
                toolbar: {
                    show: false
                }
            },
            colors: ['#341F97'],
            dataLabels: {
                enabled: false
            },
            stroke: {
                curve: 'smooth',
                width: 2
            },
            fill: {
                type: 'gradient',
                gradient: {
                    shadeIntensity: 1,
                    opacityFrom: 0.4,
                    opacityTo: 0.1,
                    stops: [0, 90, 100]
                }
            },
            xaxis: {
                categories: data.dates
            },
            tooltip: {
                x: {
                    format: 'dd MMM'
                }
            }
        };

        window.trendsChartInstance = new ApexCharts(chartElement, options);
        window.trendsChartInstance.render();
    }

    // ============================================
    // Helper Functions
    // ============================================
    function htmlEncode(value) {
        if (!value) return '';
        return $('<div/>').text(value).html();
    }

    function formatDate(dateString) {
        if (!dateString) return '';
        var date = new Date(dateString);
        return date.toLocaleDateString() + ' ' + date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
    }

// END OF CODE TO ADD - Add before the last }); in Index.js
